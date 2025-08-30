using Api.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly InterfaceClient _interfaceClient;

        public HomeController(ILogger<HomeController> logger, InterfaceClient interfaceClient)
        {
            _logger = logger;
            _interfaceClient = interfaceClient;
        }

        public async Task<IActionResult> Index()
        {
            var tasks = await _interfaceClient.GetAllTasks();
            return View(tasks);
        }
        [HttpGet]
        public async Task<IActionResult> CreateTask()
        {
            var users = await _interfaceClient.GetAllUsers();
            List<int> ids = new List<int>();
            foreach (var user in users)
                ids.Add(user.UserId);
            ViewBag.Users = ids;

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateTask([FromForm] Api.Models.TaskDTO task)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var user = await _interfaceClient.GetUser(task.TaskUserId);
                    task.TaskUserId = user.UserId;
                }
                catch (Exception ex)
                {
                    var users = await _interfaceClient.GetAllUsers();
                    List<int> ids = new List<int>();
                    foreach (var user in users)
                        ids.Add(user.UserId);
                    ViewBag.Users = ids;
                    return View("CreateTask");
                }
                await _interfaceClient.CreateTask(task);
                return RedirectToAction("Index");
            }
            else return View("CreateTask");
        }
        public async Task<IActionResult> EditTaskView([FromQuery] string search, Tasks task)
        {
            var tasks = await _interfaceClient.GetTask(Convert.ToInt32(search));

            var users = await _interfaceClient.GetAllUsers();
            List<int> ids = new List<int>();
            foreach (var user in users)
                ids.Add(user.UserId);
            ViewBag.Users = ids;

            return View(tasks);
        }
        [HttpPost]
        public async Task<IActionResult> EditTask([FromForm] Api.Models.Tasks task)
        {
            if (ModelState.IsValid)
                await _interfaceClient.EditTask(task.TaskId, task);
            else return View("EditTaskView");
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> DeleteTask([FromForm] Api.Models.Tasks task)
        {
            await _interfaceClient.DeleteTask(task.TaskId);
            return RedirectToAction("Index");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public async Task<IActionResult> SignUp()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SignUp([FromForm] Api.Models.Users user)
        {
            if (ModelState.IsValid)
                await _interfaceClient.CreateUser(user);
            else return View("SignUp");
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> SignIn()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SignIn([FromForm] UserDTO user)
        {
            if (ModelState.IsValid)
            {
                var response = await _interfaceClient.Authorize(user);
                if (response == "200")
                {
                    return RedirectToAction("Index");
                }
            }
            else return View("SignIn");
            return Redirect("/");
        }
    }
}
