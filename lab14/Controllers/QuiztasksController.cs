
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using lab14.Models;
using lab14.Data;
using Microsoft.AspNetCore.Authorization;

public class QuiztasksController : Controller
{
    private readonly ApplicationDbContext _context;

    public QuiztasksController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: QUIZTASKS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Quiztask.ToListAsync());
    }

    // GET: QUIZTASKS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var quiztask = await _context.Quiztask
            .FirstOrDefaultAsync(m => m.Id == id);
        if (quiztask == null)
        {
            return NotFound();
        }

        return View(quiztask);
    }

    // GET: QUIZTASKS/Create
    [Authorize]
    public IActionResult Create()
    {
        return View();
    }

    // POST: QUIZTASKS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,QuizQuestion,QuizAnswer")] Quiztask quiztask)
    {
        if (ModelState.IsValid)
        {
            _context.Add(quiztask);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(quiztask);
    }

    // GET: QUIZTASKS/Edit/5
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var quiztask = await _context.Quiztask.FindAsync(id);
        if (quiztask == null)
        {
            return NotFound();
        }
        return View(quiztask);
    }

    // POST: QUIZTASKS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,QuizQuestion,QuizAnswer")] Quiztask quiztask)
    {
        if (id != quiztask.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(quiztask);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!QuiztaskExists(quiztask.Id))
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
        return View(quiztask);
    }

    // GET: QUIZTASKS/Delete/5
    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var quiztask = await _context.Quiztask
            .FirstOrDefaultAsync(m => m.Id == id);
        if (quiztask == null)
        {
            return NotFound();
        }

        return View(quiztask);
    }

    // POST: QUIZTASKS/Delete/5
    [Authorize]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var quiztask = await _context.Quiztask.FindAsync(id);
        if (quiztask != null)
        {
            _context.Quiztask.Remove(quiztask);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool QuiztaskExists(int? id)
    {
        return _context.Quiztask.Any(e => e.Id == id);
    }
    public IActionResult ShowSearchForm()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ShowSearchResults(string SearchPhrase)
    {
        return View("Index", await _context.Quiztask
            .Where(j => j.QuizQuestion.Contains(SearchPhrase))
            .ToListAsync());
    }
}
