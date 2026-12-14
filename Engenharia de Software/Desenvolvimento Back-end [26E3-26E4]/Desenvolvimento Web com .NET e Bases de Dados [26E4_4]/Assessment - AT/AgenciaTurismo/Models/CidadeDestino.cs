namespace AgenciaTurismo.Models
{
    // Exercício 10 - Cidade de destino
    // N:1 com PaisDestino (chave estrangeira PaisDestinoId) e N:N com PacoteTuristico.
    public class CidadeDestino
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public int PaisDestinoId { get; set; }

        public PaisDestino PaisDestino { get; set; } = null!;

        // Lado inverso do relacionamento muitos-para-muitos, uma cidade pode fazer parte de vários pacotes.
        public List<PacoteTuristico> Pacotes { get; set; } = new();
    }
}
