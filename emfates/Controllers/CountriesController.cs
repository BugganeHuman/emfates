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
                                            string? note = "", CountryStatus countryStatus =
                                                                            CountryStatus.Null)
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
        ViewBag.CountryId = id;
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

    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<ActionResult> Delete (int countryId)
    {
        string? userId = _userManager.GetUserId(User);
        Country? country = await _db.Countries.FirstOrDefaultAsync(c =>
                                c.UserId == userId && c.Id == countryId);
        if (country is null)
        {
            return NotFound();
        }
        _db.Countries.Remove(country);
        await _db.SaveChangesAsync();
        return Redirect(nameof(Index));
    }

    [HttpGet]
    public async Task<ActionResult> Update(int countryId)
    {
        string? userId = _userManager.GetUserId(User);
        var country = await _db.Countries.FirstOrDefaultAsync(c => c.Id == countryId &&
                                                                c.UserId == userId);
        if (country is null)
        {
            return NotFound();
        }
        ViewBag.CountryId = countryId;
        ViewBag.UserId = userId;
        return View(country);
    }

    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<ActionResult> Update (int countryId, string userId,
                                string? newName = null, string? newPros = null,
                                string? newCons = null, string? newNote = null,
                                CountryStatus? newCountryStatus = CountryStatus.Null)
    {
        Country? country = await _db.Countries.FirstOrDefaultAsync(c => c.UserId == userId &&
                                                                    c.Id == countryId);
        if (country is null)
        {
            return NotFound();
        }

        if (newName is not null)
        {
            country.Name = newName;
        }
        if (newPros is not null)
        {
            country.Pros = newPros;
        }
        if (newCons is not null)
        {
            country.Cons = newCons;
        }
        if (newNote is not null)
        {
            country.Note = newNote;
        }
        if (newCountryStatus != CountryStatus.Null)
        {
            country.CountryStatus = newCountryStatus ?? CountryStatus.Null;
        }
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(GetOne), new { id = countryId });
    }

    [ValidateAntiForgeryToken]
    [HttpGet]
    public async Task<object> GetCountriesBackup()
    {
        string? userId = _userManager.GetUserId(User);
        var data = new Dictionary<int, string>();
        return "pass";
    }
}
