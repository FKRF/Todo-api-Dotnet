using Microsoft.AspNetCore.Mvc;
using ToDoApi.Models;

namespace ToDoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private static readonly List<TodoItem> _todoItems = new();

    [HttpGet]
    public ActionResult<List<TodoItem>> Get()
    {
        return Ok(_todoItems);
    }

    [HttpGet("{id}")]
    public ActionResult<TodoItem> GetById(Guid id)
    {
        var todoItem = _todoItems.FirstOrDefault(x => x.Id == id);
        return todoItem == null ? NotFound() : Ok(todoItem);
    }

    [HttpPost]
    public ActionResult<TodoItem> Create([FromBody] TodoItem newTodoItem)
    {
        _todoItems.Add(newTodoItem);
        return CreatedAtAction(nameof(GetById), new { id = newTodoItem.Id}, newTodoItem);
    }

    [HttpPut("{id}")]
    public ActionResult<TodoItem> Update(Guid id, [FromBody] TodoItem newTodoItem)
    {
        var todoItem = _todoItems.FirstOrDefault(x => x.Id == id);
        if (todoItem == null)
            return NotFound();
        todoItem.Title = newTodoItem.Title;
        // todoItem.Description = newTodoItem.Description;
        // todoItem.IsDone = newTodoItem.IsDone;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(Guid id)
    {
        var todoItem = _todoItems.FirstOrDefault(x => x.Id == id);
        if (todoItem == null)
            return NotFound();
        _todoItems.Remove(todoItem);
        return NoContent();
    }
}