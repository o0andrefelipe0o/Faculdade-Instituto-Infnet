namespace AgenciaTurismo.Models
{
    // Exercício 10 - Reserva, liga um Cliente a um PacoteTuristico (N:1 com cada um).
    // Um cliente não pode reservar o mesmo pacote mais de uma vez para a mesma data índice único ClienteId + PacoteTuristicoId + DataReserva.
    public class Reserva
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }

        public Cliente Cliente { get; set; } = null!;

        public int PacoteTuristicoId { get; set; }

        public PacoteTuristico PacoteTuristico { get; set; } = null!;

        // Data em que a reserva foi registrada (somente a data, sem horário).
        public DateTime DataReserva { get; set; }

        // Campo de texto do formulário CreateReserva do exercício 5 com nome e telefone de um contato de emergência.
        public string ContatoEmergencia { get; set; } = string.Empty;

        // Exercício 4 - Evento disparado quando o número de reservas do pacote atinge ou ultrapassaria a capacidade máxima de participantes.
        public event EventHandler<CapacityReachedEventArgs>? CapacityReached;

        // Compara o total de reservas com a capacidade do pacote e dispara o evento quando necessário.
        // Retorna true se o pacote estiver lotado.
        public bool VerificarCapacidade(PacoteTuristico pacote, int totalReservas)
        {
            if (totalReservas < pacote.CapacidadeMaxima)
            {
                return false;
            }

            OnCapacityReached(new CapacityReachedEventArgs(
                pacote.Id,
                pacote.Titulo,
                pacote.CapacidadeMaxima,
                totalReservas));

            return true;
        }

        protected virtual void OnCapacityReached(CapacityReachedEventArgs e)
        {
            // Invocação segura, se não houver manipuladores inscritos, nada acontece.
            CapacityReached?.Invoke(this, e);
        }
    }
}
