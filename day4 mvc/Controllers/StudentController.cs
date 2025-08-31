using day4_mvc.context;
using day4_mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace day4_mvc.Controllers
{
    public class StudentController : Controller
    {
        CompanyContext db = new CompanyContext();

        [HttpGet]
        public IActionResult Index()
        {
            var students = db.Students.Include(s => s.Department);
            return View(students);
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var student = db.Students.Include(s => s.Department).FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return RedirectToAction("Index");
            }
            return View(student);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag._Departments = new SelectList(db.Departments, "DeptId", "DeptName");
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            db.Students.Add(student);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(int id)
        { 
             var student =db.Students.Find(id);
            if(student==null)
            {
                return RedirectToAction("Index");
            }
            db.Students.Remove(student);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {

            var student = db.Students.Include(s => s.Department).FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return RedirectToAction("Index");
            }
            ViewBag._Departments = new SelectList(db.Departments, "DeptId", "DeptName");
            return View(student);
        }
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            
            db.Students.Update(student);
            db.SaveChanges();
            return RedirectToAction("Index");
            
        }

    }   
}
