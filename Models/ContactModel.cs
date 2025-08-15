using System.ComponentModel.DataAnnotations;

namespace DroneCaio.Models
{
    public class ContactModel
    {
        [Required(ErrorMessage = "Nome é obrigatório")]
        [Display(Name = "Nome")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefone é obrigatório")]
        [Display(Name = "Telefone")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mensagem é obrigatória")]
        [Display(Name = "Mensagem")]
        public string Message { get; set; } = string.Empty;
    }
}

