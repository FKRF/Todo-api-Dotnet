using System.ComponentModel.DataAnnotations;

namespace ToDoApi.Models;

public class TodoItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required(ErrorMessage = "Type a title")]
    public string Title { get; set; }
    // public string? Description { get; set; }
    // public bool IsDone { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}