using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProjectTasksApi.DTOs;
using TaskModel = ProjectTasksApi.Models.Task;

namespace ProjectTasksApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly IMapper _mapper;

        // Тимчасове сховище в пам'яті для демонстрації роботи CRUD
        private static readonly List<TaskModel> _tasks = new()
        {
            new TaskModel
            {
                Id = 1,
                Description = "Налаштувати AutoMapper у проєкті",
                DueDate = new DateTime(2026, 12, 10),
                AssignedTo = "Віталік",
                Status = "In Progress"
            },
            new TaskModel
            {
                Id = 2,
                Description = "Протестувати API у Swagger",
                DueDate = new DateTime(2026, 12, 12),
                AssignedTo = "Олексій",
                Status = "New"
            }
        };

        public TasksController(IMapper mapper)
        {
            _mapper = mapper;
        }

        // 1. Отримання списку завдань
        [HttpGet]
        public ActionResult<List<TaskDto>> GetTasks()
        {
            var taskDtos = _mapper.Map<List<TaskDto>>(_tasks);
            return Ok(taskDtos);
        }

        // 2. Створення нового завдання
        [HttpPost]
        public ActionResult<TaskDto> CreateTask([FromBody] TaskDto taskDto)
        {
            var newTask = _mapper.Map<TaskModel>(taskDto);
            newTask.Id = _tasks.Count > 0 ? _tasks.Max(t => t.Id) + 1 : 1;

            _tasks.Add(newTask);

            var resultDto = _mapper.Map<TaskDto>(newTask);
            return CreatedAtAction(nameof(GetTasks), new { id = newTask.Id }, resultDto);
        }

        // 3. Оновлення статусу завдання
        [HttpPatch("{id}/status")]
        public ActionResult<TaskDto> UpdateTaskStatus(int id, [FromBody] string newStatus)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
            {
                return NotFound($"Завдання з Id = {id} не знайдено.");
            }

            task.Status = newStatus;
            var updatedDto = _mapper.Map<TaskDto>(task);
            return Ok(updatedDto);
        }

        // 4. Видалення завдання
        [HttpDelete("{id}")]
        public IActionResult DeleteTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
            {
                return NotFound($"Завдання з Id = {id} не знайдено.");
            }

            _tasks.Remove(task);
            return NoContent();
        }
    }
}