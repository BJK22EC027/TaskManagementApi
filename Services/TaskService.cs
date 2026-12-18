
using TaskManagementApi.Models;

namespace TaskManagementApi.Services
{
    public class TaskService : ITaskService
    {
        private readonly List<TaskItem> _tasks = new();

        public List<TaskItem> GetAll()
        {
            return _tasks;
        }

        public TaskItem? GetById(int id)
        {
            return _tasks.Find(t => t.Id == id);
        }

        // Add New Task with Automatic ID
        public TaskItem Add(TaskItem task)
        {
            task.Id = _tasks.Count == 0
                ? 1
                : _tasks.Max(t => t.Id) + 1;

            _tasks.Add(task);

            return task;
        }

        public bool Update(int id, TaskItem updatedTask)
        {
            var task = GetById(id);

            if (task == null)
                return false;

            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;
            task.Status = updatedTask.Status;

            return true;
        }

        public bool Delete(int id)
        {
            var task = GetById(id);

            if (task == null)
                return false;

            _tasks.Remove(task);
            return true;
        }
    }
}