using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Trail_B.Models;
using Trail_B.Repos.InterFace;
using Trail_B.VM;

namespace Trail_B.Controllers
{
    public class DriverController : Controller
    {
        private readonly IDriver d;
        private readonly IUser u;

        public DriverController(IDriver d,IUser u)
        {
            this.d = d; 
            this.u = u;
        }
        // GET: DriverController
        public ActionResult Index()
        {
            var res = d.GetDrivers();
            return View(res);
        }

        // GET: DriverController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: DriverController/Create
        public ActionResult Create()
        {
            var data = new DriverVM()
            {
                users = u.GetAllUsers()
            };
            return View(data);
        }

        // POST: DriverController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DriverVM collection)
        {
            var res = new Driver()
            {
                DriverId = collection.Id,
                Name = collection.Name,
                LicenseNumber = collection.LicenseNumber,
                Phone = collection.Phone,
                Status = collection.Status,
                UserId = collection.UserId

            };
            d.Add(res);
            return RedirectToAction(nameof(Index));
        }

        // GET: DriverController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: DriverController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: DriverController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: DriverController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
