using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using TP1.Models;
using TP1.Service;

namespace TP1.Controllers;

[Authorize(Roles = "Admin")]
public class CustomerController : Controller
{
    
    private readonly ICustomerService _customerService;
    private readonly UserManager<AppUser> _userManager;
    
    

    public CustomerController(ICustomerService customerService, UserManager<AppUser> userManager)
    {
        
        _customerService = customerService;
        _userManager = userManager;
    }

    // GET
    public async Task<IActionResult> Index()
    {
        var customers = await _customerService.GetAllCustomersAsync();

        return View(customers);
    }
    public async Task<IActionResult> Create()
    { 
        await LoadMemberships();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer c)
    {
        if (!ModelState.IsValid)
        {
            await LoadMemberships();
            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return View(c);
        }

        await _customerService.AddCustomerAsync(c);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadMemberships()
    {
        var items = await _customerService.loadAllMemberships();
        ViewBag.Memberships = items.Select(m=>new SelectListItem { Text = m.Name, Value = m.Id.ToString() });
    }

    

}