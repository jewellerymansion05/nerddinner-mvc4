using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NerdDinner.Models;
using NerdDinner.Services;

namespace NerdDinner.Controllers;

public class AccountController : Controller
{
    private readonly NerdDinnerContext db;
    public AccountController(NerdDinnerContext context) => db = context;

    [AllowAnonymous]
    public IActionResult Login(string? returnUrl) { ViewBag.ReturnUrl = returnUrl; return View(); }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginModel model, string? returnUrl)
    {
        if (ModelState.IsValid && await AccountStore.Validate(db, model.UserName, model.Password))
        {
            await SignIn(model.UserName, model.RememberMe);
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }
        ModelState.AddModelError(string.Empty, "The user name or password provided is incorrect.");
        return View(model);
    }

    [AllowAnonymous]
    public IActionResult Register() => View();

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterModel model)
    {
        if (ModelState.IsValid && await AccountStore.Register(db, model.UserName, model.Password))
        {
            await SignIn(model.UserName, false);
            return RedirectToAction("Index", "Home");
        }
        if (ModelState.IsValid) ModelState.AddModelError(string.Empty, "The user name already exists or the password is invalid.");
        return View(model);
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> LogOff()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    private async Task SignIn(string userName, bool rememberMe)
    {
        var claims = new[] { new Claim(ClaimTypes.Name, userName) };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
            new AuthenticationProperties { IsPersistent = rememberMe });
    }
}
