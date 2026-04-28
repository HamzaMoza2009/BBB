using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Trail_B.Models;
using Trail_B.Repos.InterFace;
using Trail_B.VM;

namespace Trail_B.Controllers
{
    public class RideController : Controller
    {
        private readonly IVehicleType v;
        private readonly IUser u;
        private readonly IDriver d;
        private readonly IRide r;

        public RideController(IVehicleType v, IUser u, IDriver d, IRide r)
        {
            this.v = v;
            this.u = u;
            this.d = d;
            this.r = r;
        }
        // GET: RideController
        public ActionResult Index()
        {
            var res = r.GetRides();
            return View(res);
        }

        // GET: RideController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: RideController/Create
        public ActionResult Create()
        {
            var data = new RIdeVM()
            {
                users = u.GetAllUsers(),
                drivers = d.GetDrivers(),
                vehicleTypes = v.GetVehicleTypes()
            };
            return View(data);
        }

        // POST: RideController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(RIdeVM collection)
        {
            var res = new Ride()
            {
                RideId = collection.RideId,
                PickupLocation = collection.PickupLocation,
                DropoffLocation = collection.DropoffLocation,
                RideDateTime = collection.RideDateTime,
                Fare = collection.Fare,
                Status = collection.Status,
                DriverId = collection.DriverId,
                VehicleTypeId = collection.VehicleTypeId,
                UserId = collection.UserId

            };
            r.Add(res);
            return RedirectToAction(nameof(Index));
        }

        // GET: RideController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: RideController/Edit/5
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

        // GET: RideController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: RideController/Delete/5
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
