using Microsoft.AspNetCore.Mvc;
using emfates.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace emfates.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly AppDbContext _db;

    public AdminController(UserManager<User> userManager, SignInManager<User> signInManager,
                            AppDbContext db)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
    }

    public ActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<ActionResult> Users()
    {
        List<User> users = await _db.Users
                            .AsNoTracking()
                            .ToListAsync();
        return View(users);
    }

    [HttpGet]
    public async Task<ActionResult> Countries()
    {
        List<Country> countries = await _db.Countries
                                        .AsNoTracking()
                                        .ToListAsync();
        return View(countries);
    }
}
