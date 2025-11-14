using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsStore.Models;

namespace SportsStore.Controllers
{
    public class AccountController : Controller
    {
        private readonly StoreDbContext dbContext;
        private readonly IConfiguration config;

        public AccountController(StoreDbContext context, IConfiguration configuration)
        {
            dbContext = context;
            config = configuration;
        }

        public IActionResult Index() => View();

        // ========== SIGN UP ==========
        [HttpGet("signup")]
        [AllowAnonymous]
        public IActionResult SignUp() => View();

        [HttpPost("signup")]
        [AllowAnonymous]
        public IActionResult SignUp(User user)
        {
            if (dbContext.Users.Any(u => u.NameUser == user.NameUser))
            {
                ModelState.AddModelError("NameUser", "Tên người dùng đã tồn tại.");
                return View(user);
            }

            dbContext.Users.Add(user);
            dbContext.SaveChanges();
            return RedirectToAction("SignIn");
        }

        // ========== SIGN IN ==========
        [HttpGet("signin")]
        [AllowAnonymous]
        public IActionResult SignIn() => View();

        [HttpPost("signin")]
        [AllowAnonymous]
        public IActionResult SignIn(User login)
        {
            var user = dbContext.Users
                .SingleOrDefault(u => u.NameUser == login.NameUser && u.PasswordUser == login.PasswordUser);

            if (user == null)
            {
                ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu.";
                return View("SignIn");
            }

            // Tạo token JWT
            var token = JwtHelper.GenerateToken(user.NameUser, user.RoleUser, config);

            // Lưu vào Session
            HttpContext.Session.SetString("token", token);
            HttpContext.Session.SetString("role", user.RoleUser ?? "");
            HttpContext.Session.SetString("username", user.NameUser ?? "");

            return RedirectToAction("Index", "Home");
        }

        // ========== USER INFO ==========
        [HttpGet("userinfo")]
        [Authorize]
        public IActionResult UserInfo()
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
                return Unauthorized();

            var dbUser = dbContext.Users.FirstOrDefault(u => u.NameUser == username);
            if (dbUser == null) return NotFound();

            return View("UserInfo", dbUser);
        }

        [HttpPost("userinfo")]
        [Authorize]
        public IActionResult UserInfo(User user)
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
                return Unauthorized();

            var dbUser = dbContext.Users.FirstOrDefault(u => u.NameUser == username);
            if (dbUser == null) return NotFound();

            dbUser.PasswordUser = user.PasswordUser;
            dbContext.SaveChanges();

            return View(dbUser);
        }

        // ========== USER LIST (Admin only) ==========
        [HttpGet("admin/userlist")]
        [Authorize(Roles = "Admin")]
        public IActionResult UserList()
        {
            var users = dbContext.Users.ToList();
            return View(users);
        }
    }
}
