namespace Bootcamp.Domain.Models
{
    public class UserModel
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!;

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Email { get; set; } = default!;

        public string? PhoneNumber { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { get; set; } = "System";

        public DateTime UpdatedDate { get; set; }

        public string UpdatedBy { get; set; } = "System";
    }
}
