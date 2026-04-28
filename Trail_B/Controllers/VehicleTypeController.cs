using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Trail_B.Models;
using Trail_B.Repos.InterFace;
using Trail_B.VM;

namespace Trail_B.Controllers
{
    public class VehicleTypeController : Controller
    {
        private readonly IVehicleType v;
        private readonly IUser u;

        public VehicleTypeController(IVehicleType v, IUser u)
        {
            this.v = v;
            this.u = u;
        }
        // GET: VehicleTypeController
        public ActionResult Index()
        {
            var res = v.GetVehicleTypes();
            return View(res);
        }

        // GET: VehicleTypeController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: VehicleTypeController/Create
        public ActionResult Create()
        {
            var data = new VehicleTypeVM()
            {
                users = u.GetAllUsers()
            };
            return View(data);
        }

        // POST: VehicleTypeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VehicleTypeVM collection)
        {
            var res = new VehicleType()
            {
                VehicleTypeId = collection.VehicleTypeId,
                Name = collection.Name,
                BaseFare = collection.BaseFare,
                UserId = collection.UserId

            };
            v.Add(res);
            return RedirectToAction(nameof(Index));
        }

        // GET: VehicleTypeController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: VehicleTypeController/Edit/5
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

        // GET: VehicleTypeController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: VehicleTypeController/Delete/5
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
