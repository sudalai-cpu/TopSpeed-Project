using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;
using System.Text.Json;
using TopSpeed.Application.Contracts.Presistence;
using TopSpeed.Application.ExetensionMethods;
using TopSpeed.Domain.Models;
using TopSpeed.Domain.ViewModel; 
using Microsoft.AspNetCore.Mvc.Rendering;
// Extension method folder name-ah inga correct-aa pōdu

namespace TopSpeed.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? page, bool resetFilter = false)
        {
            IEnumerable<SelectListItem> brandList = _unitOfWork.Brand.Query().Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.ID.ToString()
            });

            IEnumerable<SelectListItem> vehicleType = _unitOfWork.VehicleType.Query().Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.ID.ToString()
            });

            List<Post> posts;

            if (resetFilter)
            {
                TempData.Remove("FilteredPosts");
                TempData.Remove("SelectedBrandId");
                TempData.Remove("SelectedVehicleTypeId");
            }

            // Line 41: GetEnumerator thappu -> Get correct
            if (TempData.ContainsKey("FilteredPosts"))
            {
                posts = TempData.Get<List<Post>>("FilteredPosts");
                TempData.Keep("FilteredPosts");
            }
            else
            {
                posts = await _unitOfWork.Post.GetAllPost();
            }

            int pageSize = 3;
            int pageNumber = page ?? 1;
            int totalItems = posts.Count;

            var pagedPosts = posts.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            HomePostVM homePostVM = new HomePostVM
            {
                Posts = pagedPosts,
                BrandList = brandList,
                VehicleTypeList = vehicleType,
                // Safe Casting with same Key Names
                BrandId = TempData["SelectedBrandId"] != null ? (Guid)TempData["SelectedBrandId"] : Guid.Empty,
                VehicleTypeId = TempData["SelectedVehicleTypeId"] != null ? (Guid)TempData["SelectedVehicleTypeId"] : Guid.Empty
            };

            return View(homePostVM);
        }

        [HttpPost]
        public async Task<IActionResult> Index(HomePostVM homePostVM)
        {
            var posts = await _unitOfWork.Post.GetAllPost(homePostVM.searchBox, homePostVM.BrandId, homePostVM.VehicleTypeId);

            // Inga thaan nee romba thappu pannirukka... Ippadi thaan irukanum:
            TempData.Put("FilteredPosts", posts);
            TempData["SelectedBrandId"] = homePostVM.BrandId;
            TempData["SelectedVehicleTypeId"] = homePostVM.VehicleTypeId;

            return RedirectToAction("Index", new { page = 1, resetFilter = false });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Sudar()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}