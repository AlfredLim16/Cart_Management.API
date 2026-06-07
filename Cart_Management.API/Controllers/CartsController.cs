using Microsoft.AspNetCore.Mvc;
using Cart_Management.ApplicationService;
using Cart_Management.Core.Models;
using Cart_Management.API.Models.DTOs;

namespace Cart_Management.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartsController : ControllerBase
    {
        private readonly ICartApplicationService _cartService;

        public CartsController(ICartApplicationService cartService)
        {
            _cartService = cartService;
        }

        // HttpPost: /api/carts
        // ProducesResponseType: 201 Created, 400 Bad Request
        [HttpPost]
        [ProducesResponseType(typeof(CartResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<CartResponse> CreateCart([FromBody] CreateCartRequest request)
        {
            var cartId = _cartService.CreateCart(request.UserId);
            var cart = _cartService.GetCart(cartId);
            return CreatedAtAction(nameof(GetCart), new { cartId = cartId }, MapToResponse(cart));
        }

        // HttpGet: /api/carts/{cartId}
        // ProducesResponseType: 200 OK, 400 Bad Request
        [HttpGet("{cartId}")]
        [ProducesResponseType(typeof(CartResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<CartResponse> GetCart(Guid cartId)
        {
            var cart = _cartService.GetCart(cartId);
            return Ok(MapToResponse(cart));
        }

        // HttpGet: /api/carts/user/{userId}
        // ProducesResponseType: 200 OK, 404 Not Found
        [HttpGet("user/{userId}")]
        [ProducesResponseType(typeof(CartResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<CartResponse> GetCartByUserId(Guid userId)
        {
            var cartId = _cartService.GetCartByUserId(userId);
            if (cartId == null)
                return NotFound(new { error = "Cart not found for user." });

            var cart = _cartService.GetCart(cartId.Value);
            return Ok(MapToResponse(cart));
        }

        // HttpDelete: /api/carts/{cartId}
        // ProducesResponseType: 204 No Content, 400 Bad Request
        [HttpDelete("{cartId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult ClearCart(Guid cartId)
        {
            _cartService.ClearCart(cartId);
            return NoContent();
        }

        // HttpPost: /api/carts/{cartId}/checkout
        // ProducesResponseType: 200 OK, 400 Bad Request
        [HttpPost("{cartId}/checkout")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult CheckoutCart(Guid cartId)
        {
            _cartService.CheckoutCart(cartId);
            return Ok(new { message = "Checkout successful." });
        }

        // HttpGet: /api/carts/{cartId}/total
        // ProducesResponseType: 200 OK, 400 Bad Request
        [HttpGet("{cartId}/total")]
        [ProducesResponseType(typeof(decimal), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<decimal> GetCartTotal(Guid cartId)
        {
            var total = _cartService.GetCartTotal(cartId);
            return Ok(total);
        }

        // HttpGet: /api/carts/{cartId}/items
        // ProducesResponseType: 200 OK, 400 Bad Request
        [HttpGet("{cartId}/items")]
        [ProducesResponseType(typeof(List<CartItemResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<List<CartItemResponse>> GetCartItems(Guid cartId)
        {
            var items = _cartService.GetCartItems(cartId);
            return Ok(MapToItemResponse(items));
        }

        // HttpPost: /api/carts/{cartId}/items
        // ProducesResponseType: 200 OK, 400 Bad Request
        [HttpPost("{cartId}/items")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AddItem(Guid cartId, [FromBody] AddItemRequest request)
        {
            _cartService.AddItem(cartId, request.ProductId, request.Quantity);
            return Ok(new { message = "Item added to cart." });
        }

        // HttpPut: /api/carts/{cartId}/items/{productId}
        // ProducesResponseType: 200 OK, 400 Bad Request
        [HttpPut("{cartId}/items/{productId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult UpdateItemQuantity(Guid cartId, Guid productId, [FromBody] UpdateItemRequest request)
        {
            _cartService.UpdateItemQuantity(cartId, productId, request.NewQuantity);
            return Ok(new { message = "Item quantity updated." });
        }

        // HttpDelete: /api/carts/{cartId}/items/{productId}
        // ProducesResponseType: 200 OK, 400 Bad Request
        [HttpDelete("{cartId}/items/{productId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult RemoveItem(Guid cartId, Guid productId)
        {
            _cartService.RemoveItem(cartId, productId);
            return Ok(new { message = "Item removed from cart." });
        }

        // HttpPost: /api/carts/{cartId}/update-prices
        // ProducesResponseType: 200 OK, 400 Bad Request
        [HttpPost("{cartId}/update-prices")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult UpdateCartItemPrices(Guid cartId)
        {
            _cartService.UpdateCartItemPrices(cartId);
            return Ok(new { message = "Cart item prices updated." });
        }

        // HttpGet: /api/carts/{cartId}/vouchers
        // ProducesResponseType: 200 OK, 400 Bad Request
        [HttpGet("{cartId}/vouchers")]
        [ProducesResponseType(typeof(List<VoucherResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<List<VoucherResponse>> GetCartVouchers(Guid cartId)
        {
            var vouchers = _cartService.GetCartVouchers(cartId);
            return Ok(MapToVoucherResponse(vouchers));
        }

        // HttpPost: /api/carts/{cartId}/vouchers
        // ProducesResponseType: 200 OK, 400 Bad Request
        [HttpPost("{cartId}/vouchers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult ApplyVoucher(Guid cartId, [FromBody] ApplyVoucherRequest request)
        {
            _cartService.ApplyVoucher(cartId, request.Code);
            return Ok(new { message = $"Voucher '{request.Code}' applied successfully." });
        }

        private CartResponse MapToResponse(Cart cart)
        {
            var items = _cartService.GetCartItems(cart.Id);
            var vouchers = _cartService.GetCartVouchers(cart.Id);
            var total = _cartService.GetCartTotal(cart.Id);

            return new CartResponse
            {
                Id = cart.Id,
                UserId = cart.UserId,
                Items = items.Select(i => new CartItemResponse
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Status = i.Status.ToString()
                }).ToList(),
                Total = total,
                AppliedVouchers = vouchers.Select(v => new VoucherResponse
                {
                    Id = v.Id,
                    Code = v.Code,
                    Type = v.Type.ToString(),
                    DiscountAmount = v.DiscountAmount,
                    SellerId = v.SellerId
                }).ToList()
            };
        }

        private List<CartItemResponse> MapToItemResponse(List<CartItem> items)
        {
            return items.Select(i => new CartItemResponse
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                Status = i.Status.ToString()
            }).ToList();
        }

        private List<VoucherResponse> MapToVoucherResponse(List<Voucher> vouchers)
        {
            return vouchers.Select(v => new VoucherResponse
            {
                Id = v.Id,
                Code = v.Code,
                Type = v.Type.ToString(),
                DiscountAmount = v.DiscountAmount,
                SellerId = v.SellerId
            }).ToList();
        }
    }
}