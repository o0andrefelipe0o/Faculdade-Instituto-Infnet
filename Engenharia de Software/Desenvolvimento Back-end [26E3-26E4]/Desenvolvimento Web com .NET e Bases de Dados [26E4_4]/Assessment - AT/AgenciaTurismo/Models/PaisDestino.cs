namespace AgenciaTurismo.Models
{
    // Exercício 10 - País de destino. Relacionamento 1:N com CidadeDestino (um país possui várias cidades de destino).
    public class PaisDestino
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string CodigoIso { get; set; } = string.Empty;

        public List<CidadeDestino> Cidades { get; set; } = new();
    }
}
