using App.AuthFilter;
using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    [Logged]
    public class DoctorController : Controller
    {
        private readonly DoctorService doctorService;
        private readonly DepartmentService departmentService;

        public DoctorController(DoctorService doctorService, DepartmentService departmentService)
        {
            this.doctorService = doctorService;
            this.departmentService = departmentService;
        }


        public IActionResult Index(string? specialty, string? status, double? maxFee)
        {
            var list = doctorService.AdvancedFilter(specialty, status, maxFee);
            ViewBag.Analytics = doctorService.GetHospitalDashboardAnalytics();

            ViewBag.SelectedSpecialty = specialty;
            ViewBag.SelectedStatus = status;
            ViewBag.SelectedMaxFee = maxFee;

            return View(list);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Departments = departmentService.Get();
            return View(new DoctorDTO());
        }

        [HttpPost]
        public IActionResult Create(DoctorDTO doctorDTO)
        {
            if (ModelState.IsValid)
            {
                if (doctorService.Create(doctorDTO))
                {
                    TempData["Msg"] = "Doctor Profile Registered Safely";
                    return RedirectToAction("Index");
                }
            }
            ViewBag.Departments = departmentService.Get();
            return View(doctorDTO);
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            var data = doctorService.Get(id);
            ViewBag.Departments = departmentService.Get();
            return View(data);
        }

        [HttpPost]
        public IActionResult Update(DoctorDTO doctorDTO)
        {
            if (ModelState.IsValid)
            {
                if (doctorService.Update(doctorDTO))
                {
                    TempData["Msg"] = "Profile Updated Successfully";
                    return RedirectToAction("Index");
                }
            }
            ViewBag.Departments = departmentService.Get();
            return View(doctorDTO);
        }

        [HttpGet]
        public IActionResult Delete(int id) => View(doctorService.Get(id));

        [HttpPost]
        public IActionResult Delete(int id, string Decision)
        {
            if (Decision == "Yes")
            {
                doctorService.Delete(id);
                TempData["Msg"] = "Record Removed";
            }
            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult BookAppointmentSlot(int id)
        {
            bool statusResult = doctorService.IncrementAppointmentWorkflow(id);
            if (!statusResult)
            {
                TempData["Err"] = "Booking Rejected: Doctor's Schedule is Full or On Leave!";
            }
            else
            {
                TempData["Msg"] = "Appointment Slot Confirmed Systemically!";
            }
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult ViewPatientBill(int id, string insuranceTier = "None")
        {
            var calculatedBill = doctorService.CalculatePatientBill(id, insuranceTier);
            return View(calculatedBill);
        }
    }
}
