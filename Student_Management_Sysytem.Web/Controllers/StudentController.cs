using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Student_Management_Sysytem.Web.Models;
using Student_Management_Sysytem.Web.Models.Data;

namespace Student_Management_Sysytem.Web.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbcontext _db;
        public StudentController(ApplicationDbcontext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            List<Student> studentobj = _db.Students.ToList();
            return View(studentobj);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student obj)
        {
            _db.Students.Add(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");

        }
        public IActionResult Edit(int id)
        {
            var student = _db.Students.Find(id);
            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(Student obj)
        {
            _db.Students.Update(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var student = _db.Students.Find(id);
            return View(student);
        }

        [HttpPost ,ActionName("Delete")]
        public IActionResult Delete(Student obj)
        {
            _db.Students.Remove(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
