using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace LinksRoom.Models
{
    public class LoginInput
    {
        [Required(ErrorMessage = "Пошта - обов'язкове поле.")]
        [EmailAddress(ErrorMessage = "Ця пошта не виглядає як пошта.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Пароль - обов'язкове поле.")]
        [DataType(DataType.Password, ErrorMessage = "Пароль має бути паролем!")]
        public string Password { get; set; }

        public bool RememberMe { get; set; }

    }
}
