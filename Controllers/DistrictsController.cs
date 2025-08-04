using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DisInfo.Data;
using DisInfo.Models;

namespace DisInfo.Controllers
{
    public class DistrictsController : Controller
    {
        private DisInfoContext db = new DisInfoContext();

        // GET: Districts
        public ActionResult Index()
        {
            db.Database.CreateIfNotExists();
            return View(db.Districts.Include("Thanas").ToList());
        }

        // GET: Districts/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            District district = db.Districts.Find(id);
            if (district == null)
            {
                return HttpNotFound();
            }
            return View(district);
        }

        // GET: Districts/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Districts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(District district)
        {
            if (district.File != null && district.File.ContentLength > 0)
            {
                string fileName = System.IO.Path.GetFileName(district.File.FileName);
                string basepath = Server.MapPath("~/upload");
                string savepath = System.IO.Path.Combine(basepath, fileName);
                district.File.SaveAs(savepath);
                district.ImageUrl = "/upload/" + fileName;
            }
            if (ModelState.IsValid)
            {
                db.Districts.Add(district);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(district);
        }

        // GET: Districts/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            District district = db.Districts.Include("Thanas").Where(w => w.Id == id).FirstOrDefault();

            if (district == null)
            {
                return HttpNotFound();
            }
            return View(district);
        }

        // POST: Districts/Edit/5
        [HttpPost]
        public JsonResult Edit(District district)
        {
            if (ModelState.IsValid)
            {
                var existingDistrict = db.Districts.Include("Thanas").FirstOrDefault(d => d.Id == district.Id);

                if (existingDistrict != null)
                {
                    // Update basic fields
                    existingDistrict.DisName = district.DisName;
                    existingDistrict.TotalPopulation = district.TotalPopulation;
                    existingDistrict.CreateDate = district.CreateDate;
                    existingDistrict.IsCapital = district.IsCapital;

                    // Handle image upload
                    if (district.File != null && district.File.ContentLength > 0)
                    {
                        string fileName = System.IO.Path.GetFileName(district.File.FileName);
                        string basepath = Server.MapPath("~/upload");
                        string savepath = System.IO.Path.Combine(basepath, fileName);
                        district.File.SaveAs(savepath);
                        existingDistrict.ImageUrl = "/upload/" + fileName;
                    }
                    else
                    {
                        existingDistrict.ImageUrl = db.Districts.Where(w => w.Id == district.Id).FirstOrDefault().ImageUrl;
                    }

                    // Remove deleted thanas
                    var updatedThanaIds = district.Thanas.Select(t => t.Id).ToList();
                    var thanasToRemove = existingDistrict.Thanas.Where(t => !updatedThanaIds.Contains(t.Id)).ToList();
                    foreach (var thana in thanasToRemove)
                    {
                        db.Thanas.Remove(thana);
                    }

                    // Update or add thanas
                    foreach (var thana in district.Thanas)
                    {
                        if (thana.Id > 0)
                        {
                            var existingThana = existingDistrict.Thanas.FirstOrDefault(t => t.Id == thana.Id);
                            if (existingThana != null)
                            {
                                existingThana.ThaName = thana.ThaName;
                                existingThana.ThaLocation = thana.ThaLocation;
                            }
                        }
                        else
                        {
                            existingDistrict.Thanas.Add(new Thana
                            {
                                ThaName = thana.ThaName,
                                ThaLocation = thana.ThaLocation
                            });
                        }
                    }

                    db.SaveChanges();
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(false, JsonRequestBehavior.AllowGet);
        }

        // GET: Districts/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            District district = db.Districts.Find(id);
            if (district == null)
            {
                return HttpNotFound();
            }
            return View(district);
        }

        // POST: Districts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var item = db.Districts.Include("Thanas").Where(w => w.Id == id).FirstOrDefault();

            db.Thanas.RemoveRange(item.Thanas);
            db.Districts.Remove(item);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
