using AIReactRealTimeTasks.Data;
using AIReactRealTimeTasks.Data.Repositories;
using AIReactRealTimeTasks.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AIReactRealTimeTasks.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly string _connectionString;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IConfiguration configuration, ILogger<AccountController> logger)
        {
            _connectionString = configuration.GetConnectionString("ConStr");
            _logger = logger;
        }

        [HttpPost("signup")]
        public IActionResult Signup(SignupViewModel viewModel)
        {
            var repo = new UserRepository(_connectionString);
            if (repo.GetByEmail(viewModel.Email) != null)
            {
                return Conflict(new { message = "That email already has an account." });
            }

            var user = new User
            {
                FirstName = viewModel.FirstName,
                LastName = viewModel.LastName,
                Email = viewModel.Email
            };
            repo.Signup(user, viewModel.Password);
            _logger.LogInformation("User {UserId} signed up", user.Id);
            return Ok();
        }

        [HttpPost("login")]
        public async Task<User> Login(LoginViewModel viewModel)
        {
            var repo = new UserRepository(_connectionString);
            var user = repo.Login(viewModel.Email, viewModel.Password);

            if (user == null)
            {
                _logger.LogWarning("Failed login attempt");
                return null;
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, user.Email)
            };

            await HttpContext.SignInAsync(new ClaimsPrincipal(
                new ClaimsIdentity(claims, "Cookies", ClaimTypes.Email, "role")));

            _logger.LogInformation("User {UserId} logged in", user.Id);
            return user;
        }

        [HttpGet("getcurrentuser")]
        public User GetCurrentUser()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return null;
            }

            var repo = new UserRepository(_connectionString);
            return repo.GetByEmail(User.Identity.Name);
        }

        [HttpPost("logout")]
        public async Task Logout()
        {
            await HttpContext.SignOutAsync();
        }
    }
}
