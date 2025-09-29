using System.ComponentModel.DataAnnotations;

namespace crud.Models
{
    public class SignInModel
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
    public class GetUserModel
    {
        public string Id { get; set; }
    }

    public class UserUpdateModel
    {
        [Required]
        public string Id { get; set; } = null!;

        public string? Name { get; set; }

        public string? Email { get; set; }

        public int? Gender { get; set; }

        public string? Password { get; set; }

        public bool? IsDeleted { get; set; }

        public string? ProfileImage { get; set; }
    }

}
