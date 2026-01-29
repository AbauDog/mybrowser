namespace MyBrowser.Forms;

public partial class MainForm : Form, IMessageFilter
{
    private readonly Controls.BrowserView _browserView;
    private readonly Controls.FakepadEdit _fakepadEdit;
    private readonly MenuStrip _menuStrip;
    private readonly StatusStrip _statusStrip;
    private readonly ToolStripStatusLabel _statusLabel;
    private readonly NotifyIcon _notifyIcon;
    private bool _isDisguiseMode = true; // Default to disguise mode

    public MainForm()
    {
        InitializeComponent();
        
        // Load bookmarks from JSON file
        Core.BookmarkManager.LoadBookmarks();
        
        // Set initial window title
        this.Text = "未命名 - 記事本";
        
        // Set Icon
        Icon? appIcon = null;
        try 
        { 
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            // Resource name depends on DefaultNamespace and folder structure. 
            // Since it's linked to root with Link="notepad_exe_v2.ico", it should be "MyBrowser.notepad_exe_v2.ico"
            using var stream = assembly.GetManifestResourceStream("MyBrowser.notepad_exe_v2.ico");
            if (stream != null)
            {
                appIcon = new Icon(stream);
                this.Icon = appIcon;
            }
            else
            {
                // Fallback or debug info if resource not found
                System.Diagnostics.Debug.WriteLine("Icon resource not found: MyBrowser.notepad_exe_v2.ico");
                // Optional: List available resources
                // foreach(var name in assembly.GetManifestResourceNames()) System.Diagnostics.Debug.WriteLine(name);
            }
        } 
        catch (Exception ex)
        { 
            MessageBox.Show($"Icon load failed: {ex.Message}");
        }
        
        // Initialize NotifyIcon for system tray
        _notifyIcon = new NotifyIcon();
        _notifyIcon.Icon = appIcon ?? SystemIcons.Application;
        _notifyIcon.Text = "記事本";
        _notifyIcon.Visible = false;
        _notifyIcon.DoubleClick += (s, e) => RestoreFromTray();
        
        // Handle window minimize event
        this.Resize += MainForm_Resize;

        // Initialize MenuStrip
        _menuStrip = new MenuStrip();
        _menuStrip.Dock = DockStyle.Top;
        _menuStrip.BackColor = Color.White; // Match Notepad
        _menuStrip.RenderMode = ToolStripRenderMode.System; // System style
        
        InitializeMenu();

        // Initialize StatusStrip
        _statusStrip = new StatusStrip();
        _statusStrip.Dock = DockStyle.Bottom; // Add this line for docking
        _statusStrip.BackColor = Color.White; // Match Notepad
        _statusLabel = new ToolStripStatusLabel();
        _statusLabel.Spring = true;
        _statusLabel.TextAlign = ContentAlignment.MiddleRight;
        _statusStrip.Items.Add(_statusLabel);
        
        // Initialize controls
        _browserView = new Controls.BrowserView { Dock = DockStyle.Fill, Visible = false };
        _fakepadEdit = new Controls.FakepadEdit { Dock = DockStyle.Fill, Visible = true };
        
        // Connect Status Bar
        _fakepadEdit.CursorPositionChanged += (s, e) => UpdateStatus();
        UpdateStatus(); // Initial update

        Controls.Add(_fakepadEdit);
        Controls.Add(_browserView);
        Controls.Add(_statusStrip); // Add StatusStrip
        Controls.Add(_menuStrip); // Add MenuStrip

        // Fix Dock Order: Menu Top, Status Bottom, Content Fill
        // Controls are added to the front of the z-order, but Dock order is reverse of addition usually?
        // Actually, let's just use BringToFront for the active content, but MenuStrip should always be visible.
        _menuStrip.SendToBack(); // Dock Top
        _statusStrip.SendToBack(); // Dock Bottom
        _fakepadEdit.BringToFront();
        
        // Set form properties for Hotkey detection
        this.KeyPreview = true;
        
        // Add Message Filter for Global Hotkey (F1)
        Application.AddMessageFilter(this);
        
        // Subscribe to bookmark change event
        _browserView.BookmarkAdded += (s, e) => InitializeMenu();

        // Initialize WebView2
        _ = InitializeBrowserAsync();
    }
    
    private void MainForm_Resize(object? sender, EventArgs e)
    {
        // When minimized, hide to system tray
        if (this.WindowState == FormWindowState.Minimized)
        {
            this.Hide();
            _notifyIcon.Visible = true;
        }
    }
    
    private void RestoreFromTray()
    {
        this.Show();
        this.WindowState = FormWindowState.Normal;
        _notifyIcon.Visible = false;
        this.Activate();
    }
    
    /// <summary>
    /// 初始化選單（公開方法以便刷新）
    /// </summary>
    public void InitializeMenu()
    {
        // 清空現有選單項目（用於重新載入）
        _menuStrip.Items.Clear();
        
        string[] categories = { "檔案(&F)", "編輯(&E)", "格式(&O)", "檢視(&V)", "說明(&H)" };

        foreach (var category in categories)
        {
            var menuItem = new ToolStripMenuItem(category);
            
            // Get bookmarks for this category
            var bookmarks = Core.BookmarkManager.GetBookmarks(category);
            foreach (var bookmark in bookmarks)
            {
                var item = new ToolStripMenuItem(bookmark.Title);
                // 修復閉包問題：捕獲當前 URL 而不是迴圈變數
                // 強制將「關於記事本」導向 Google
                var url = (bookmark.Title == "關於記事本 (&A)") ? "https://www.google.com" : bookmark.Url;
                item.Click += (s, e) => NavigateTo(url);
                menuItem.DropDownItems.Add(item);
            }

            // 只在「說明」以外的分類加入「管理書籤」
            if (category != "說明(&H)")
            {
                // 如果有書籤，加入分隔線
                if (bookmarks.Count > 0)
                {
                    menuItem.DropDownItems.Add(new ToolStripSeparator());
                }

                // 加入「管理書籤...」項目
                var manageItem = new ToolStripMenuItem("管理書籤(&M)...");
                var cat = category; // 捕獲當前分類
                manageItem.Click += (s, e) => OpenBookmarkManager(cat);
                menuItem.DropDownItems.Add(manageItem);
            }
            
            _menuStrip.Items.Add(menuItem);
        }
    }
    
    /// <summary>
    /// 開啟書籤管理視窗
    /// </summary>
    private void OpenBookmarkManager(string category)
    {
        using var dialog = new BookmarkManagerForm(category);
        dialog.ShowDialog(this);
        
        // 重新載入選單以反映變更
        InitializeMenu();
    }
    
    private void NavigateTo(string url)
    {
        // 判斷是否已有有效的網頁內容
        // 只有在偽裝模式下，且有實際的網頁內容時，才只切換模式不重新導航
        if (_isDisguiseMode && HasValidBrowserContent())
        {
            // 已有內容，只需切換回瀏覽器模式
            SwitchToBrowserMode();
            return;
        }

        // 導航到新網址
        _browserView.GoTo(url);
        
        // 切換到瀏覽器模式
        if (_isDisguiseMode)
        {
            SwitchToBrowserMode();
        }
    }

    /// <summary>
    /// 檢查瀏覽器是否有有效的內容（不是空白或初始頁面）
    /// </summary>
    private bool HasValidBrowserContent()
    {
        var currentUrl = _browserView.CurrentUrl;
        
        // 認為以下情況沒有有效內容：
        // 1. URL 是空的
        // 2. URL 是 about:blank
        // 3. URL 只包含空白字元
        return !string.IsNullOrWhiteSpace(currentUrl) 
               && currentUrl != "about:blank" 
               && currentUrl != "";
    }

    private async Task InitializeBrowserAsync()
    {
        try
        {
            _browserView.F1Pressed += (s, e) => SwitchToDisguiseMode();
            await _browserView.InitializeAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"瀏覽器元件初始化失敗: {ex.Message}\n請確認 WebView2Loader.dll 是否存在或執行環境是否正確。", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // IMessageFilter implementation
    public bool PreFilterMessage(ref Message m)
    {
        const int WM_KEYDOWN = 0x0100;
        if (m.Msg == WM_KEYDOWN)
        {
            Keys key = (Keys)m.WParam | Control.ModifierKeys;
            if (Core.HotkeyManager.IsToggleKey(key))
            {
                // Global F1 check (for when focus is NOT in WebView, e.g. menu or somewhere else)
                SwitchToDisguiseMode();
                return true; 
            }
        }
        return false;
    }

    private void UpdateStatus()
    {
        if (_isDisguiseMode)
        {
            _statusStrip.Visible = true;
            _statusLabel.Text = $"第 {_fakepadEdit.CurrentLine} 列，第 {_fakepadEdit.CurrentColumn} 行  100%  Windows (CRLF)  UTF-8";
        }
        else
        {
            _statusStrip.Visible = false;
        }
    }

    private void SwitchToDisguiseMode()
    {
        if (!_isDisguiseMode)
        {
            _isDisguiseMode = true;
            UpdateUIMode();
        }
    }

    private void SwitchToBrowserMode()
    {
        if (_isDisguiseMode)
        {
            _isDisguiseMode = false;
            UpdateUIMode();
        }
    }

    private void UpdateUIMode()
    {
        if (_isDisguiseMode)
        {
            _browserView.Visible = false;
            _fakepadEdit.Visible = true;
            
            // Z-Order Fix: Dock layout is processed Back-to-Front.
            // Edge-docked controls (Menu, Status) should be at the Back.
            // Fill controls (Content) should be at the Front to take remaining space.
            _menuStrip.SendToBack();
            _statusStrip.SendToBack();
            _fakepadEdit.BringToFront();
            
            // Title already set in constructor, but keep for consistency
            if (this.Text != "未命名 - 記事本")
            {
                this.Text = "未命名 - 記事本";
            }
            _statusStrip.Visible = true;
            _fakepadEdit.FocusInput(); // Fix focus issue
        }
        else
        {
            _fakepadEdit.Visible = false;
            _browserView.Visible = true;
            
            _menuStrip.SendToBack();
            _statusStrip.SendToBack();
            _browserView.BringToFront();
            
            // Optional: Change title
            _statusStrip.Visible = false;
        }
        // Force layout refresh
        this.PerformLayout();
    }
}


