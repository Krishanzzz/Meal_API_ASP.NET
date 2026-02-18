using MealDBWebApi.Models;
using MealDBWebApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MealDBWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MealController : ControllerBase
    {
        private readonly MealService mealsrv;
        public MealController(MealService mealService)
        {
            mealsrv = mealService;
        }

        [HttpGet("name/{name}")]
        public async Task<IActionResult> GetByNameAsync(string name)
        {
            string url = $"https://www.themealdb.com/api/json/v1/1/search.php?s={name}";
            var meals = await mealsrv.SearchAsync(url);
            return Ok(meals);
        }

        [HttpGet("firstCharacter/{c}")]
        public async Task<IActionResult> GetByFirstCharacterAsync(char c)
        {
            string url = $"https://www.themealdb.com/api/json/v1/1/search.php?f={c}";
            var meals = await mealsrv.SearchAsync(url);
            return Ok(meals);
        }

        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetByCategoryAsync(string category)
        {
            string url = $"https://www.themealdb.com/api/json/v1/1/filter.php?c={category}";
            var meals = await mealsrv.SearchAsync(url);
            return Ok(meals);
        }

        [HttpGet("area/{area}")]
        public async Task<IActionResult> GetByAreaName(string area)
        {
            string url = $"https://www.themealdb.com/api/json/v1/1/filter.php?a={area}";
            var meals = await mealsrv.SearchAsync(url);
            return Ok(meals);
        }
    }
}
