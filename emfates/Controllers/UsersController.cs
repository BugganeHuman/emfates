using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using emfates.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;


namespace emfates.Controllers;

public class UsersController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly AppDbContext _db;

    public UsersController(UserManager<User> userManager, SignInManager<User> signInManager, 
                            AppDbContext db)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
    }


    [HttpGet]
    public ActionResult Registration()
    {
        return View();
    }

    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<ActionResult> Registration(string username, string password)
    {
        var user = new User { UserName = username };
        IdentityResult result = await _userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            return RedirectToAction(nameof(Login));
        }
        else
        {
            foreach(IdentityError error in result.Errors)
            {
                Console.WriteLine(error.Description);
                ViewBag.RegistrationError = error.Description;
            }
            return RedirectToAction(nameof(Registration));
        }
    }

    [HttpGet]
    public ActionResult Login()
    {
        return View();
    }

    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<ActionResult> Login (string username, string password)
    {
        var result = await _signInManager.PasswordSignInAsync(username, password, true, false);
        if (result.Succeeded)
        {
            return RedirectToAction(nameof(GetMe));
        }
        else
        {
            Console.WriteLine(result);
            ViewBag.LoginError = result;
            return RedirectToAction(nameof(Login));
        }
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult> GetMe()
    {
        User? user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return NotFound();
        }
        ViewBag.UserId = user.Id;
        ViewBag.UserUsername = user.UserName;
        ViewBag.UserCreatedAt = user.CreatedAt;
        return View();
    }

    [Authorize]
    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<ActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }
}
