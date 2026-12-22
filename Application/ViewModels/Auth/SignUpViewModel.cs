using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels
{
    public class SignUpViewModel
    {
        [Required(ErrorMessage = "El correo electrónico es requerido")]
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "La contraseña es requerida")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        public string Password { get; set; } = default!;

        [Required(ErrorMessage = "El nombre de usuario es requerido")]
        public string Username { get; set; } = default!;
    }
}
