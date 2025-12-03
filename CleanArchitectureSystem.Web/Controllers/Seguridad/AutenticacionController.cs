using AutoMapper;
using CleanArchitectureSystem.Application.Common.DTO.Autenticacion.Request;
using CleanArchitectureSystem.Application.Services.Interfaces;
using CleanArchitectureSystem.Web.Models.Seguridad;
using CleanArchitectureSystem.Web.Models.Seguridad.Autenticacion;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CleanArchitectureSystem.Web.Controllers.Seguridad
{
    [AllowAnonymous]
public class AutenticacionController : Controller
{
    private readonly IAutenticacionService _authService;
    private readonly ILogger<AutenticacionController> _logger;
    private readonly IMapper _mapper;

    public AutenticacionController(
        IAutenticacionService authService,
        ILogger<AutenticacionController> logger,
        IMapper mapper)
    {
        _authService = authService;
        _logger = logger;
        _mapper = mapper;
    }

    [HttpGet]
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None, Duration = 0)]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None, Duration = 0)]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(model);

        var dto = _mapper.Map<LoginRequestDto>(model);

        var result = await _authService.LoginAsync(dto);

        if (result.Failure || result.Value == null)
        {
            model.MensajeError = result.Error ?? "Error al autenticar.";
            return View(model);
        }

        var login = result.Value; 

        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, login.IdUsuario!.Value.ToString()),
        new Claim(ClaimTypes.Name, login.Usuario ?? string.Empty),
        new Claim("NombreCompleto", login.NombreCompleto ?? string.Empty),
        new Claim(ClaimTypes.Email, login.Correo ?? string.Empty),
        // Rol/Perfil
        new Claim(ClaimTypes.Role, (login.PerfilDescripcion ?? "").ToString())
    };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            authProperties);

        _logger.LogInformation("Usuario {User} inició sesión correctamente", login.Usuario);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    public IActionResult AccesoDenegado()
    {
        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPassword()
    {
        return View("~/Views/Autenticacion/ForgotPassword.cshtml",
            new ForgotPasswordViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Autenticacion/ForgotPassword.cshtml", model);
        }

        var request = new ForgotPasswordRequestDto
        {
            UsuarioOCorreo = model.UsuarioOCorreo?.Trim() ?? string.Empty
        };

        var result = await _authService.EnviarLinkRecuperacionContrasenaAsync(request);

        if (result.Failure)
        {
            ModelState.AddModelError(string.Empty,
                result.Error ?? "No se pudo enviar el correo de recuperación.");
            return View("~/Views/Autenticacion/ForgotPassword.cshtml", model);
        }

        ViewBag.SuccessMessage = "Si el usuario/correo existe en el sistema, se ha enviado un correo con instrucciones para restablecer tu contraseña.";
        ModelState.Clear();

        return View("~/Views/Autenticacion/ForgotPassword.cshtml",
            new ForgotPasswordViewModel());
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPassword(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return BadRequest();
        }

        var vm = new ResetPasswordViewModel
        {
            Token = token
        };

        return View("~/Views/Autenticacion/ResetPassword.cshtml", vm);
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Autenticacion/ResetPassword.cshtml", model);
        }

        var request = new ResetPasswordRequestDto
        {
            Token = model.Token,
            NuevaContrasenaPlano = model.NuevaContrasena
        };

        var result = await _authService.ResetPasswordAsync(request);

        if (result.Failure)
        {
            ModelState.AddModelError(string.Empty,
                result.Error ?? "No se pudo restablecer la contraseña.");
            return View("~/Views/Autenticacion/ResetPassword.cshtml", model);
        }

        TempData["Mensaje"] = "Tu contraseña se ha restablecido correctamente. Ahora puedes iniciar sesión.";
        return RedirectToAction("Login", "Autenticacion");
    }

}
}