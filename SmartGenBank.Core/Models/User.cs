using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartGenBank.Core.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(100)]
        [Index(IsUnique = true)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(100)]
        public string LastName { get; set; }

        [StringLength(50)]
        public string MiddleName { get; set; }

        public UserRole Role { get; set; } = UserRole.Customer;

        public int IdNo { get; set; }

        public AccountStatus AccountStatus { get; set; } = AccountStatus.Active;
        public int FailedLoginAttempts { get; set; } = 0;
        public DateTime? LastFailedLoginAttempt { get; set; }

        [StringLength(6)]
        public string? OTP { get; set; }

        public SecurityQuestion SecurityQuestion { get; set; }

        [Required]
        [StringLength(200)]
        public string SecurityAnswer { get; set; }

        public bool IsLockedOut
        {
            get
            {
                if (AccountStatus != AccountStatus.Suspended) return false;

                if (LastFailedLoginAttempt.HasValue)
                {
                    var lockoutDuration = TimeSpan.FromMinutes(15);
                    if(DateTime.UtcNow - LastFailedLoginAttempt.Value > lockoutDuration)
                    {
                        return false;
                    }
                    else
                    {
                        return false;
                    }
                };
                return true;
            }
        }

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
    }

    public enum UserRole
    {
        [Display(Name = "Customer")]
        Customer,

        [Display(Name = "Account executive")]
        AccountExecutive,

        [Display(Name = "Teller")]
        Teller,

        [Display(Name = "Branch manager")]
        BranchManager
    }

    public enum AccountStatus
    {
        [Display(Name = "Account is active")]
        Active,

        [Display(Name = "Account is suspended")]
        Suspended,
    }

    public enum SecurityQuestion
    {
        [Display(Name = "What is your mother's maiden name?")]
        MaidenName,

        [Display(Name = "What is your favourite color?")]
        FavouriteColor,

        [Display(Name = "What is the city where you were born?")]
        BirthCity,

        [Display(Name = "What is the name of your childhood best friend?")]
        ChildhoodFriend
    }
}
