using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarInsurance.Models;

public class InsureesController : Controller {
    private readonly AppDbContext _context;

    public InsureesController(AppDbContext context) {
        _context = context;
    }

    // GET: INSUREES
    public async Task<IActionResult> Index() {
        return View(await _context.Insuree.ToListAsync());
    }

    // GET: INSUREES/Admin
    // Shows every quote issued, for the site administrator
    public async Task<IActionResult> Admin() {
        return View(await _context.Insuree.ToListAsync());
    }

    // GET: INSUREES/Details/5
    public async Task<IActionResult> Details(int? id) {
        if (id == null) {
            return NotFound();
        }

        var insuree = await _context.Insuree
            .FirstOrDefaultAsync(m => m.Id == id);
        if (insuree == null) {
            return NotFound();
        }

        return View(insuree);
    }

    // GET: INSUREES/Create
    public IActionResult Create() {
        return View();
    }

    // POST: INSUREES/Create
    // Quote is left out of Bind because it is calculated, not typed in
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType")] Insuree insuree) {
        if (ModelState.IsValid) {
            insuree.Quote = CalculateQuote(insuree);

            _context.Add(insuree);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(insuree);
    }

    // GET: INSUREES/Edit/5
    public async Task<IActionResult> Edit(int? id) {
        if (id == null) {
            return NotFound();
        }

        var insuree = await _context.Insuree.FindAsync(id);
        if (insuree == null) {
            return NotFound();
        }
        return View(insuree);
    }

    // POST: INSUREES/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType")] Insuree insuree) {
        if (id != insuree.Id) {
            return NotFound();
        }

        if (ModelState.IsValid) {
            // Recalculate in case the details changed
            insuree.Quote = CalculateQuote(insuree);

            try {
                _context.Update(insuree);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException) {
                if (!InsureeExists(insuree.Id)) {
                    return NotFound();
                }
                else {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(insuree);
    }

    // GET: INSUREES/Delete/5
    public async Task<IActionResult> Delete(int? id) {
        if (id == null) {
            return NotFound();
        }

        var insuree = await _context.Insuree
            .FirstOrDefaultAsync(m => m.Id == id);
        if (insuree == null) {
            return NotFound();
        }

        return View(insuree);
    }

    // POST: INSUREES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id) {
        var insuree = await _context.Insuree.FindAsync(id);
        if (insuree != null) {
            _context.Insuree.Remove(insuree);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Logic to calcualte a quote.
    private decimal CalculateQuote(Insuree insuree) {
        // Base price
        decimal quote = 50m;

        // Exact age as of today
        int age = DateTime.Today.Year - insuree.DateOfBirth.Year;
        if (insuree.DateOfBirth.Date > DateTime.Today.AddYears(-age)) {
            age--;
        }

        // Age: 18 or under.
        if (age <= 18) {
            quote += 100m;
        }
        // 19 to 25.
        else if (age <= 25) {
            quote += 50m;
        }

        // > 25
        else {
            quote += 25m;
        }

        // Check if the car year is older than 2000
        if (insuree.CarYear < 2000) {
            quote += 25m;
        }

        // If the car year is 2016 and newer
        else if (insuree.CarYear > 2015) {
            quote += 25m;
        }

        // Add extras for a porsche
        if (string.Equals(insuree.CarMake?.Trim(), "Porsche", StringComparison.OrdinalIgnoreCase)) {
            quote += 25m;

            // Porse model 911 Carrera
            if (string.Equals(insuree.CarModel?.Trim(), "911 Carrera", StringComparison.OrdinalIgnoreCase)) {
                quote += 25m;
            }
        }

        // $10 per speeding ticket
        quote += insuree.SpeedingTickets * 10m;

        // DUI adds 25%
        if (insuree.DUI) {
            quote *= 1.25m;
        }

        // Full coverage adds 50%
        if (insuree.CoverageType) {
            quote *= 1.50m;
        }

        return decimal.Round(quote, 2, MidpointRounding.AwayFromZero);
    }

    private bool InsureeExists(int? id) {
        return _context.Insuree.Any(e => e.Id == id);
    }
}