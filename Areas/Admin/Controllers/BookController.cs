using Books.Data;
using Books.Models;
using Books.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Books.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BookController : Controller
    {
        private readonly BooksDbContext _dbContext;
        private IWebHostEnvironment _environment;

        public BookController(BooksDbContext dbContext, IWebHostEnvironment environment)//Dependency Injection
        {
            _dbContext = dbContext;
            _environment = environment;
        }
        public IActionResult Index()//Index Page Made Myself
        {
            var listOfBooks = _dbContext.Books.ToList();

            return View(listOfBooks);
        }

        [HttpGet]
        public IActionResult Create()
        {
            IEnumerable<SelectListItem> listOfCategories = _dbContext.Categories.ToList().Select(
                o => new SelectListItem
                {
                    Text = o.Name,
                    Value = o.CategoryId.ToString()
                });
            //PROJECTION: taking an object of a certian data type and projecting it (transforming it) into something else.

            //ViewBag.ListOfCategories = listOfCategories;//Plugged in the set of SelectListItems into the ViewBag's ListOfCategories variable.

            //ViewData["ListOfCategoriesVD"] = listOfCategories;//ViewData is a dictionary, so we have to use a string key to access the value that we want to pass to the view.

            //ViewModel: A ViewModel is used to support a complex view when the view is supposed to display data from multiple models.
            //These four lines are for the ViewModel
            BookWithCategoriesVM bookWithCategoriesVMobj = new BookWithCategoriesVM();
            bookWithCategoriesVMobj.Book = new Book();
            bookWithCategoriesVMobj.ListOfCategories = listOfCategories;
            return View(bookWithCategoriesVMobj);
        }

        [HttpPost]
        public IActionResult Create(BookWithCategoriesVM bookWithCategoriesVMobj, IFormFile imgFile)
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
                    bookWithCategoriesVMobj.Book.ImgUrl = @"\Images\" + imgFile.FileName;
                }

                _dbContext.Books.Add(bookWithCategoriesVMobj.Book);
                _dbContext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(bookWithCategoriesVMobj);//If the model state is not valid, we want to return the user back to the Create view, and we want to pass in the newBook object that they just tried to create so that they can see what they did wrong.
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Book book = _dbContext.Books.Find(id);

            IEnumerable<SelectListItem> listOfCategories = _dbContext.Categories.ToList().Select(
                o => new SelectListItem
                {
                    Text = o.Name,
                    Value = o.CategoryId.ToString()
                });

            BookWithCategoriesVM bookWithCategoriesVM = new BookWithCategoriesVM();
            bookWithCategoriesVM.Book = book;
            bookWithCategoriesVM.ListOfCategories = listOfCategories;
            return View(bookWithCategoriesVM);
        }

        [HttpPost]
        public IActionResult Edit(BookWithCategoriesVM bookWithCategoriesVMobj, IFormFile? imgFile)
        {
            string wwwrootPath = _environment.WebRootPath;

            if(ModelState.IsValid)
            {
                if(imgFile !=null)
                {
                    if(!string.IsNullOrEmpty(bookWithCategoriesVMobj.Book.ImgUrl))
                    {
                        var oldImgPath = Path.Combine(wwwrootPath, bookWithCategoriesVMobj.Book.ImgUrl.TrimStart('\\'));

                        if(System.IO.File.Exists(oldImgPath))
                        {
                            System.IO.File.Delete(oldImgPath);
                        }
                    }
                    using (var fileStream = new FileStream(Path.Combine(wwwrootPath, @"\Images" + imgFile.FileName), FileMode.Create))
                    {
                        imgFile.CopyTo(fileStream);
                    }
                    bookWithCategoriesVMobj.Book.ImgUrl = @"\Images\" + imgFile.FileName;
                }
                _dbContext.Books.Update(bookWithCategoriesVMobj.Book);
                _dbContext.SaveChanges();

                return RedirectToAction("Index");
            }
            return View(bookWithCategoriesVMobj);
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
