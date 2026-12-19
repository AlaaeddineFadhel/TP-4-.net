using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Framework;
using TP1.Models;

namespace TP1.Controllers;


[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    [System.ComponentModel.DataAnnotations.Required]
    private readonly UserManager<AppUser> _userManager;

    public AdminController(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
    public async  Task<IActionResult> Index()
    {
        var users = await _userManager.GetUsersInRoleAsync("Customer");
        return View(users);
    }
}