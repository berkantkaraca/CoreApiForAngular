using CoreApiForAngular.Models.Products.ResponseModels;
using CoreApiForAngular.Models.Contexts;
using CoreApiForAngular.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoreApiForAngular.Models.Products.RequestModels;

namespace CoreApiForAngular.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly MyContext _db;

        public ProductsController(MyContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            List<ProductResponseModel> products = await _db.Products
                .Select(p => new ProductResponseModel
                {
                    Id = p.Id,
                    CategoryName = p.Category.CategoryName,
                    ProductName = p.ProductName,
                    CategoryId = p.CategoryId,
                    UnitPrice = p.UnitPrice
                })
                .ToListAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            ProductResponseModel? product = await _db.Products
                .Where(p => p.Id == id)
                .Select(p => new ProductResponseModel
                {
                    Id = p.Id,
                    CategoryName = p.Category.CategoryName,
                    ProductName = p.ProductName,
                    CategoryId = p.CategoryId,
                    UnitPrice = p.UnitPrice
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return Ok("Ürün bulunamadı");
            }

            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductRequestModel model)
        {
            Product category = new Product
            {
                ProductName = model.ProductName,
                CategoryId = model.CategoryId,
                UnitPrice = model.UnitPrice
            };

            await _db.Products.AddAsync(category);
            await _db.SaveChangesAsync();

            return Ok("Ürün eklendi"); //entity yerine mesaj döndürüldü, Angular'da bu bize bir header response text olarak explicir şekilde almadığımız için json serialize hatası verecek.
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProduct(UpdateProductRequestModel model)
        {
            Product? originalProduct = await _db.Products.FindAsync(model.Id);

            originalProduct.ProductName = model.ProductName;
            originalProduct.UnitPrice = model.UnitPrice;
            originalProduct.CategoryId = model.CategoryId;
            originalProduct.UpdatedDate = DateTime.Now;
            await _db.SaveChangesAsync();

            return Ok($"{model.Id} id'li ürün güncellendi");
        }

        //FromBody kullanılmazsa dış kaynaklar (angular gibi) bu metottaki parametreye veri gönderemez.
        [HttpDelete]
        public async Task<IActionResult> DeleteProduct([FromBody] int id)
        {
            _db.Products.Remove(await _db.Products.FindAsync(id));
            await _db.SaveChangesAsync();
            return Ok($"{id} id'li ürün silindi");
        }
    }
}
