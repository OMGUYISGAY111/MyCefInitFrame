namespace MyCefApp;
using System.Diagnostics;
using CefSharp;
using CefSharp.SchemeHandler;
using CefSharp.WinForms;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        CefSharpSettings.ConcurrentTaskExecution = true;
        var settings = new CefSettings();

        // ── 协议按模式二选一 ────────────────────────────────────────────────
        // 开发态：不注册 app://，直接加载 http://localhost:5173/（Vite dev server，带 HMR）。
        //         不注册可以避免误读到过期的 render/dist，两个模式彻底解耦。
        // 发布态：注册 app://，由 FolderSchemeHandlerFactory 从 wwwroot 读静态文件。
        if (!AppEnvironment.IsDevelopment)
        {
            settings.RegisterScheme(new CefCustomScheme
            {
                SchemeName = AppEnvironment.PackagedSchemeName,
                SchemeHandlerFactory = new FolderSchemeHandlerFactory(
                    rootFolder: AppEnvironment.WebRootPath,
                    hostName: AppEnvironment.PackagedSchemeHost,
                    defaultPage: "index.html"
                ),
                // 必须声明成 standard/secure/cors/fetch 协议，否则 dist 里的
                // <script type="module">、动态 import、fetch 会被 Chromium 直接拦掉。
                IsStandard = true,
                IsSecure = true,
                IsCorsEnabled = true,
                IsFetchEnabled = true,
            });
        }

        Cef.Initialize(settings);

        Debug.WriteLine(
            $"[MyCefApp] mode={(AppEnvironment.IsDevelopment ? "development" : "packaged")} " +
            $"url={AppEnvironment.StartUrl} webRoot={AppEnvironment.WebRootPath}");

        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        var MainForm = new Form1(AppEnvironment.StartUrl);

        ApplicationConfiguration.Initialize();
        Application.EnableVisualStyles();
        Application.Run(MainForm);
        Cef.Shutdown();
    }
}
