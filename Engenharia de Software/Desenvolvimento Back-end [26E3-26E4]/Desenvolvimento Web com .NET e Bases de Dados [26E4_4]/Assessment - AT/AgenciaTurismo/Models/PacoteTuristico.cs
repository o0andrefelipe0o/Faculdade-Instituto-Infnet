using System.ComponentModel.DataAnnotations.Schema;

namespace AgenciaTurismo.Models
{
    // Exercício 10 - Pacote turístico.
    /* Regra de negócio:
     * Um pacote pode incluir vários destinos (N:N com CidadeDestino).
     * Cada pacote tem um número máximo de participantes (CapacidadeMaxima).
     */
    public class PacoteTuristico
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public DateTime DataInicio { get; set; }

        // Tamanho do pacote em dias. Usado no Func<int, decimal, decimal> do exercício 3.
        public int QuantidadeDias { get; set; }

        public int CapacidadeMaxima { get; set; }

        // Valor da diária. Usado no CalculateDelegate do exercício 1 e no Func do exercício 3.
        public decimal Preco { get; set; }

        public List<CidadeDestino> Destinos { get; set; } = new();

        public List<Reserva> Reservas { get; set; } = new();

        // Propriedades calculadas não são colunas no banco. Dependem de Reservas carregado com Include.
        [NotMapped]
        public int VagasDisponiveis => Math.Max(0, CapacidadeMaxima - Reservas.Count);

        // Apenas pacotes com data futura e vagas disponíveis podem ser reservados.
        [NotMapped]
        public bool DataFutura => DataInicio.Date > DateTime.Today;

        [NotMapped]
        public bool DisponivelParaReserva => DataFutura && VagasDisponiveis > 0;

        [NotMapped]
        public DateTime DataTermino => DataInicio.AddDays(QuantidadeDias - 1);
    }
}
