using System.ComponentModel.DataAnnotations;

namespace Api.Models
{
    public class UserDTO
    {
        [RegularExpression("^[a-zA-Z0-9а-яА-Я]+$", ErrorMessage = "Поле не должно содержать спецсимволы")]
        public string Username { get; set; }
        [RegularExpression("^[a-zA-Z0-9а-яА-Я]+$", ErrorMessage = "Поле не должно содержать спецсимволы")]
        public string UserPassword { get; set; }
    }
}
