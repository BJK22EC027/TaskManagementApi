
using TaskManagementApi.Models;

namespace TaskManagementApi.Services
{
    public interface ITaskService
    {
        List<TaskItem> GetAll();

        TaskItem? GetById(int id);

        TaskItem Add(TaskItem task);

        bool Update(int id, TaskItem updatedTask);

        bool Delete(int id);
    }
}
