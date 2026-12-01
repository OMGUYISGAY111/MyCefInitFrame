namespace MyCefApp;

/// <summary>
/// 集中管理「开发态」与「发布态」的差异，业务代码里不再散落 #if DEBUG。
///
/// 开发态（Debug 默认 / --dev / MYCEF_DEV=true）：
///     浏览器加载 http://localhost:5173/ ，直连 Vite dev server，享受 HMR。
/// 发布态（Release 默认 / --packaged / MYCEF_DEV=false）：
///     浏览器加载 app://local/index.html ，由 FolderSchemeHandlerFactory
///     从 exe 同级的 wwwroot 目录读取前端产物。
///
/// 优先级：命令行参数 &gt; 环境变量 &gt; 编译配置默认值。
/// </summary>
internal static class AppEnvironment
{
    /// <summary>发布态使用的自定义协议名。</summary>
    public const string PackagedSchemeName = "app";

    /// <summary>发布态使用的主机名，用于隔离不同应用，避免缓存串味。</summary>
    public const string PackagedSchemeHost = "local";

    /// <summary>开发态默认地址，端口必须与 render/vite.config.ts 里的 strictPort 保持一致。</summary>
    public const string DefaultDevServerUrl = "http://localhost:5173/";

    /// <summary>当前是否为开发态。</summary>
    public static bool IsDevelopment { get; } = DetectDevelopment();

    /// <summary>Vite dev server 地址（仅开发态会用到）。</summary>
    public static string DevServerUrl { get; } = ResolveDevServerUrl();

    /// <summary>发布态首页地址。</summary>
    public static string PackagedUrl => $"{PackagedSchemeName}://{PackagedSchemeHost}/index.html";

    /// <summary>浏览器实际打开的地址：开发态走 http，发布态走 app://。</summary>
    public static string StartUrl => IsDevelopment ? DevServerUrl : PackagedUrl;

    /// <summary>发布态下前端产物所在目录（应为绝对路径）。</summary>
    public static string WebRootPath { get; } = ResolveWebRootPath();

    private static bool DetectDevelopment()
    {
        // 1. 命令行参数优先，方便用同一个 exe 做两种模式的临时验证
        foreach (var arg in Environment.GetCommandLineArgs())
        {
            if (arg.Equals("--dev", StringComparison.OrdinalIgnoreCase)) return true;
            if (arg.Equals("--packaged", StringComparison.OrdinalIgnoreCase)) return false;
        }

        // 2. 环境变量（CI / 快捷方式里设置）
        if (bool.TryParse(Environment.GetEnvironmentVariable("MYCEF_DEV"), out var isDev))
        {
            return isDev;
        }

        // 3. 编译配置默认值：Debug 视为开发态，Release 视为发布态
#if DEBUG
        return true;
#else
        return false;
#endif
    }

    private static string ResolveDevServerUrl()
    {
        const string prefix = "--dev-server=";

        foreach (var arg in Environment.GetCommandLineArgs())
        {
            if (arg.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return Normalize(arg[prefix.Length..]);
            }
        }

        var env = Environment.GetEnvironmentVariable("MYCEF_DEV_SERVER_URL");
        return string.IsNullOrWhiteSpace(env) ? DefaultDevServerUrl : Normalize(env);

        static string Normalize(string url)
        {
            url = url.Trim();
            return url.EndsWith('/') ? url : url + "/";
        }
    }

    private static string ResolveWebRootPath()
    {
        var candidates = new List<string>
        {
            // 构建/发布产物把 render/dist 拷贝到了 wwwroot（见 MyCefApp.csproj）
            Path.Combine(AppContext.BaseDirectory, "wwwroot"),
            // 产物被平铺到输出目录的情况
            AppContext.BaseDirectory,
        };

        // 兜底：从输出目录逐级向上找仓库里的 render/dist，
        // 让 `dotnet run` 在不拷贝产物时也能跑起来（方便调试发布态）
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            candidates.Add(Path.Combine(dir.FullName, "render", "dist"));
        }

        foreach (var candidate in candidates)
        {
            if (File.Exists(Path.Combine(candidate, "index.html")))
            {
                return candidate;
            }
        }

        // 都没找到就返回首选路径，让 FolderSchemeHandlerFactory / 日志暴露问题
        return candidates[0];
    }
}
