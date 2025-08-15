using System.ComponentModel.DataAnnotations;

namespace DroneCaio.Models
{
    public class QuoteModel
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

        [Required(ErrorMessage = "Tipo de serviço é obrigatório")]
        [Display(Name = "Tipo de Serviço")]
        public string ServiceType { get; set; } = string.Empty;

        [Display(Name = "Data do Evento")]
        public DateTime? EventDate { get; set; }

        [Display(Name = "Local do Evento")]
        public string Location { get; set; } = string.Empty;

        [Display(Name = "Descrição do Projeto")]
        public string ProjectDescription { get; set; } = string.Empty;

        [Display(Name = "Orçamento Estimado")]
        public string Budget { get; set; } = string.Empty;
    }
}

