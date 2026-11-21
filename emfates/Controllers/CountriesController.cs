using emfates.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace emfates.Controllers;

[Authorize]
public class CountriesController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly AppDbContext _db;

    public CountriesController(UserManager<User> userManager, SignInManager<User> signInManager,
                            AppDbContext db)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
    }


    [HttpGet]
    public ActionResult Post()
    {
        return View();
    }

    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<ActionResult> Post(string name, string? pros = "", string? cons = "",
                                            string? note = "", CountryStatus countryStatus = CountryStatus.Null)
    {
        string? userId = _userManager.GetUserId(User);
        var newCountry = new Country
        {
            Name = name,
            Pros = pros!,
            Cons = cons!,
            Note = note!,
            CountryStatus = countryStatus,
            UserId = userId!

        };
        _db.Countries.Add(newCountry);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(GetAll));
    }

    [HttpGet]
    public async Task<ActionResult<List<Country>>> GetAll()
    {
        string? userId = _userManager.GetUserId(User);
        ViewBag.UserId = userId;
        List<Country> countries = await _db.Countries.Where(c => c.UserId == userId).ToListAsync();
        return View(countries);
    }

    [HttpGet]
    public async Task<ActionResult<Country>> GetOne(int id)
    {
        string? userId = _userManager.GetUserId(User);
        var country = await _db.Countries.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        if (country is null)
        {
            return NotFound();
        }
        return View(country);
    }

    [HttpGet]
    public async Task<ActionResult<List<CountryLinkDto>>> Index()
    {
        string? userId = _userManager.GetUserId(User);
        List<Country> countries = await _db.Countries.Where(c => c.UserId == userId).ToListAsync();
        List<CountryLinkDto> countriesLinks = new(8);
        foreach (Country country in countries)
        {
            countriesLinks.Add(new CountryLinkDto(country.Name, $"/Countries/GetOne/{country.Id}"));
        }
        return View(countriesLinks);
    }

}
