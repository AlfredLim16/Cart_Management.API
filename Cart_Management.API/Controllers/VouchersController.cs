using Microsoft.AspNetCore.Mvc;
using Cart_Management.ApplicationService;
using Cart_Management.API.Models.DTOs;

namespace Cart_Management.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VouchersController : ControllerBase
    {
        private readonly ICartApplicationService _cartService;

        public VouchersController(ICartApplicationService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<VoucherResponse>), StatusCodes.Status200OK)]
        public ActionResult<List<VoucherResponse>> GetAllVouchers()
        {
            var vouchers = _cartService.GetAllVouchers();
            var response = vouchers.Select(v => new VoucherResponse
            {
                Id = v.Id,
                Code = v.Code,
                Type = v.Type.ToString(),
                DiscountAmount = v.DiscountAmount,
                SellerId = v.SellerId
            }).ToList();
            return Ok(response);
        }
    }
}