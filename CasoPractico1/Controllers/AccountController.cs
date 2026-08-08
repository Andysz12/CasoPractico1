using CasoPractico1.UI.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace CasoPractico1.UI.Controllers
{
    public class AccountController : Controller
    {
        private ApplicationUserManager _userManager;
        private ApplicationSignInManager _signInManager;

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ??
                    HttpContext.GetOwinContext()
                    .GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ??
                    HttpContext.GetOwinContext()
                    .Get<ApplicationSignInManager>();
            }
            private set
            {
                _signInManager = value;
            }
        }

        // =========================
        // LOGIN
        // =========================

        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(
            LoginViewModel model,
            string returnUrl)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await SignInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                shouldLockout: false);

            if (result == SignInStatus.Success)
            {
                return RedirectToLocal(returnUrl);
            }

            ModelState.AddModelError(
                "",
                "Correo o contraseña incorrectos.");

            return View(model);
        }

        // =========================
        // REGISTRO
        // =========================

        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(
            RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Solo permitimos los dos roles de la prueba.
            if (model.Rol != "Administrador" &&
                model.Rol != "Cliente")
            {
                ModelState.AddModelError(
                    "Rol",
                    "El rol seleccionado no es válido.");

                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email
            };

            var result = await UserManager.CreateAsync(
                user,
                model.Password);

            if (result.Succeeded)
            {
                await CrearRolesSiNoExisten();

                await UserManager.AddToRoleAsync(
                    user.Id,
                    model.Rol);

                await SignInManager.SignInAsync(
                    user,
                    isPersistent: false,
                    rememberBrowser: false);

                return RedirectToAction(
                    "Index",
                    "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }

            return View(model);
        }

        // =========================
        // CERRAR SESIÓN
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            AuthenticationManager.SignOut(
                DefaultAuthenticationTypes.ApplicationCookie);

            return RedirectToAction(
                "Login",
                "Account");
        }

        private IAuthenticationManager AuthenticationManager
        {
            get
            {
                return HttpContext
                    .GetOwinContext()
                    .Authentication;
            }
        }

        // =========================
        // ROLES
        // =========================

        private async Task CrearRolesSiNoExisten()
        {
            using (var context = new ApplicationDbContext())
            {
                var roleManager =
                    new RoleManager<IdentityRole>(
                        new RoleStore<IdentityRole>(context));

                if (!await roleManager.RoleExistsAsync("Administrador"))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole("Administrador"));
                }

                if (!await roleManager.RoleExistsAsync("Cliente"))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole("Cliente"));
                }
            }
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(
                "Index",
                "Home");
        }
    }
}