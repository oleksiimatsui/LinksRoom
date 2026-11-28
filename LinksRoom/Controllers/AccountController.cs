using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using LinksRoom.Models;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace LinksRoom.Controllers
{
    [Route("api/[controller]")]
    public class AccountController : Controller
    {

        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly LinksRoomContext _context;
        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager, IEmailSender emailSender, LinksRoomContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _context = context;
        }

        [Route("Getuser")]
        [HttpGet]
        public async Task<ActionResult<Object>> GetUser()
        {
            var user = _context.Users.Where(x => x.UserName == User.Identity.Name).FirstOrDefault();
            if (user is null)
            {
                return new { Authorized = false };
            }
            else
            {
                return new { Authorized = true, Name = user.UserName, Email = user.Email };
            }
        }

        [HttpPost]
        [Route("Login")]
        public async Task<ActionResult<Object>> Login([FromBody] LoginInput model)
        {
            List<string> errors = new List<string>();
            if(ModelState.IsValid){
                var name = await _userManager.FindByEmailAsync(model.Email);
                if (name is null)
                {
                    errors.Add("Користувача не знайдено");
                }
                else
                {
                    var result = await _signInManager.PasswordSignInAsync(name.ToString(), model.Password, model.RememberMe, false);
                    if (!result.Succeeded)
                    {
                        errors.Add("Неправильний пароль");
                    }
                }
            }
            else
            {
                foreach (var value in ModelState.Values)
                {
                    foreach (var error in value.Errors)
                    {
                        errors.Add(error.ErrorMessage);
                    }
                }
            }

            return errors;
        }

        [HttpPost]
        [Route("Signup")]
        public async Task<ActionResult<Object>> Signup([FromBody] RegisterInput model)
        {
            List<string> errors = new List<string>();
            if (ModelState.IsValid)
            {
                var user = new User { UserName = model.Name, Email = model.Email };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        errors.Add(error.Description);
                    }
                }
                else
                {
                    var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    var confirmationLink = Url.Action(nameof(ConfirmEmail), "Account", new { token, email = user.Email }, Request.Scheme);
                    var message = "Вітаємо з успішною реєстрацією! Будь ласка, підтвердіть вашу пошту за посиланням: " + confirmationLink;
                    await _emailSender.SendEmailAsync(model.Email, "Підтвердити реєстрацію в LinksRoom", message);
                    errors.Add("Ми відправили вам листа. Прочитайте його, будь ласка.");
                }
            }
            else
            {
                foreach (var value in ModelState.Values)
                {
                    foreach (var error in value.Errors)
                    {
                        errors.Add(error.ErrorMessage);
                    }
                }
            }
            return errors;
        }

        [HttpGet]
        [Route("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail(string token, string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return View("Error");
            var result = await _userManager.ConfirmEmailAsync(user, token);
            return View(result.Succeeded ? nameof(ConfirmEmail) : "Error");
        }

        [HttpGet]
        [Route("ResetPassword")]
        public IActionResult ResetPassword(string token, string email)
        {
            var model = new ResetPasswordInput { Token = token, Email = email };
            return View(model);
        }
        [HttpGet]
        [Route("ResetPasswordSuccess")]
        public IActionResult ResetPasswordSuccess()
        {
            return View();
        }

        [HttpPost]
        [Route("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordInput model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return RedirectToAction(nameof(ResetPassword));
            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.TryAddModelError(error.Code, error.Description);
                }
                return View();
            }
            return RedirectToAction(nameof(ResetPasswordSuccess));
        }

        [HttpPost]
        [Route("Logout")]
        public async Task<ActionResult<Object>> Logout()
        {
            // видаляємо аутентифікаційні куки
            await _signInManager.SignOutAsync();
            return new List<string>();
        }


        [HttpPost]
        [Route("SendRecovery")]
        public async Task<ActionResult<Object>> SendRecovery([FromBody] ForgotPasswordInput model )
        {
            List<string> errors = new List<string>();
            if (ModelState.IsValid)
            {
                var user = _context.Users.FirstOrDefault(x => x.Email == model.Email);
                if (user == null)
                {
                    errors.Add("Користувача не знайдено");
                    return errors;
                }
                
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var confirmationLink = Url.Action(nameof(ResetPassword), "Account", new { token, email = model.Email }, Request.Scheme);
                var message = "Перейдіть за посиланням для створення нового пароля: " + confirmationLink;
                await _emailSender.SendEmailAsync(model.Email, "Зміна пароля в LinksRoom", message);
                errors.Add("Ми відправили вам листа. Прочитайте його, будь ласка.");
            }
            else
            {
                foreach (var value in ModelState.Values)
                {
                    foreach (var error in value.Errors)
                    {
                        errors.Add(error.ErrorMessage);
                    }
                }
            }
            return errors;
        }
    }
}
