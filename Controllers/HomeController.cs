using Microsoft.AspNetCore.Mvc;

namespace WebServices.Controllers
{
	public class HomeController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}
