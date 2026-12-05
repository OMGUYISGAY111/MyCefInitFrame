namespace MyCefApp;

using System.Text.Json;
using CefSharp;
using CefSharp.WinForms;

public partial class Form1 : Form
{
    private ChromiumWebBrowser chrome;

    // 设计器需要无参构造，实际入口用带参版本；两者最终走同一套逻辑。
    public Form1() : this(AppEnvironment.StartUrl)
    {
    }

    public Form1(string startUrl)
    {
        InitializeComponent();
        // startUrl 由 AppEnvironment 决定：
        //   开发态 http://localhost:5173/   → Vite dev server
        //   发布态 app://local/index.html   → wwwroot 里的 dist 产物
        chrome = new ChromiumWebBrowser();
        chrome.Dock = DockStyle.Fill;
        Controls.Add(chrome);
        chrome.KeyboardHandler = new CefKeyboardHandler();
        //C#函数 -> JS 
        chrome.JavascriptObjectRepository.Register(
                        "backend",
                        new BackendBridge(),
                        BindingOptions.DefaultBinder
                    );
        chrome.Load(startUrl);

        chrome.FrameLoadEnd += (sender, args) =>
        {
            NotifyVueWithData("界面已就绪");   // 注册完立刻通知
        };
    }

    //JS -> C# 
    private void NotifyVueWithData(string message)
    {
        var payload = JsonSerializer.Serialize(new {text = message});
        var script = 
        $@"
        document.dispatchEvent(new CustomEvent('backend-message',{{
            detail: {payload}
        }}));
        ";
        chrome.ExecuteScriptAsync(script);
    }

    public void ExecuteScript(string script)
    {
        chrome.ExecuteScriptAsync(script);
    }
}

public class CefKeyboardHandler : IKeyboardHandler
{
    public bool OnKeyEvent(IWebBrowser chromiumWebBrowser, IBrowser browser, KeyType type, int windowsKeyCode, int nativeKeyCode, CefEventFlags modifiers, bool isSystemKey)
    {
        return false;
    }

    public bool OnPreKeyEvent(IWebBrowser chromiumWebBrowser, IBrowser browser, KeyType type, int windowsKeyCode, int nativeKeyCode, CefEventFlags modifiers, bool isSystemKey, ref bool isKeyboardShortcut)
    {
        if (windowsKeyCode == (int)Keys.F12 && type == KeyType.RawKeyDown)
        {
            browser.ShowDevTools();
            return true;
        }

        return false;
    }
}

