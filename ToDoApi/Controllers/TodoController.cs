using Microsoft.AspNetCore.Mvc;
using ToDoApi.Models;

namespace ToDoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private static readonly List<TodoItem> _todoItems = new();

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_todoItems);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var todoItem = _todoItems.FirstOrDefault(x => x.Id == id);
        return todoItem == null ? NotFound() : Ok(todoItem);
    }

    [HttpPost]
    public IActionResult Create([FromBody] TodoItem newTodoItem)
    {
        _todoItems.Add(newTodoItem);
        return CreatedAtAction(nameof(GetById), new { id = newTodoItem.Id}, newTodoItem);
    }

    [HttpPut("{id}")]
    public IActionResult Update(Guid id, [FromBody] TodoItem updatedTodoItem)
    {
        var todoItem = _todoItems.FirstOrDefault(x => x.Id == id);
        if (todoItem == null)
            return NotFound();
        todoItem.Title = updatedTodoItem.Title;
        // todoItem.Description = updatedTodoItem.Description;
        // todoItem.IsDone = updatedTodoItem.IsDone;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        var todoItem = _todoItems.FirstOrDefault(x => x.Id == id);
        if (todoItem == null)
            return NotFound();
        _todoItems.Remove(todoItem);
        return NoContent();
    }
}