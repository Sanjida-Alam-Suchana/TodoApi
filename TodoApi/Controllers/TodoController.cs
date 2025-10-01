using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using TodoApi.Model;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    // In-memory list to store Todo items (static so it persists across requests)
    private static List<TodoItem> _todoItems = new List<TodoItem>();
    private static int _nextId = 1;

    // GET: api/todo - Retrieve all To-Do items
    [HttpGet]
    public ActionResult<IEnumerable<TodoItem>> GetAll()
    {
        return Ok(_todoItems);
    }

    // GET: api/todo/{id} - Retrieve a specific To-Do item by ID
    [HttpGet("{id}")]
    public ActionResult<TodoItem> GetById(int id)
    {
        var item = _todoItems.FirstOrDefault(t => t.Id == id);
        if (item == null)
        {
            return NotFound();
        }
        return Ok(item);
    }

    // POST: api/todo - Add a new To-Do item
    [HttpPost]
    public ActionResult<TodoItem> Add(TodoItem newItem)
    {
        newItem.Id = _nextId++;
        _todoItems.Add(newItem);
        return CreatedAtAction(nameof(GetById), new { id = newItem.Id }, newItem);
    }

    // PUT: api/todo/{id} - Update an existing To-Do item
    [HttpPut("{id}")]
    public ActionResult Update(int id, TodoItem updatedItem)
    {
        var item = _todoItems.FirstOrDefault(t => t.Id == id);
        if (item == null)
        {
            return NotFound();
        }
        item.Title = updatedItem.Title;
        item.IsCompleted = updatedItem.IsCompleted;
        return NoContent();
    }

    // DELETE: api/todo/{id} - Delete a To-Do item
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        var item = _todoItems.FirstOrDefault(t => t.Id == id);
        if (item == null)
        {
            return NotFound();
        }
        _todoItems.Remove(item);
        return NoContent();
    }
}