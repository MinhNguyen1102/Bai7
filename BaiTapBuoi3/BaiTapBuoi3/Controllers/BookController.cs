using BaiTapBuoi3.Models;
using Microsoft.AspNetCore.Mvc;

namespace BaiTapBuoi3.Controllers
{
    public class BookController : Controller
    {
        private static readonly List<Book> Books =
        [
            new Book { Id = 1, Name = "Clean Code", Price = 20 },
            new Book { Id = 2, Name = "ASP.NET MVC", Price = 15 },
            new Book { Id = 3, Name = "Design Pattern", Price = 25 }
        ];

        public IActionResult Index()
        {
            return View(Books);
        }

        public IActionResult Detail(int id)
        {
            var book = Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View(new AddBookViewModel());
        }

        [HttpPost]
        public IActionResult Add(AddBookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var newId = Books.Count > 0 ? Books.Max(b => b.Id) + 1 : 1;
            var newBook = new Book
            {
                Id = newId,
                Name = model.Name,
                Price = model.Price!.Value
            };
            Books.Add(newBook);

            ViewBag.SuccessMessage = "Thêm sách thành công!";
            ViewBag.AddedBook = newBook;
            return View(new AddBookViewModel());
        }
    }
}
