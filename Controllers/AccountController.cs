using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TP1.Models;
using TP1.Service;
using TP1.VM;

namespace TP1.Controllers;
[AllowAnonymous]
public class AccountController : Controller
{
    private readonly UserManager<AppUser> _users;
    private readonly SignInManager<AppUser> _signIn;
    private readonly ICustomerService _customers;

    public AccountController(UserManager<AppUser> users, SignInManager<AppUser> signIn, ICustomerService customers)
    {
        _users = users;
        _signIn = signIn;
        _customers = customers;
    }

    [HttpGet] public IActionResult Register() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVM vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = new AppUser { UserName = vm.Email, Email = vm.Email, City = vm.City };
        var result = await _users.CreateAsync(user, vm.Password);

        if (result.Succeeded)
        {
            await _users.AddToRoleAsync(user, "Customer");
            await _signIn.SignInAsync(user, isPersistent: false);
            await _customers.GetOrCreateForUserAsync(user);
            return RedirectToAction("Index", "Home");
        }

        foreach (var e in result.Errors)
            ModelState.AddModelError(string.Empty, e.Description);
        return View(vm);
    }

    [HttpGet] public IActionResult Login() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM vm, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(vm);

        var result = await _signIn.PasswordSignInAsync(
            vm.Email, vm.Password, vm.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
            return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction("Index", "Home");

        ModelState.AddModelError(string.Empty,
            result.IsLockedOut ? "Account locked, try again later." : "Invalid e-mail or password.");
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
    [HttpGet]
    public IActionResult AccessDenied() => View();
}