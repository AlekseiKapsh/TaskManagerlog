using System.Collections.Generic;
using System.Linq;
using Serilog;

namespace TaskManager
{
    public class TaskManager
    {
        private List<TaskItem> _tasks = new List<TaskItem>();
        private int _nextId = 1;

        public TaskItem AddTask(string title, string description = "")
        {
            var task = new TaskItem
            {
                Id = _nextId++,
                Title = title,
                Description = description,
                IsCompleted = false
            };

            _tasks.Add(task);

            Log.Information("Добавлена задача: {Id} - {Title}", task.Id, task.Title);
            Log.Debug("Подробности: {@Task}", task);

            return task;
        }

        public bool RemoveTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                Log.Warning("Задача #{Id} не найдена для удаления", id);
                return false;
            }

            _tasks.Remove(task);
            Log.Information("Удалена задача: {Id} - {Title}", task.Id, task.Title);
            return true;
        }

        public void CompleteTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                Log.Warning("Задача #{Id} не найдена для завершения", id);
                return;
            }

            task.IsCompleted = true;
            Log.Information("Завершена задача: {Id} - {Title}", task.Id, task.Title);
        }

        public List<TaskItem> GetAllTasks()
        {
            Log.Debug("Получение списка задач. Всего: {Count}", _tasks.Count);
            return _tasks.ToList();
        }

        public List<TaskItem> GetPendingTasks()
        {
            var pending = _tasks.Where(t => !t.IsCompleted).ToList();
            Log.Debug("Незавершенных задач: {Count}", pending.Count);
            return pending;
        }
    }
}