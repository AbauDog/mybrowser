using System.Text.Json;

namespace MyBrowser.Core;

/// <summary>
/// 書籤資料模型
/// </summary>
public class Bookmark
{
    public string Title { get; set; } = "";
    public string Url { get; set; } = "";
}

/// <summary>
/// 書籤分類模型
/// </summary>
public class BookmarkCategory
{
    public string Name { get; set; } = "";
    public List<Bookmark> Bookmarks { get; set; } = new();
}

/// <summary>
/// 書籤資料根模型
/// </summary>
public class BookmarkData
{
    public List<BookmarkCategory> Categories { get; set; } = new();
}

/// <summary>
/// 書籤管理器 - 負責書籤的儲存、載入和管理
/// </summary>
public static class BookmarkManager
{
    private static BookmarkData _data = new();
    private static readonly string _appDataFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "MyBrowser"
    );
    private static readonly string _bookmarkFile = Path.Combine(_appDataFolder, "bookmarks.json");

    /// <summary>
    /// 從 JSON 檔案載入書籤
    /// </summary>
    public static void LoadBookmarks()
    {
        try
        {
            // 確保目錄存在
            Directory.CreateDirectory(_appDataFolder);

            if (File.Exists(_bookmarkFile))
            {
                string json = File.ReadAllText(_bookmarkFile);
                var data = JsonSerializer.Deserialize<BookmarkData>(json);
                if (data != null)
                {
                    _data = data;
                    return;
                }
            }

            // 檔案不存在或解析失敗，建立預設書籤
            CreateDefaultBookmarks();
            SaveBookmarks();
        }
        catch (Exception ex)
        {
            // 載入失敗，使用預設書籤
            CreateDefaultBookmarks();
            Console.WriteLine($"載入書籤失敗: {ex.Message}");
        }
    }

    /// <summary>
    /// 儲存書籤到 JSON 檔案
    /// </summary>
    public static void SaveBookmarks()
    {
        try
        {
            Directory.CreateDirectory(_appDataFolder);
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_data, options);
            File.WriteAllText(_bookmarkFile, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"儲存書籤失敗: {ex.Message}");
        }
    }

    /// <summary>
    /// 建立預設書籤
    /// </summary>
    private static void CreateDefaultBookmarks()
    {
        _data = new BookmarkData
        {
            Categories = new List<BookmarkCategory>
            {
                new BookmarkCategory
                {
                    Name = "檔案(&F)",
                    Bookmarks = new List<Bookmark>
                    {
                        new Bookmark { Title = "Google (&G)", Url = "https://www.google.com" },
                        new Bookmark { Title = "Facebook (&F)", Url = "https://www.facebook.com/?ref=tn_tnmn" }
                    }
                },
                new BookmarkCategory
                {
                    Name = "編輯(&E)",
                    Bookmarks = new List<Bookmark>
                    {
                        new Bookmark { Title = "GitHub (&H)", Url = "https://github.com" },
                        new Bookmark { Title = "YouTube (&Y)", Url = "https://www.youtube.com/" }
                    }
                },
                new BookmarkCategory
                {
                    Name = "格式(&O)",
                    Bookmarks = new List<Bookmark>()
                },
                new BookmarkCategory
                {
                    Name = "檢視(&V)",
                    Bookmarks = new List<Bookmark>()
                },
                new BookmarkCategory
                {
                    Name = "說明(&H)",
                    Bookmarks = new List<Bookmark>
                    {
                        new Bookmark { Title = "關於記事本 (&A)", Url = "https://www.google.com" }
                    }
                }
            }
        };
    }

    /// <summary>
    /// 取得指定分類的書籤列表
    /// </summary>
    public static List<Bookmark> GetBookmarks(string category)
    {
        var cat = _data.Categories.FirstOrDefault(c => c.Name == category);
        return cat?.Bookmarks ?? new List<Bookmark>();
    }

    /// <summary>
    /// 取得所有分類名稱
    /// </summary>
    public static List<string> GetCategories()
    {
        return _data.Categories.Select(c => c.Name).ToList();
    }

    /// <summary>
    /// 新增書籤到指定分類
    /// </summary>
    public static void AddBookmark(string category, string title, string url)
    {
        var cat = _data.Categories.FirstOrDefault(c => c.Name == category);
        if (cat != null)
        {
            cat.Bookmarks.Add(new Bookmark { Title = title, Url = url });
            SaveBookmarks();
        }
    }

    /// <summary>
    /// 更新書籤
    /// </summary>
    public static void UpdateBookmark(string category, int index, string newTitle, string newUrl)
    {
        var cat = _data.Categories.FirstOrDefault(c => c.Name == category);
        if (cat != null && index >= 0 && index < cat.Bookmarks.Count)
        {
            cat.Bookmarks[index].Title = newTitle;
            cat.Bookmarks[index].Url = newUrl;
            SaveBookmarks();
        }
    }

    /// <summary>
    /// 刪除書籤
    /// </summary>
    public static void DeleteBookmark(string category, int index)
    {
        var cat = _data.Categories.FirstOrDefault(c => c.Name == category);
        if (cat != null && index >= 0 && index < cat.Bookmarks.Count)
        {
            cat.Bookmarks.RemoveAt(index);
            SaveBookmarks();
        }
    }

    /// <summary>
    /// 向上移動書籤
    /// </summary>
    public static void MoveBookmarkUp(string category, int index)
    {
        var cat = _data.Categories.FirstOrDefault(c => c.Name == category);
        if (cat != null && index > 0 && index < cat.Bookmarks.Count)
        {
            var temp = cat.Bookmarks[index];
            cat.Bookmarks[index] = cat.Bookmarks[index - 1];
            cat.Bookmarks[index - 1] = temp;
            SaveBookmarks();
        }
    }

    /// <summary>
    /// 向下移動書籤
    /// </summary>
    public static void MoveBookmarkDown(string category, int index)
    {
        var cat = _data.Categories.FirstOrDefault(c => c.Name == category);
        if (cat != null && index >= 0 && index < cat.Bookmarks.Count - 1)
        {
            var temp = cat.Bookmarks[index];
            cat.Bookmarks[index] = cat.Bookmarks[index + 1];
            cat.Bookmarks[index + 1] = temp;
            SaveBookmarks();
        }
    }
}
