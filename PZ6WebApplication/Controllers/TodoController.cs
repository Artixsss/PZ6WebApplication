using Microsoft.AspNetCore.Mvc;

namespace PZ6WebApplication.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TodoController : Controller
    {
        private readonly TodoStorage _storage;

        public TodoController(TodoStorage storage)
        {
            _storage = storage;
        }

        // 1) Посмотреть список всех дел (GET "/Todo/")
        [HttpGet]
        public List<TodoItem> GetAll()
        {
            return _storage.Tasks;
        }

        // 2) Посмотреть дело по ID (GET "/Todo/{id}")
        [HttpGet("{id:int}")]
        public TodoItem? GetById(int id)
        {
            return _storage.Tasks.FirstOrDefault(t => t.Id == id);
        }

        // 3) Добавить новое дело (POST "/Todo/add/?text=...&status=...")
        [HttpPost("add")]
        public TodoItem Add([FromQuery] string text, [FromQuery] string status)
        {
            // id сделаем простым способом: maxId + 1
            int newId = _storage.Tasks.Count == 0 ? 1 : _storage.Tasks.Max(t => t.Id) + 1;

            var item = new TodoItem
            {
                Id = newId,
                Text = text,
                Status = status
            };

            _storage.Tasks.Add(item);
            return item;
        }

        // 4) Обновить статус по ID (PUT "/Todo/update/{id}/?status=done")
        [HttpPut("update/{id:int}")]
        public TodoItem? UpdateStatus(int id, [FromQuery] string status)
        {
            var item = _storage.Tasks.FirstOrDefault(t => t.Id == id);
            if (item == null) return null;

            item.Status = status;
            return item;
        }

        // 5) Удалить по ID (DELETE "/Todo/delete/{id}")
        [HttpDelete("delete/{id:int}")]
        public string Delete(int id)
        {
            var item = _storage.Tasks.FirstOrDefault(t => t.Id == id);
            if (item == null) return $"Todo with id={id} not found";

            _storage.Tasks.Remove(item);
            return $"Deleted todo with id={id}";
        }
    }
}
