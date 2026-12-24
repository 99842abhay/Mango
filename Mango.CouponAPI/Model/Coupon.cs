using System.ComponentModel.DataAnnotations;

namespace Mango.CouponAPI.Model
{
    public class Coupon
    {
        [Key]
        public int CouponId { get; set; }
        [Required]
        public string CouponCode { get; set; } = string.Empty;
        [Required]
        public double DiscountedAmount { get; set; }
        public int MinAmount { get; set; }
    }
}
