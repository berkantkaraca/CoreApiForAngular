using CoreApiForAngular.Models.Categories.RequestModels;
using CoreApiForAngular.Models.Categories.ResponseModels;
using CoreApiForAngular.Models.Contexts;
using CoreApiForAngular.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoreApiForAngular.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly MyContext _db;

        public CategoriesController(MyContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            List<CategoryResponseModel> categories = await _db.Categories
                .Select(c => new CategoryResponseModel
                {
                    Id = c.Id,
                    CategoryName = c.CategoryName,
                    Description = c.Description
                })
                .ToListAsync();

            return Ok(categories);
        }

        //Todo: getById angular ödevi
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            CategoryResponseModel? category = await _db.Categories
                .Where(c => c.Id == id)
                .Select(c => new CategoryResponseModel
                {
                    Id = c.Id,
                    CategoryName = c.CategoryName,
                    Description = c.Description
                })
                .FirstOrDefaultAsync();

            if (category == null)
            {
                return Ok("Kategori bulunamadı");
            }

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryRequestModel model)
        {
            Category category = new Category
            {
                CategoryName = model.CategoryName,
                Description = model.Description
            };

            await _db.Categories.AddAsync(category);
            await _db.SaveChangesAsync();

            return Ok("Kategori eklendi"); //entity yerine mesaj döndürüldü, Angular'da bu bize bir header response text olarak explicir şekilde almadığımız için json serialize hatası verecek.
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryRequestModel model)
        {
            Category? originalCategory = await _db.Categories.FindAsync(model.Id);

            originalCategory.CategoryName = model.CategoryName;
            originalCategory.Description = model.Description;
            await _db.SaveChangesAsync();
            
            return Ok($"{model.Id} id'li kategori güncellendi");
        }

        //FromBody kullanılmazsa dış kaynaklar (angular gibi) bu metottaki parametreye veri gönderemez.
        [HttpDelete]
        public async Task<IActionResult> DeleteCategory([FromBody] int id)
        {
            _db.Categories.Remove(await _db.Categories.FindAsync(id));
            await _db.SaveChangesAsync();
            return Ok($"{id} id'li kategori silindi");
        }

        //Todo: Ödev softDelete operasyonu

    }
}
//http://localhost:5231/api/Categories
