using Microsoft.AspNetCore.Mvc;
using BTBuoi4.Models;

namespace BTBuoi4.Controllers
{
    public class TodoController : Controller
    {
        public static List<Todo> todos = new List<Todo>()
        {
            new Todo
            {
                Id = 1,
                TaskName = "Di cho",
                IsDone = false
            },

            new Todo
            {
                Id = 2,
                TaskName = "Choi the thao",
                IsDone = true
            },

            new Todo
            {
                Id = 3,
                TaskName = "Choi game",
                IsDone = false
            },

            new Todo
            {
                Id = 4,
                TaskName = "Hoc bai",
                IsDone = true
            }
        };

        // DANH SACH
        public IActionResult Index()
        {
            return View(todos);
        }

        // CHI TIET
        public IActionResult Details(int id)
        {
            var todo = todos.FirstOrDefault(x => x.Id == id);

            return View(todo);
        }

        // GET CREATE
        public IActionResult Create()
        {
            return View();
        }

        // POST CREATE
        [HttpPost]
        public IActionResult Create(Todo todo)
        {
            todo.Id = todos.Max(x => x.Id) + 1;

            todos.Add(todo);

            return RedirectToAction("Index");
        }

        // GET EDIT
        public IActionResult Edit(int id)
        {
            var todo = todos.FirstOrDefault(x => x.Id == id);

            return View(todo);
        }

        // POST EDIT
        [HttpPost]
        public IActionResult Edit(Todo updatedTodo)
        {
            var todo = todos.FirstOrDefault(x => x.Id == updatedTodo.Id);

            todo.TaskName = updatedTodo.TaskName;

            todo.IsDone = updatedTodo.IsDone;

            return RedirectToAction("Index");
        }

        // GET DELETE
        public IActionResult Delete(int id)
        {
            var todo = todos.FirstOrDefault(x => x.Id == id);

            return View(todo);
        }

        // POST DELETE
        [HttpPost]
        public IActionResult Delete(Todo todo)
        {
            var item = todos.FirstOrDefault(x => x.Id == todo.Id);

            todos.Remove(item);

            return RedirectToAction("Index");
        }
    }
}