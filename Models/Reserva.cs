using System.ComponentModel.DataAnnotations;

namespace AgenciaDeTurismo.Models
{
    public delegate void CapacityReachedEventHandler(int pacoteTuristicoId, int ocupadas, int capacidade);
    public class Reserva
    {
        public int Id { get; set; }

        [Display(Name = "Titular")]
        [Required(ErrorMessage = "O nome do titular é obrigatório.")]
        [MinLength(3, ErrorMessage = "O nome do titular deve ter pelo menos 3 caracteres.")]
        public string NomeTitular { get; set; } = string.Empty;

        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        [Display(Name = "Pacote")]
        public int PacoteTuristicoId { get; set; }
        public PacoteTuristico? PacoteTuristico { get; set; }

        [Display(Name = "Data da reserva")]
        public DateTime DataReserva { get; set; }

        [Display(Name = "Excluída em")]
        public DateTime? DeletedAt { get; set; }

        public event CapacityReachedEventHandler? CapacityReached;

        public void VerificarOcupacao(int vagasOcupadas, int capacidade)
        {
            if (vagasOcupadas >= capacidade)
            {
                CapacityReached?.Invoke(PacoteTuristicoId, vagasOcupadas, capacidade);
            }
        }

    }
}
