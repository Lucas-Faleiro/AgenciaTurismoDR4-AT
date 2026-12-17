namespace AgenciaDeTurismo.Models
{
    public class CidadeDestino
    {
        public int Id { get; set; }
        public int PaisId { get; set; }
        public PaisDestino? PaisDestino { get; set; }
        public string Nome { get; set; } = string.Empty;
    }
}
