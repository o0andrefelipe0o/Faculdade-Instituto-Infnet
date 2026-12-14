using AgenciaTurismo.Models;

namespace AgenciaTurismo.Services
{
    // Resultado da tentativa de criar uma reserva: informa se as regras de negócio foram atendidas.
    public class ResultadoReserva
    {
        public bool Sucesso { get; init; }

        public string Mensagem { get; init; } = string.Empty;

        // Nome do campo do formulário associado ao erro (usado em ModelState.AddModelError).
        public string Campo { get; init; } = string.Empty;

        public Reserva? Reserva { get; init; }

        // Verdadeiro quando o evento CapacityReached foi disparado nesta operação.
        public bool CapacidadeAtingida { get; init; }
    }
}
