namespace AgenciaTurismo.Models
{
    // Exercício 4 - Dados enviados junto com o evento CapacityReached.
    public class CapacityReachedEventArgs : EventArgs
    {
        public int PacoteId { get; }

        public string TituloPacote { get; }

        public int CapacidadeMaxima { get; }

        public int TotalReservas { get; }

        // Verdadeiro quando a tentativa de reserva ultrapassaria a capacidade (reserva bloqueada).
        public bool CapacidadeUltrapassada => TotalReservas > CapacidadeMaxima;

        public CapacityReachedEventArgs(int pacoteId, string tituloPacote, int capacidadeMaxima, int totalReservas)
        {
            PacoteId = pacoteId;
            TituloPacote = tituloPacote;
            CapacidadeMaxima = capacidadeMaxima;
            TotalReservas = totalReservas;
        }
    }
}
