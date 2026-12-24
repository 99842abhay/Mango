using AutoMapper;
using Mango.CouponAPI.Data;
using Mango.CouponAPI.DTOs;
using Mango.CouponAPI.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mango.CouponAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public CouponAPIController(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CouponDto>>> GetCoupons()
        {
            var coupons = await _db.Coupons.ToListAsync();
            return Ok(_mapper.Map<IEnumerable<CouponDto>>(coupons));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CouponDto>> GetCoupon(int id)
        {
            var coupon = await _db.Coupons.FirstOrDefaultAsync(c => c.CouponId == id);
            if (coupon == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<CouponDto>(coupon));
        }

        [HttpPost]
        public async Task<ActionResult<CouponDto>> CreateCoupon([FromBody] CouponDto couponDto)
        {
            if (couponDto == null)
            {
                return BadRequest();
            }

            var coupon = _mapper.Map<Coupon>(couponDto);
            _db.Coupons.Add(coupon);
            await _db.SaveChangesAsync();

            var resultDto = _mapper.Map<CouponDto>(coupon);
            return CreatedAtAction(nameof(GetCoupon), new { id = coupon.CouponId }, resultDto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCoupon(int id, [FromBody] CouponDto couponDto)
        {
            if (couponDto == null || id != couponDto.CouponId)
            {
                return BadRequest();
            }

            var coupon = await _db.Coupons.FirstOrDefaultAsync(c => c.CouponId == id);
            if (coupon == null)
            {
                return NotFound();
            }

            _mapper.Map(couponDto, coupon);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCoupon(int id)
        {
            var coupon = await _db.Coupons.FirstOrDefaultAsync(c => c.CouponId == id);
            if (coupon == null)
            {
                return NotFound();
            }

            _db.Coupons.Remove(coupon);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
