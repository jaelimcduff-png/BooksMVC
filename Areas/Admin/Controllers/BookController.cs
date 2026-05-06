using Books.Data;
using Books.Models;
using Books.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Books.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BookController : Controller
    {
        private readonly BooksDbContext _dbContext;
        private IWebHostEnvironment _environment; //to access wwroot folder to upload image file 

        public BookController(BooksDbContext dbContext, IWebHostEnvironment environment)//dependency Injection
        {
            _dbContext = dbContext;
            _environment = environment;
        }
        public IActionResult Index()
        {
            var listOfBooks = _dbContext.Books.Include(c => c.Category).ToList(); //eager loading: we are loading the related category data at the same time as we are loading the book data, so that we can access the category data in the view without having to make another database call.

			return View(listOfBooks);
        }

        [HttpGet]
        public IActionResult Create()
        {
            IEnumerable<SelectListItem> categoryList = _dbContext.Categories.ToList().Select(
                o => new SelectListItem
                {
                    Text = o.Name,
                    Value = o.CategoryId.ToString()
                });
			//projection - taking a object of a certain data type and projecting it to a different data type
			//ViewBag.ListOfCategories = categoryList;  //plugged in the set of selectlist items into the viewbag's list of categories variable - view bag lets us pass data from controller to views
			//ViewData["ListOfCategoriesVD"] = categoryList; //another way to pass data from controller to views
			//ViewModel is used to support a complex view when the view is supposed to display data from multiple models
			BookWithCategoriesVM bookWithCategoriesVMobj = new BookWithCategoriesVM();
            bookWithCategoriesVMobj.Book = new Book();
            //empty book object to hold the form data
            bookWithCategoriesVMobj.ListOfCategories = categoryList;

            return View(bookWithCategoriesVMobj);
        }

        [HttpPost]
        public IActionResult Create(BookWithCategoriesVM bookWithCategoriesVM, IFormFile imgFile)
        {
            if (ModelState.IsValid)
            {
                string wwwrootPath = _environment.WebRootPath;

                if (imgFile != null)
                {
                    using (var fileStream = new FileStream(Path.Combine(wwwrootPath, @"Images\" + imgFile.FileName), FileMode.Create))
                    {
                        imgFile.CopyTo(fileStream);//Saves the file in the specified location.
                    }
                    //save the url in the Book model
                    bookWithCategoriesVM.Book.ImgUrl = @"\Images\" + imgFile.FileName;
                }

                _dbContext.Books.Add(bookWithCategoriesVM.Book);
                _dbContext.SaveChanges();
                return RedirectToAction("Index", "Book");
            }
            return View(bookWithCategoriesVM);//returns if model state is not valid
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Book book = _dbContext.Books.Find(id);

            IEnumerable<SelectListItem> categoryList = _dbContext.Categories.ToList().Select(
                o => new SelectListItem
                {
                    Text = o.Name,
                    Value = o.CategoryId.ToString()
                });

            BookWithCategoriesVM bookWithCategoriesVM = new BookWithCategoriesVM();
            bookWithCategoriesVM.Book = book;
            bookWithCategoriesVM.ListOfCategories = categoryList;
            return View(bookWithCategoriesVM);
        }

        [HttpPost]
        public IActionResult Edit(BookWithCategoriesVM bookWithCategoriesVM, IFormFile? imgFile)
        {
            string wwwrootPath = _environment.WebRootPath;

            if(ModelState.IsValid)
            {
                if(imgFile !=null)
                {
                    if(!string.IsNullOrEmpty(bookWithCategoriesVM.Book.ImgUrl))
                    {
                        var oldImgPath = Path.Combine(wwwrootPath, bookWithCategoriesVM.Book.ImgUrl.TrimStart('\\'));

                        if(System.IO.File.Exists(oldImgPath))
                        {
                            System.IO.File.Delete(oldImgPath);
                        }
                    }
                    using (var fileStream = new FileStream(Path.Combine(wwwrootPath, @"\Images" + imgFile.FileName), FileMode.Create))
                    {
                        imgFile.CopyTo(fileStream);
                    }
                    bookWithCategoriesVM.Book.ImgUrl = @"\Images\" + imgFile.FileName;
                }
                _dbContext.Books.Update(bookWithCategoriesVM.Book);
                _dbContext.SaveChanges();

                return RedirectToAction("Index", "Book");
            }
            return View(bookWithCategoriesVM);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            Book book = _dbContext.Books.Find(id);

            return View(book);
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeletePOST(int id)
        {
            Book book = _dbContext.Books.Find(id);

            _dbContext.Books.Remove(book);
            _dbContext.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
