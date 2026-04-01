using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PictureDatabase.Models;

namespace PictureDatabase.Controllers
{
    public class MyPicturesController : Controller
    {
        private readonly PicturesContext _context;

        public MyPicturesController(PicturesContext context)
        {
            _context = context;
        }

        // GET: MyPictures
        public async Task<IActionResult> Index()
        {
            return View(await _context.MyPictures.ToListAsync());
        }

        // GET: MyPictures/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var myPicture = await _context.MyPictures
                .FirstOrDefaultAsync(m => m.PicturePk == id);
            if (myPicture == null)
            {
                return NotFound();
            }

            return View(myPicture);
        }

        // GET: MyPictures/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MyPictures/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PicturePk,PicturePath,PostedFile")] MyPicture myPicture)
        {
            if (ModelState.IsValid)
            {
                if (myPicture.PostedFile == null)
                {
                    ModelState.AddModelError("PostedFile", "Please provide a file.");
                    return View(myPicture);
                }

                // pfad erzeugen

                string[] fileParts = myPicture.PostedFile.FileName.Split('.');
                if (fileParts.Length != 2)
                {
                    ModelState.AddModelError("PostedFile", "Invalid file name.");
                    return View(myPicture);
                }
                string newName = Math.Abs(Guid.NewGuid().GetHashCode()).ToString() + "."+ fileParts[1];
                myPicture.PicturePath = "Images/" + newName;

                // Bild mit diesem Pfad speicheren
                string wwwroot = Path.Combine(Path.GetFullPath("wwwroot"), myPicture.PicturePath);
                using(FileStream stream = new FileStream(wwwroot, FileMode.CreateNew, FileAccess.Write))
                {
                    await myPicture.PostedFile.CopyToAsync(stream);
                }
                
                

                // Bild in DB speicheren
                _context.Add(myPicture);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(myPicture);
        }

        // GET: MyPictures/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var myPicture = await _context.MyPictures.FindAsync(id);
            if (myPicture == null)
            {
                return NotFound();
            }
            return View(myPicture);
        }

        // POST: MyPictures/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PicturePk,PicturePath")] MyPicture myPicture)
        {
            if (id != myPicture.PicturePk)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(myPicture);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MyPictureExists(myPicture.PicturePk))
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
            return View(myPicture);
        }

        // GET: MyPictures/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var myPicture = await _context.MyPictures
                .FirstOrDefaultAsync(m => m.PicturePk == id);
            if (myPicture == null)
            {
                return NotFound();
            }

            return View(myPicture);
        }

        // POST: MyPictures/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var myPicture = await _context.MyPictures.FindAsync(id);
            if (myPicture != null)
            {
                _context.MyPictures.Remove(myPicture);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> GetImage(string path)
        {
            string fullPath = Path.Combine(Path.GetFullPath("wwwroot"), path);

            if (System.IO.File.Exists(fullPath))
            {
                switch (Path.GetExtension(path))
                {
                    case ".jpg":
                        case ".jpeg": return File(path, "image/jpeg");
                    case ".gif": return File(path, "image/gif");
                    //  case ".png": return File(path, "image/png");
                    default: return File(path, "image/*");
                }
            
                
            }

            //Default Picture
            // use a default image if not found
            return File("Images/Default.jpg", "image/jpeg");
        }

        private bool MyPictureExists(int id)
        {
            
            return _context.MyPictures.Any(e => e.PicturePk == id);
        }
    }
}
