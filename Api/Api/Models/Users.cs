using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Api.Models
{
    public class Users
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("UserId")]
        public int UserId { get; set; }
        [Column("UserName")]
        [RegularExpression("^[a-zA-Z0-9а-яА-Я]+$", ErrorMessage = "Поле не должно содержать спецсимволы")]
        public string UserName { get; set; } = string.Empty;
        [Column("UserPasswordHash")]
        [RegularExpression("^[a-zA-Z0-9а-яА-Я]+$", ErrorMessage = "Поле не должно содержать спецсимволы")]
        [DataType(DataType.Password)]
        public string UserPasswordHash { get; set; } = string.Empty;
    }
}
