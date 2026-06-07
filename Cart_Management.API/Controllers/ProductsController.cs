using Microsoft.AspNetCore.Mvc;
using Cart_Management.ApplicationService;
using Cart_Management.API.Models.DTOs;

namespace Cart_Management.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ICartApplicationService _cartService;

        public ProductsController(ICartApplicationService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<ProductResponse>), StatusCodes.Status200OK)]
        public ActionResult<List<ProductResponse>> GetAllProducts()
        {
            var products = _cartService.GetAllProducts();
            var response = products.Select(p => new ProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                UnitPrice = p.UnitPrice,
                Stock = p.Stock,
                SellerId = p.SellerId
            }).ToList();
            return Ok(response);
        }

        [HttpGet("{productId}")]
        [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ProductResponse> GetProduct(Guid productId)
        {
            var product = _cartService.GetProduct(productId);
            if (product == null)
                return NotFound(new { error = $"Product '{productId}' not found." });

            return Ok(new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                UnitPrice = product.UnitPrice,
                Stock = product.Stock,
                SellerId = product.SellerId
            });
        }

        [HttpGet("{productId}/stock")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<int> GetAvailableStock(Guid productId)
        {
            var stock = _cartService.GetAvailableStock(productId);
            return Ok(stock);
        }
    }
}