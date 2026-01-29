using Microsoft.Web.WebView2.WinForms;

namespace MyBrowser.Controls;

public class BrowserView : UserControl
{
    private WebView2 _webView = null!; // CS8618 fix: Initialized in InitializeComponent

    public BrowserView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        _webView = new WebView2();
        ((System.ComponentModel.ISupportInitialize)_webView).BeginInit();
        SuspendLayout();
        // 
        // _webView
        // 
        _webView.Dock = DockStyle.Fill;
        _webView.Location = new Point(0, 0);
        _webView.Name = "_webView";
        _webView.Size = new Size(150, 150);
        _webView.TabIndex = 0;
        // 
        // BrowserView
        // 
        Controls.Add(_webView);
        Name = "BrowserView";
        ((System.ComponentModel.ISupportInitialize)_webView).EndInit();
        ResumeLayout(false);
    }



    public event EventHandler? F1Pressed;
    public event EventHandler? BookmarkAdded;

    public async Task InitializeAsync()
    {
        await _webView.EnsureCoreWebView2Async();
        
        // Inject JS to intercept F1 key
        string script = @"
            window.addEventListener('keydown', function(e) {
                if (e.key === 'F1') {
                    e.preventDefault();
                    window.chrome.webview.postMessage('F1');
                }
            });
        ";
        await _webView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(script);
        
        // Handle message from JS
        _webView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;
        
        // Handle context menu
        _webView.CoreWebView2.ContextMenuRequested += CoreWebView2_ContextMenuRequested;
    }

    private void CoreWebView2_WebMessageReceived(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs e)
    {
        string message = e.TryGetWebMessageAsString();
        if (message == "F1")
        {
            F1Pressed?.Invoke(this, EventArgs.Empty);
        }
    }

    public void GoTo(string url)
    {
        if (_webView.CoreWebView2 != null)
        {
            _webView.CoreWebView2.Navigate(url);
        }
    }
    
    public string CurrentUrl => _webView.CoreWebView2?.Source ?? "";
    
    public string CurrentTitle => _webView.CoreWebView2?.DocumentTitle ?? "未命名";

    /// <summary>
    /// 處理右鍵選單請求
    /// </summary>
    private void CoreWebView2_ContextMenuRequested(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2ContextMenuRequestedEventArgs e)
    {
        // 清空預設右鍵選單項目
        e.MenuItems.Clear();

        // 加入「加入書籤」選項
        var addBookmarkItem = _webView.CoreWebView2.Environment.CreateContextMenuItem(
            "加入書籤(&A)...",
            null,
            Microsoft.Web.WebView2.Core.CoreWebView2ContextMenuItemKind.Command
        );
        addBookmarkItem.CustomItemSelected += (s, args) => AddBookmark();
        e.MenuItems.Insert(0, addBookmarkItem);
    }

    /// <summary>
    /// 加入書籤到書籤管理器
    /// </summary>
    private void AddBookmark()
    {
        if (_webView.CoreWebView2 == null || string.IsNullOrEmpty(CurrentUrl))
        {
            MessageBox.Show("請先瀏覽網頁後再加入書籤。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // 使用 Invoke 確保在 UI 執行緒執行
        this.Invoke(() =>
        {
            using var dialog = new Forms.AddBookmarkDialog(CurrentTitle, CurrentUrl);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("書籤已成功加入！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // 觸發事件通知選單刷新
                BookmarkAdded?.Invoke(this, EventArgs.Empty);
            }
        });
    }
}
