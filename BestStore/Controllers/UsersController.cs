using BestStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BestStore.Controllers
{
	[Authorize(Roles = "admin")]
	[Route("/Admin/[controller]/{action=Index}/{id?}")]
	public class UsersController : Controller
	{
		private readonly UserManager<ApplicationUser> userManager;
		private readonly RoleManager<IdentityRole> roleManager;

		public UsersController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
			this.userManager = userManager;
			this.roleManager = roleManager;
		}
        public IActionResult Index()
		{
			var users = userManager.Users.OrderByDescending(u => u.CreateAt).ToList();
			return View(users);
		}

		public async Task<IActionResult> Details(string? id)
		{
			if (id == null)
			{
				return RedirectToAction("Index", "Users");
			}

			var appUser = await userManager.FindByIdAsync(id);
			if (appUser == null)
			{
				return RedirectToAction("Index", "Users");
			}

			ViewBag.Roles = await userManager.GetRolesAsync(appUser);

			return View(appUser);
		}
	}
}
