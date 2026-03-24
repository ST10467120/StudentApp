using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Controllers
{
    public class StudentsController : Controller
    {
        //async keeps app free to do other work while waiting, while waiting server can handle other requests

        //Creates _context variable that will hold DbContext
        private readonly SchoolAppContext _context;

        //Controller constructor
        //Automatically injects DbContext here because registered it with dependency injection in Program.cs
        public StudentsController(SchoolAppContext context)
        {
            _context = context;
        }

        // GET: StudentsController
        //Method fetches all students from the database and displays them in the Index view.
        public async Task<IActionResult> Index()
        {
            return View(await _context.Student.ToListAsync());
        }

        // GET: StudentsController/Details/5
        //Details action method used to show one specific record
        public async Task<IActionResult> Details(int? id)
        {
            //If no id was provided return 404 Not Found
            if (id == null)
            {
                return NotFound();
            }

            //Looks in Student table, finds first student with that id, returns if found, null if not
            var student = await _context.Student
                .FirstOrDefaultAsync(m => m.StudentId == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // GET: StudentsController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: StudentsController/Create
        [HttpPost] //Method runs when form is submitted, handles POST request
        [ValidateAntiForgeryToken] //Prevents fake or malicious form submissions
        //Creat(...Student student) form data automatically converted to Student object. model binding
        public async Task<IActionResult> Create([Bind("StudentId, StudentName, StudentAge, StudentEmail")] Student student)
        {
            //Checks if data is valid
            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: StudentsController/Edit/5
        // Load existing data and show it in a form so the user can edit it
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Student.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        // POST: StudentsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("StudentId, StudentName, StudentAge, StudentEmail")] Student student)
        {
            //Check ids match
            if (id != student.StudentId)
            {
                return NotFound();
            }

            //Validate data 
            if (ModelState.IsValid)
            {
                try
                {
                    //Update database
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.StudentId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: StudentsController/Delete/5
        //Shows confirmation page before deleting
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Student
                .FirstOrDefaultAsync(m => m.StudentId == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: StudentsController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Student.FindAsync(id);
            if (student != null)
            {
                _context.Student.Remove(student);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
            return _context.Student.Any(e => e.StudentId == id);
        }
    }
}
