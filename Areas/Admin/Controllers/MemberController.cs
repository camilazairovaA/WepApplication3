using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.DAL;
using WebApplication3.Models;

[Area("Admin")]
public class MemberController : Controller
{
    private readonly AppDbContext _context;

    public MemberController(AppDbContext context)
    {
        _context = context;
    }


    public IActionResult Index()
    {
        var members = _context.Members
            .Include(x => x.Profession)
            .ToList();

        return View(members);
    }

    public IActionResult Create()
    {
        ViewBag.Professions = _context.Professions.ToList();
        return View();
    }


    [HttpPost]
    public IActionResult Create(Member member)
    {
        _context.Members.Add(member);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }


    public IActionResult Edit(int id)
    {
        var member = _context.Members.Find(id);

        if (member == null)
            return NotFound();

        ViewBag.Professions = _context.Professions.ToList();

        return View(member);
    }


    [HttpPost]
    public IActionResult Edit(Member member)
    {
        _context.Members.Update(member);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }


    public IActionResult Delete(int id)
    {
        var member = _context.Members.FirstOrDefault(x => x.Id == id);

        if (member == null)
            return NotFound();

        _context.Members.Remove(member);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }
}