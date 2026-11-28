using System.ComponentModel.DataAnnotations;

namespace LinksRoom.Models
{
    public class ForgotPasswordInput
    {
        [Required(ErrorMessage = "Поле 'Електронна адреса' не має бути порожнім")]
        [Display(Name = "Електронна пошта")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;
    }
}
