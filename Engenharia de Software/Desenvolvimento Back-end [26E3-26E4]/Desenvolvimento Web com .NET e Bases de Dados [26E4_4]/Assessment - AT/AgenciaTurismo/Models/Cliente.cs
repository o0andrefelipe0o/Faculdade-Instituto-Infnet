using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models
{
    // Exercício 10 - Cliente da agência. Relacionamento 1:N com Reserva (um cliente pode realizar várias reservas).
    // As Data Annotations são usadas pelas páginas CRUD geradas por scaffolding no exercício 11.
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Este campo é obrigatório.")]
        [MinLength(3, ErrorMessage = "Este campo deve ter no mínimo 3 caracteres.")]
        [StringLength(100, ErrorMessage = "Este campo deve ter no máximo 100 caracteres.")]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Este campo é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(100, ErrorMessage = "Este campo deve ter no máximo 100 caracteres.")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Data de cadastro")]
        [DataType(DataType.Date)]
        public DateTime DataCadastro { get; set; }

        // Exercício 12 - Exclusão lógica. Quando preenchido, o cliente é considerado excluído, mas o registro (e o histórico de reservas) continua no banco.
        [Display(Name = "Excluído em")]
        public DateTime? DeletedAt { get; set; }

        public List<Reserva> Reservas { get; set; } = new();
    }
}
