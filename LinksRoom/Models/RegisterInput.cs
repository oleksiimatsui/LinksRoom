using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace LinksRoom.Models
{
    public class RegisterInput
    {
        [Required(ErrorMessage = "Поле 'Ім'я' не має бути порожнім")]
        [Display(Name = "Ім'я")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Поле 'Електронна адреса' не має бути порожнім")]
        [Display(Name ="Електронна пошта")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required(ErrorMessage = "Поле 'Пароль' не має бути порожнім")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Поле 'Підтвердіть пароль' не має бути порожнім")]
        [Compare("Password", ErrorMessage ="Паролі не співпадають.")]
        [DataType(DataType.Password)]
        [Display(Name = "Підтвердіть пароль")]
        public string PasswordConfirm { get; set; }
    }
}
