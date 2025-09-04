using Microsoft.AspNetCore.Mvc;
using TodoApp.Models;
using TodoApp.Data;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Task = TodoApp.Models.Task;

namespace TodoApp.Controllers
{
    public class TaskController : Controller
    {
        // GET: /Task/
        public IActionResult Index(string status, string sort)
        {
            var tasks = TaskRepository.GetAll().AsEnumerable();

            // Фільтрація
            if (!string.IsNullOrEmpty(status))
            {
                if (status.ToLower() == "completed")
                {
                    tasks = tasks.Where(t => t.IsCompleted);
                }
                else if (status.ToLower() == "pending")
                {
                    tasks = tasks.Where(t => !t.IsCompleted);
                }
            }

            // Сортування
            if (!string.IsNullOrEmpty(sort))
            {
                if (sort.ToLower() == "desc")
                {
                    tasks = tasks.OrderByDescending(t => t.CreatedAt);
                }
                else
                {
                    tasks = tasks.OrderBy(t => t.CreatedAt);
                }
            }
            
            if (!tasks.Any())
            {
                return Content("Немає завдань для відображення");
            }

            return View(tasks.ToList());
        }

        // GET: /Task/Details/5
        public IActionResult Details(int id)
        {
            var task = TaskRepository.GetById(id);
            if (task == null)
            {
                return NotFound();
            }
            return View(task);
        }

        // GET: /Task/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Task/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Task task)
        {
            if (string.IsNullOrWhiteSpace(task.Title))
            {
                // Повернення статус-коду 400
                return BadRequest("Заголовок завдання не може бути порожнім.");
            }
            
            TaskRepository.Add(task);
            return RedirectToAction("Index");
        }

        // POST: /Task/Complete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Complete(int id)
        {
            var task = TaskRepository.GetById(id);
            if (task == null)
            {
                return NotFound();
            }
            task.IsCompleted = true;
            TaskRepository.Update(task);
            return RedirectToAction("Index");
        }

        // POST: /Task/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            TaskRepository.Delete(id);
            return RedirectToAction("Index");
        }

        // GET: /Task/Search?keyword=test
        public IActionResult Search(string keyword)
        {
            var filteredTasks = TaskRepository.GetAll()
                .Where(t => t.Title.ToLower().Contains(keyword.ToLower()) || 
                            t.Description.ToLower().Contains(keyword.ToLower()))
                .ToList();
            return View("Index", filteredTasks);
        }

        // GET: /Task/GetTasksJson
        public IActionResult GetTasksJson()
        {
            var tasks = TaskRepository.GetAll();
            return Json(tasks);
        }

        // GET: /Task/DownloadTasks
        public IActionResult DownloadTasks()
        {
            var tasks = TaskRepository.GetAll();
            var content = new StringBuilder();
            foreach (var task in tasks)
            {
                content.AppendLine($"{task.Id}. {task.Title} - {(task.IsCompleted ? "Виконано" : "Не виконано")}");
            }
            
            var fileBytes = Encoding.UTF8.GetBytes(content.ToString());
            return File(fileBytes, "text/plain", "tasks.txt");
        }
    }
}