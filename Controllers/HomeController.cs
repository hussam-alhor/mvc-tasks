using Microsoft.AspNetCore.Mvc;
using MvcTodoApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace MvcTodoApp.Controllers
{
    public class HomeController : Controller
    {
        // قائمة محاكاة لقاعدة البيانات (في الذاكرة)
        private static List<TaskItem> tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "تدرب على MVC Design Pattern", IsComplete = false },
            new TaskItem { Id = 2, Title = "تدرب على N-tier Architecture", IsComplete = false },
            new TaskItem { Id = 3, Title = "تدرب على استخدام git", IsComplete = false },
        };

        /// <summary>
        /// يعرض القائمة الرئيسية للمهام.
        /// </summary>
        public IActionResult Index()
        {
            return View(tasks);
        }

        /// <summary>
        /// إضافة مهمة جديدة.
        /// </summary>
        [HttpPost]
        public IActionResult AddTask(string title)
        {
            if (!string.IsNullOrEmpty(title))
            {
                int newId = tasks.Max(t => t.Id) + 1;
                var newTask = new TaskItem { Id = newId, Title = title, IsComplete = false };
                tasks.Add(newTask);
            }
            return RedirectToAction("Index");
        }

        /// <summary>
        /// تعيين مهمة كمكتملة.
        /// </summary>
        [HttpPost]
        public IActionResult CompleteTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
                task.IsComplete = true;
            return RedirectToAction("Index");
        }

        /// <summary>
        /// عرض صفحة تعديل مهمة (لغير المكتملة فقط).
        /// </summary>
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id && !t.IsComplete);
            if (task == null)
                return RedirectToAction("Index");

            return View(task);
        }

        /// <summary>
        /// تحديث عنوان مهمة.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TaskItem model)
        {
            if (model == null)
                return RedirectToAction("Index");

            var task = tasks.FirstOrDefault(t => t.Id == model.Id && !t.IsComplete);
            if (task == null)
                return RedirectToAction("Index");

            if (!string.IsNullOrWhiteSpace(model.Title))
                task.Title = model.Title;

            return RedirectToAction("Index");
        }

        /// <summary>
        /// عرض صفحة حذف مهمة (لغير المكتملة فقط).
        /// </summary>
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id && !t.IsComplete);
            if (task == null)
                return RedirectToAction("Index");

            return View(task);
        }

        /// <summary>
        /// تنفيذ حذف المهمة.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id && !t.IsComplete);
            if (task != null)
                tasks.Remove(task);

            return RedirectToAction("Index");
        }
    }
}
