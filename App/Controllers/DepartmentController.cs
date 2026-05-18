using App.AuthFilter;
using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    [Logged]
    public class DepartmentController : Controller
    {
        private readonly DepartmentService departmentService;

        public DepartmentController(DepartmentService departmentService)
        {
            this.departmentService = departmentService;
        }


        public IActionResult Index()
        {
            var data = departmentService.Get();
            return View(data);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View(new DepartmentDTO());
        }


        [HttpPost]
        public IActionResult Create(DepartmentDTO departmentDTO)
        {
            if (ModelState.IsValid)
            {
                var res = departmentService.Create(departmentDTO);
                if (res)
                {
                    TempData["Msg"] = "Department Created Successfully";
                    return RedirectToAction("Index");
                }
            }
            return View(departmentDTO);
        }


        [HttpGet]
        public IActionResult Update(int id)
        {
            var data = departmentService.Get(id);
            return View(data);
        }


        [HttpPost]
        public IActionResult Update(DepartmentDTO departmentDTO)
        {
            if (ModelState.IsValid)
            {
                var res = departmentService.Update(departmentDTO);
                if (res)
                {
                    TempData["Msg"] = "Department Updated Successfully";
                    return RedirectToAction("Index");
                }
            }
            return View(departmentDTO);
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            var data = departmentService.Get(id);
            return View(data);
        }


        [HttpPost]
        public IActionResult Delete(int id, string Decision)
        {
            if (Decision == "Yes")
            {
                departmentService.Delete(id);
                TempData["Msg"] = "Department Removed Successfully";
            }
            return RedirectToAction("Index");
        }
    }
}
