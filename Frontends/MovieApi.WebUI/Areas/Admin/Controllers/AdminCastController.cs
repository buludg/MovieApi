using Microsoft.AspNetCore.Mvc;
using MovieApi.Dto.Dtos.AdminCast;
using Newtonsoft.Json;
using System.Text;

namespace MovieApi.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminCastController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminCastController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> CastList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7292/api/Casts");

            if(responseMessage.IsSuccessStatusCode)
            {
                var jsonData=await responseMessage.Content.ReadAsStringAsync();
                var values=JsonConvert.DeserializeObject<List<AdminCastListDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public IActionResult CreateCast()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>CreateCast(CreateAdminCastDto createAdminCastDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createAdminCastDto);
            StringContent stringContent= new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("https://localhost:7292/api/Casts",stringContent);
            if(responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("CastList");
            }
            return View();
        }
        public async Task<IActionResult>DeleteCast(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync("https://localhost:7292/api/Casts?id=" + id);
            if(responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("CastList");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult>UpdateCast(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7292/api/Casts/GetCastById?id=" + id);
            var jsonData=await responseMessage.Content.ReadAsStringAsync();
            var value = JsonConvert.DeserializeObject<GetCastByIdDto>(jsonData);
            return View(value);
        }
        [HttpPost]
        public async Task<IActionResult>UpdateCast(UpdateAdminCastDto updateAdminCastDto)
        {
            var client=_httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateAdminCastDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            await client.PutAsync("https://localhost:7292/api/Casts", stringContent);
            return RedirectToAction("CastList");
        }
        
    }
}
