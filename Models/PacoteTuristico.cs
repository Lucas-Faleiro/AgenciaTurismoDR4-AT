using System.ComponentModel.DataAnnotations;

namespace AgenciaDeTurismo.Models
{
    public class PacoteTuristico
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O título deve ter entre 3 e 100 caracteres")]
        public string Titulo { get; set; } = string.Empty;
        [DataType(DataType.Date)]
        public DateTime DataInicio { get; set; }
        public int CapacidadeMaxima { get; set; }
        public decimal Preco { get; set; }
        public List<CidadeDestino> CidadesDestino { get; set; } = new();
        public List<Reserva> Reservas { get; set; } = new();
    }
}
