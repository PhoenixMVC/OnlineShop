using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.Entities
{
    public class User : IdentityUser<int> , IEntity
    {
        [MaxLength(50)]
        public string? FirstName { get; set; }

        [MaxLength(50)]
        public string? LastName { get; set; }

        public DateTime CreateDate { get; set; }

        public DateTime? UpdateDate { get; set; }

        [MaxLength(15)]
        public string? NationalCode { get; set; }
        public bool IsActive { get; set; }
        public bool IsSetPassword { get; set; }

        [MaxLength(20)]
        public string? CardNumber { get; set; }

        [MaxLength(30)]
        public string? ShebaNumber { get; set; }

        [MaxLength(15)]
        public string? Telephone { get; set; }

        public int? CityId { get; set; }

        public int? ProvinceId { get; set; }

        public DateTime VerifyCodeTime { get; set; }

        public int CounterCode { get; set; }

        public DateTime? ForgetPasswordCodeTime { get; set; }

        [MaxLength(10)]
        public string? ForgetPasswordCode { get; set; }

        public Guid Token { get; set; }
        public virtual ICollection<UserFavorite> UserFavorites { get; set; } = new HashSet<UserFavorite>();
        public virtual ICollection<ProductComment> ProductComments { get; set; } = new HashSet<ProductComment>();
        public virtual ICollection<UserAddress> UserAddresses { get; set; }= new HashSet<UserAddress>();
        public virtual ICollection<UserLastLogin> UserLastLogins { get; set; }= new HashSet<UserLastLogin>();
        public virtual ICollection<UserLastVisit> UserLastVisits { get; set; } = new HashSet<UserLastVisit>();
        public virtual ICollection<UserAuthorizedRoute> UserAuthorizedRoutes { get; set; } = new HashSet<UserAuthorizedRoute>();
    }

    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
        }
    }
    
}
