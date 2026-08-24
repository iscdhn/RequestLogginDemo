using Microsoft.AspNetCore.Mvc;
using RequestLogginDemo.Models;

namespace RequestLogginDemo.Controllers
{
    public class DistrictController : Controller
    {
        public readonly AjaxDemoContext context;

        public DistrictController(AjaxDemoContext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            var district = context.Districts.ToList();
            return View(district);
        }
    }
}
