namespace MyBrowser.Forms;

/// <summary>
/// 加入書籤對話框
/// </summary>
public class AddBookmarkDialog : Form
{
    private readonly TextBox _titleTextBox;
    private readonly TextBox _urlTextBox;
    private readonly ComboBox _categoryComboBox;
    private readonly Button _okButton;
    private readonly Button _cancelButton;

    public AddBookmarkDialog(string title, string url)
    {
        // 表單設定
        this.Text = "加入書籤";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Size = new Size(450, 220);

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

        // 網址文字框（唯讀）
        _urlTextBox = new TextBox
        {
            Text = url,
            Location = new Point(120, 55),
            Size = new Size(300, 23),
            ReadOnly = true,
            BackColor = SystemColors.Control,
            TabStop = false
        };
        this.Controls.Add(_urlTextBox);

        // 分類標籤
        var categoryLabel = new Label
        {
            Text = "加入到(&C):",
            Location = new Point(20, 90),
            Size = new Size(100, 23),
            TextAlign = ContentAlignment.MiddleLeft
        };
        this.Controls.Add(categoryLabel);

        // 分類下拉選單
        _categoryComboBox = new ComboBox
        {
            Location = new Point(120, 90),
            Size = new Size(300, 23),
            DropDownStyle = ComboBoxStyle.DropDownList,
            TabIndex = 1
        };
        
        // 載入分類
        var categories = Core.BookmarkManager.GetCategories();
        foreach (var category in categories)
        {
            _categoryComboBox.Items.Add(category);
        }
        if (_categoryComboBox.Items.Count > 0)
        {
            _categoryComboBox.SelectedIndex = 0;
        }
        
        this.Controls.Add(_categoryComboBox);

        // 確定按鈕
        _okButton = new Button
        {
            Text = "確定",
            Location = new Point(250, 135),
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
            Location = new Point(340, 135),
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
        string category = _categoryComboBox.SelectedItem?.ToString() ?? "";

        // 驗證
        if (string.IsNullOrEmpty(title))
        {
            MessageBox.Show("請輸入書籤名稱。", "驗證錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _titleTextBox.Focus();
            this.DialogResult = DialogResult.None;
            return;
        }

        if (string.IsNullOrEmpty(category))
        {
            MessageBox.Show("請選擇分類。", "驗證錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _categoryComboBox.Focus();
            this.DialogResult = DialogResult.None;
            return;
        }

        // 加入書籤
        Core.BookmarkManager.AddBookmark(category, title, url);
    }
}
