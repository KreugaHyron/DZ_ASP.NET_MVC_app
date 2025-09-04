using TodoApp.Models;
using System.Collections.Generic;
using System.Linq;
using System;
using Task = TodoApp.Models.Task;

namespace TodoApp.Data
{
    public static class TaskRepository
    {
        private static List<Task> _tasks = new List<Task>();
        private static int _nextId = 1;

        public static List<Task> GetAll() => _tasks;

        public static Task GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

        public static void Add(Task task)
        {
            task.Id = _nextId++;
            task.CreatedAt = DateTime.Now;
            _tasks.Add(task);
        }

        public static void Update(Task task)
        {
            var existingTask = GetById(task.Id);
            if (existingTask != null)
            {
                existingTask.Title = task.Title;
                existingTask.Description = task.Description;
                existingTask.IsCompleted = task.IsCompleted;
            }
        }

        public static void Delete(int id)
        {
            var taskToDelete = GetById(id);
            if (taskToDelete != null)
            {
                _tasks.Remove(taskToDelete);
            }
        }
    }
}