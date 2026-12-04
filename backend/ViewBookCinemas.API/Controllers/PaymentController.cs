
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewBookCinemas.API.Models.DTOs.Payment;
using ViewBookCinemas.API.Services.Interfaces;

namespace ViewBookCinemas.API.Controllers
{
    [ApiController]
    [Route("api/payments")]
    [Authorize(Roles = "Admin,Manager")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // GET: api/payments
        // GET: api/payments?paymentStatus=Success
        // GET: api/payments?paymentMethod=MoMo
        // GET: api/payments?bookingId=1
        // GET: api/payments?fromDate=2026-11-10&toDate=2026-11-30
        [HttpGet]
        public async Task<ActionResult<List<PaymentResponseDto>>> GetAllPayments(
            [FromQuery] int? bookingId,
            [FromQuery] string? paymentMethod,
            [FromQuery] string? paymentStatus,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate
        )
        {
            if (fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value.Date > toDate.Value.Date)
            {
                return BadRequest(new
                {
                    message = "Ngày bắt đầu không được sau ngày kết thúc."
                });
            }

            var payments = await _paymentService.GetAllPaymentsAsync(
                bookingId,
                paymentMethod,
                paymentStatus,
                fromDate,
                toDate
            );

            return Ok(payments);
        }

        // GET: api/payments/1
        [HttpGet("{paymentId:int}")]
        public async Task<ActionResult<PaymentResponseDto>> GetPaymentById(
            int paymentId
        )
        {
            var payment = await _paymentService.GetPaymentByIdAsync(
                paymentId
            );

            if (payment == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy giao dịch."
                });
            }

            return Ok(payment);
        }

        // GET: api/payments/statistics
        // GET: api/payments/statistics?fromDate=2026-11-01&toDate=2026-11-30
        [HttpGet("statistics")]
        public async Task<ActionResult<PaymentStatisticsDto>> GetPaymentStatistics(
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate
        )
        {
            if (fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value.Date > toDate.Value.Date)
            {
                return BadRequest(new
                {
                    message = "Ngày bắt đầu không được sau ngày kết thúc."
                });
            }

            var statistics =
                await _paymentService.GetPaymentStatisticsAsync(
                    fromDate,
                    toDate
                );

            return Ok(statistics);
        }
    }
}
