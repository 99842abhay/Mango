using Mango.CouponAPI.Model;
using Microsoft.EntityFrameworkCore;

namespace Mango.CouponAPI.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Coupon> Coupons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Coupon>().HasData(
                new Coupon
                {
                    CouponId = 1,
                    CouponCode = "100OFF",
                    DiscountedAmount = 100,
                    MinAmount = 1000
                },
                new Coupon
                {
                    CouponId = 2,
                    CouponCode = "200OFF",
                    DiscountedAmount = 200,
                    MinAmount = 2000
                }
            );
        }
    }
}
