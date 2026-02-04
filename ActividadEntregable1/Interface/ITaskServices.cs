namespace ActividadEntregable1.Interface
{
    public interface ITaskServices
    {
        void AddTask(Models.TaskModel task);
        System.Collections.Generic.IEnumerable<Models.TaskModel> GetAllTasks();
        Models.TaskModel GetTask(int id);
        void UpdateTask(Models.TaskModel task);
        void DeleteTask(int id);
    }
}
