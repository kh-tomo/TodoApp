namespace TodoApp.Model;

public class TodoItem
{
   /// <summary>
   /// Gets or sets the todo item's identifier.ToDo ID
   /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// タイトル
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 詳細説明
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 期限日
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// 完了状態
    /// </summary>
    public bool IsCompleted { get; set; } = false;

    /// <summary>
    /// 登録日時
    /// </summary>
    private DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 更新日時
    /// </summary>
    private DateTime UpdatedAt { get; set; } = DateTime.Now;

}