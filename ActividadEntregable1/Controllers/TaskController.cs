using ActividadEntregable1.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ActividadEntregable1.Controllers
{
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskServices _taskServices;

        public TaskController(ITaskServices taskServices)
        {
            _taskServices = taskServices;
        }

        [HttpPost("api/tasks")]
        public IActionResult AddTask([FromBody] Models.TaskModel task)
        {
            _taskServices.AddTask(task);
            return Ok("Tarea creada exitosamente.");
        }

        [HttpGet("api/tareas")]
        public IActionResult GetTareas()
        {
            var tasks = _taskServices.GetAllTasks();

            var result = tasks.Select(t => new {
                titulo = t.Title,
                descripcion = t.Description,
                estado = t.IsCompleted ? "Completada" : "Pendiente"
            });

            return Ok(result);
        }

    }
}
