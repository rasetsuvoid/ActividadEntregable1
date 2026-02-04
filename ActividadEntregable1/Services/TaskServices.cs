using ActividadEntregable1.Interface;
using ActividadEntregable1.Models;
using System.Collections.Generic;
using System.Linq;

namespace ActividadEntregable1.Services
{
    public class TaskServices : ITaskServices
    {
        // lista instanciada
        private List<TaskModel> _tasks = new List<TaskModel>();
        private int _nextId = 1;

        public TaskServices()
        {
        }

        public void AddTask(TaskModel task)
        {
            if (task == null) return;
            task.Id = _nextId++;
            _tasks.Add(new TaskModel
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted
            });
        }

        public IEnumerable<TaskModel> GetAllTasks()
        {
            // Return a copy to avoid external modification
            return _tasks.Select(t => new TaskModel
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                IsCompleted = t.IsCompleted
            }).ToList();
        }

        public void DeleteTask(int id)
        {
            throw new NotImplementedException();
        }

        public TaskModel GetTask(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateTask(TaskModel task)
        {
            throw new NotImplementedException();
        }
    }
}
