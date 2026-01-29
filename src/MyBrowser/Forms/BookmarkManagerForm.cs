namespace MyBrowser.Forms;

/// <summary>
/// 書籤管理視窗
/// </summary>
public class BookmarkManagerForm : Form
{
    private readonly string _categoryName;
    private readonly ListBox _bookmarkListBox;
    private readonly Button _addButton;
    private readonly Button _editButton;
    private readonly Button _deleteButton;
    private readonly Button _moveUpButton;
    private readonly Button _moveDownButton;
    private readonly Button _closeButton;
    private readonly Label _categoryLabel;

    public BookmarkManagerForm(string categoryName)
    {
        _categoryName = categoryName;

        // 表單設定
        this.Text = $"管理書籤 - {categoryName}";
        this.FormBorderStyle = FormBorderStyle.Sizable;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Size = new Size(600, 450);
        this.MinimumSize = new Size(500, 400);

        // 分類標籤
        _categoryLabel = new Label
        {
            Text = $"分類：{categoryName}",
            Location = new Point(15, 15),
            Size = new Size(570, 25),
            Font = new Font(this.Font.FontFamily, 10, FontStyle.Bold),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        this.Controls.Add(_categoryLabel);

        // 書籤列表
        _bookmarkListBox = new ListBox
        {
            Location = new Point(15, 50),
            Size = new Size(440, 310),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right,
            SelectionMode = SelectionMode.One
        };
        _bookmarkListBox.DoubleClick += BookmarkListBox_DoubleClick;
        this.Controls.Add(_bookmarkListBox);

        // 按鈕區域
        int buttonX = 470;
        int buttonY = 50;
        int buttonWidth = 100;
        int buttonHeight = 30;
        int buttonSpacing = 10;

        // 新增按鈕
        _addButton = new Button
        {
            Text = "新增(&A)...",
            Location = new Point(buttonX, buttonY),
            Size = new Size(buttonWidth, buttonHeight),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        _addButton.Click += AddButton_Click;
        this.Controls.Add(_addButton);
        buttonY += buttonHeight + buttonSpacing;

        // 編輯按鈕
        _editButton = new Button
        {
            Text = "編輯(&E)...",
            Location = new Point(buttonX, buttonY),
            Size = new Size(buttonWidth, buttonHeight),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        _editButton.Click += EditButton_Click;
        this.Controls.Add(_editButton);
        buttonY += buttonHeight + buttonSpacing;

        // 刪除按鈕
        _deleteButton = new Button
        {
            Text = "刪除(&D)",
            Location = new Point(buttonX, buttonY),
            Size = new Size(buttonWidth, buttonHeight),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        _deleteButton.Click += DeleteButton_Click;
        this.Controls.Add(_deleteButton);
        buttonY += buttonHeight + buttonSpacing * 2;

        // 上移按鈕
        _moveUpButton = new Button
        {
            Text = "上移(&U)",
            Location = new Point(buttonX, buttonY),
            Size = new Size(buttonWidth, buttonHeight),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        _moveUpButton.Click += MoveUpButton_Click;
        this.Controls.Add(_moveUpButton);
        buttonY += buttonHeight + buttonSpacing;

        // 下移按鈕
        _moveDownButton = new Button
        {
            Text = "下移(&W)",
            Location = new Point(buttonX, buttonY),
            Size = new Size(buttonWidth, buttonHeight),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        _moveDownButton.Click += MoveDownButton_Click;
        this.Controls.Add(_moveDownButton);

        // 關閉按鈕
        _closeButton = new Button
        {
            Text = "關閉",
            Location = new Point(470, 375),
            Size = new Size(100, 35),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            DialogResult = DialogResult.OK
        };
        this.Controls.Add(_closeButton);
        this.AcceptButton = _closeButton;

        // 載入書籤
        LoadBookmarks();
        UpdateButtonStates();
        
        _bookmarkListBox.SelectedIndexChanged += (s, e) => UpdateButtonStates();
    }

    /// <summary>
    /// 載入書籤到列表
    /// </summary>
    private void LoadBookmarks()
    {
        _bookmarkListBox.Items.Clear();
        var bookmarks = Core.BookmarkManager.GetBookmarks(_categoryName);
        
        foreach (var bookmark in bookmarks)
        {
            _bookmarkListBox.Items.Add($"{bookmark.Title} - {bookmark.Url}");
        }
    }

    /// <summary>
    /// 更新按鈕狀態
    /// </summary>
    private void UpdateButtonStates()
    {
        int selectedIndex = _bookmarkListBox.SelectedIndex;
        int totalCount = _bookmarkListBox.Items.Count;

        _editButton.Enabled = selectedIndex >= 0;
        _deleteButton.Enabled = selectedIndex >= 0;
        _moveUpButton.Enabled = selectedIndex > 0;
        _moveDownButton.Enabled = selectedIndex >= 0 && selectedIndex < totalCount - 1;
    }

    /// <summary>
    /// 新增書籤
    /// </summary>
    private void AddButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new EditBookmarkDialog("", "https://");
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            Core.BookmarkManager.AddBookmark(_categoryName, dialog.BookmarkTitle, dialog.BookmarkUrl);
            LoadBookmarks();
            _bookmarkListBox.SelectedIndex = _bookmarkListBox.Items.Count - 1;
        }
    }

    /// <summary>
    /// 編輯書籤
    /// </summary>
    private void EditButton_Click(object? sender, EventArgs e)
    {
        int index = _bookmarkListBox.SelectedIndex;
        if (index < 0) return;

        var bookmarks = Core.BookmarkManager.GetBookmarks(_categoryName);
        if (index >= bookmarks.Count) return;

        var bookmark = bookmarks[index];
        using var dialog = new EditBookmarkDialog(bookmark.Title, bookmark.Url);
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            Core.BookmarkManager.UpdateBookmark(_categoryName, index, dialog.BookmarkTitle, dialog.BookmarkUrl);
            LoadBookmarks();
            _bookmarkListBox.SelectedIndex = index;
        }
    }

    /// <summary>
    /// 雙擊列表項目進入編輯
    /// </summary>
    private void BookmarkListBox_DoubleClick(object? sender, EventArgs e)
    {
        if (_bookmarkListBox.SelectedIndex >= 0)
        {
            EditButton_Click(sender, e);
        }
    }

    /// <summary>
    /// 刪除書籤
    /// </summary>
    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        int index = _bookmarkListBox.SelectedIndex;
        if (index < 0) return;

        var result = MessageBox.Show(
            "確定要刪除這個書籤嗎？",
            "確認刪除",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (result == DialogResult.Yes)
        {
            Core.BookmarkManager.DeleteBookmark(_categoryName, index);
            LoadBookmarks();
            
            // 選擇下一個項目
            if (_bookmarkListBox.Items.Count > 0)
            {
                if (index >= _bookmarkListBox.Items.Count)
                    index = _bookmarkListBox.Items.Count - 1;
                _bookmarkListBox.SelectedIndex = index;
            }
        }
    }

    /// <summary>
    /// 上移書籤
    /// </summary>
    private void MoveUpButton_Click(object? sender, EventArgs e)
    {
        int index = _bookmarkListBox.SelectedIndex;
        if (index <= 0) return;

        Core.BookmarkManager.MoveBookmarkUp(_categoryName, index);
        LoadBookmarks();
        _bookmarkListBox.SelectedIndex = index - 1;
    }

    /// <summary>
    /// 下移書籤
    /// </summary>
    private void MoveDownButton_Click(object? sender, EventArgs e)
    {
        int index = _bookmarkListBox.SelectedIndex;
        if (index < 0 || index >= _bookmarkListBox.Items.Count - 1) return;

        Core.BookmarkManager.MoveBookmarkDown(_categoryName, index);
        LoadBookmarks();
        _bookmarkListBox.SelectedIndex = index + 1;
    }
}

/// <summary>
/// 編輯書籤對話框（用於書籤管理視窗）
/// </summary>
public class EditBookmarkDialog : Form
{
    private readonly TextBox _titleTextBox;
    private readonly TextBox _urlTextBox;
    private readonly Button _okButton;
    private readonly Button _cancelButton;

    public string BookmarkTitle => _titleTextBox.Text.Trim();
    public string BookmarkUrl => _urlTextBox.Text.Trim();

    public EditBookmarkDialog(string title, string url)
    {
        // 表單設定
        this.Text = string.IsNullOrEmpty(title) ? "新增書籤" : "編輯書籤";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Size = new Size(450, 180);

        // 標題標籤
        var titleLabel = new Label
        {
            Text = "書籤名稱(&N):",
            Location = new Point(20, 20),
            Size = new Size(100, 23),
            TextAlign = ContentAlignment.MiddleLeft
        };
        this.Controls.Add(titleLabel);

        // 標題文字框
        _titleTextBox = new TextBox
        {
            Text = title,
            Location = new Point(120, 20),
            Size = new Size(300, 23),
            TabIndex = 0
        };
        this.Controls.Add(_titleTextBox);

        // 網址標籤
        var urlLabel = new Label
        {
            Text = "網址(&U):",
            Location = new Point(20, 55),
            Size = new Size(100, 23),
            TextAlign = ContentAlignment.MiddleLeft
        };
        this.Controls.Add(urlLabel);

        // 網址文字框
        _urlTextBox = new TextBox
        {
            Text = url,
            Location = new Point(120, 55),
            Size = new Size(300, 23),
            TabIndex = 1
        };
        this.Controls.Add(_urlTextBox);

        // 確定按鈕
        _okButton = new Button
        {
            Text = "確定",
            Location = new Point(250, 100),
            Size = new Size(80, 30),
            TabIndex = 2,
            DialogResult = DialogResult.OK
        };
        _okButton.Click += OkButton_Click;
        this.Controls.Add(_okButton);

        // 取消按鈕
        _cancelButton = new Button
        {
            Text = "取消",
            Location = new Point(340, 100),
            Size = new Size(80, 30),
            TabIndex = 3,
            DialogResult = DialogResult.Cancel
        };
        this.Controls.Add(_cancelButton);

        // 設定預設按鈕
        this.AcceptButton = _okButton;
        this.CancelButton = _cancelButton;
    }

    private void OkButton_Click(object? sender, EventArgs e)
    {
        string title = _titleTextBox.Text.Trim();
        string url = _urlTextBox.Text.Trim();

        // 驗證
        if (string.IsNullOrEmpty(title))
        {
            MessageBox.Show("請輸入書籤名稱。", "驗證錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _titleTextBox.Focus();
            this.DialogResult = DialogResult.None;
            return;
        }

        if (string.IsNullOrEmpty(url))
        {
            MessageBox.Show("請輸入網址。", "驗證錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _urlTextBox.Focus();
            this.DialogResult = DialogResult.None;
            return;
        }

        if (!url.StartsWith("http://") && !url.StartsWith("https://") && !url.StartsWith("about:"))
        {
            MessageBox.Show("網址必須以 http://, https:// 或 about: 開頭。", "驗證錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _urlTextBox.Focus();
            this.DialogResult = DialogResult.None;
            return;
        }
    }
}
