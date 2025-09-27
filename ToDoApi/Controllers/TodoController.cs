using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoApi.Data;
using ToDoApi.Models;

namespace ToDoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly AppDbContext _context;
    public TodoController(AppDbContext appDbContext)
    {
        _context = appDbContext;
    }
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var todoItems = await _context.TodoItems.ToListAsync();
        return Ok(todoItems);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var todoItem = await _context.TodoItems.FirstOrDefaultAsync(x => x.Id == id);
        return todoItem == null ? NotFound() : Ok(todoItem);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TodoItem newTodoItem)
    {
        newTodoItem.Id = new Guid();
        await _context.TodoItems.AddAsync(newTodoItem);
        await _context.SaveChangesAsync();
        
        return CreatedAtAction(nameof(GetById), new { id = newTodoItem.Id}, newTodoItem);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] TodoItem updatedTodoItem)
    {
        var todoItem = await _context.TodoItems.FirstOrDefaultAsync(x => x.Id == id);
        if (todoItem == null)
            return NotFound();
        todoItem.Title = updatedTodoItem.Title;
        
        // todoItem.Description = updatedTodoItem.Description;
        // todoItem.IsDone = updatedTodoItem.IsDone;

        _context.Update(todoItem);
        await _context.SaveChangesAsync();
        
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var todoItem = await _context.TodoItems.FirstOrDefaultAsync(x => x.Id == id);
        if (todoItem == null)
            return NotFound();
        _context.Remove(todoItem);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}