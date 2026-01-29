namespace MyBrowser.Controls;

public class FakepadEdit : UserControl
{
    private TextBox _textBox = null!; // CS8618 fix: Initialized in InitializeComponent

    public FakepadEdit()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        _textBox = new TextBox();
        SuspendLayout();
        // 
        // _textBox
        // 
        _textBox.Dock = DockStyle.Fill;
        _textBox.Multiline = true;
        _textBox.ScrollBars = ScrollBars.Both;
        _textBox.Location = new Point(0, 0);
        _textBox.Name = "_textBox";
        _textBox.Size = new Size(150, 150);
        _textBox.TabIndex = 0;
        _textBox.BorderStyle = BorderStyle.None;
        _textBox.Font = new Font("Consolas", 11F, FontStyle.Regular, GraphicsUnit.Point);
        _textBox.AcceptsTab = true;
        _textBox.WordWrap = false;
        // 
        // FakepadEdit
        // 
        Controls.Add(_textBox);
        Name = "FakepadEdit";
        _textBox.Click += (s, e) => OnCursorPositionChanged();
        _textBox.KeyUp += (s, e) => OnCursorPositionChanged();
        ResumeLayout(false);
        PerformLayout();
    }

    public event EventHandler? CursorPositionChanged;

    public void FocusInput()
    {
        _textBox.Focus();
    }

    public int CurrentLine
    {
        get
        {
            int index = _textBox.SelectionStart;
            return _textBox.GetLineFromCharIndex(index) + 1;
        }
    }

    public int CurrentColumn
    {
        get
        {
            int index = _textBox.SelectionStart;
            int lineIndex = _textBox.GetLineFromCharIndex(index);
            int firstCharIndex = _textBox.GetFirstCharIndexFromLine(lineIndex);
            return index - firstCharIndex + 1;
        }
    }

    private void OnCursorPositionChanged()
    {
        CursorPositionChanged?.Invoke(this, EventArgs.Empty);
    }
}
