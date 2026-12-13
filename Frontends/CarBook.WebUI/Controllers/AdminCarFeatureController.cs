using System.Text;
using CarBook.Dto.CarFeatureDtos;
using CarBook.Dto.CarDtos;
using CarBook.Dto.FeatureDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CarBook.WebUI.Controllers
{
    public class AdminCarFeatureController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminCarFeatureController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(int? id = null, int? carId = null)
        {
            var selectedCarId = carId ?? id ?? 0;
            var carFeatures = new List<ResultCarFeatureDto>();
            var features = new List<ResultFeatureDto>();

            ViewBag.CarId = selectedCarId;
            ViewBag.Features = features;

            if (selectedCarId <= 0)
            {
                ViewBag.ErrorMessage = "Geçerli bir araç seçilmedi. Lütfen araç listesinden Özellikler bağlantısını kullanın.";
                return View(carFeatures);
            }

            var client = _httpClientFactory.CreateClient("CarBookApi");
            var carsResponse = await client.GetAsync("api/Cars/GetCarWithBrand");
            if (carsResponse.IsSuccessStatusCode)
            {
                var carsJson = await carsResponse.Content.ReadAsStringAsync();
                var cars = JsonConvert.DeserializeObject<List<ResultCarWithBrandsDtos>>(carsJson) ?? new List<ResultCarWithBrandsDtos>();
                var selectedCar = cars.FirstOrDefault(x => x.CarId == selectedCarId);
                if (selectedCar != null)
                {
                    ViewBag.CarDescription = $"{selectedCar.BrandName} {selectedCar.Model}";
                }
            }

            var carFeaturesResponse = await client.GetAsync($"api/CarFeatures/car/{selectedCarId}");
            if (carFeaturesResponse.IsSuccessStatusCode)
            {
                var jsonData = await carFeaturesResponse.Content.ReadAsStringAsync();
                carFeatures = JsonConvert.DeserializeObject<List<ResultCarFeatureDto>>(jsonData) ?? new List<ResultCarFeatureDto>();
            }

            var featuresResponse = await client.GetAsync("api/Features");
            if (featuresResponse.IsSuccessStatusCode)
            {
                var jsonData = await featuresResponse.Content.ReadAsStringAsync();
                features = JsonConvert.DeserializeObject<List<ResultFeatureDto>>(jsonData) ?? new List<ResultFeatureDto>();
            }

            ViewBag.Features = features;
            return View(carFeatures);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCarFeature(CreateCarFeatureDto createCarFeatureDto)
        {
            if (createCarFeatureDto.CarId <= 0)
            {
                TempData["ErrorMessage"] = "CarId 0 veya daha küçük. Özellik eklenmedi; önce geçerli bir araç seçin.";
                return RedirectToAction(nameof(Index), new { carId = createCarFeatureDto.CarId });
            }

            var client = _httpClientFactory.CreateClient("CarBookApi");
            var jsonData = JsonConvert.SerializeObject(createCarFeatureDto);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("api/CarFeatures", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                TempData["ErrorMessage"] = string.IsNullOrWhiteSpace(errorMessage)
                    ? "Araç özelliği eklenemedi."
                    : errorMessage.Trim().Trim('"');
            }

            return RedirectToAction(nameof(Index), new { carId = createCarFeatureDto.CarId });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAvailability(UpdateCarFeatureDto updateCarFeatureDto)
        {
            if (updateCarFeatureDto.CarId <= 0)
            {
                TempData["ErrorMessage"] = "CarId 0 veya daha küçük. Özellik durumu güncellenmedi; önce geçerli bir araç seçin.";
                return RedirectToAction(nameof(Index), new { carId = updateCarFeatureDto.CarId });
            }

            var client = _httpClientFactory.CreateClient("CarBookApi");
            var jsonData = JsonConvert.SerializeObject(updateCarFeatureDto);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PutAsync("api/CarFeatures", content);

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Özellik durumu güncellenemedi.";
            }

            return RedirectToAction(nameof(Index), new { carId = updateCarFeatureDto.CarId });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveCarFeature(int id, int carId)
        {
            if (carId <= 0)
            {
                TempData["ErrorMessage"] = "CarId 0 veya daha küçük. Özellik silinmedi; önce geçerli bir araç seçin.";
                return RedirectToAction(nameof(Index), new { carId });
            }

            var client = _httpClientFactory.CreateClient("CarBookApi");
            var response = await client.DeleteAsync($"api/CarFeatures/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Araç özelliği silinemedi.";
            }

            return RedirectToAction(nameof(Index), new { carId });
        }
    }
}
