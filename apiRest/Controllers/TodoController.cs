using Microsoft.AspNetCore.Mvc;
using apiRest.Models;
using apiRest.Controllers;
using Microsoft.AspNetCore.Authorization; // Para acessar AuthController.LoggedUsers

namespace apiRest.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private static List<TodoItem> todos = new List<TodoItem>()
        {
            new TodoItem() { Id = 1, Title = "Hello", IsCompleted = false}
        };

        
        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> GetAll()
        {
            return Ok(todos);
        }

        [HttpGet("{id}")]
        public ActionResult<TodoItem> Get(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) return NotFound();
            return Ok(todo);
        }

        [HttpPost]
        public ActionResult<TodoItem> Create(TodoItem item)
        {
            item.Id = todos.Count > 0 ? todos.Max(t => t.Id) + 1 : 1;
            todos.Add(item);
            return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, TodoItem item)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) return NotFound();
            todo.Title = item.Title;
            todo.IsCompleted = item.IsCompleted;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) return NotFound();
            todos.Remove(todo);
            return NoContent();
        }
    }
}