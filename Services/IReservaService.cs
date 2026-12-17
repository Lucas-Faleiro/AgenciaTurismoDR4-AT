using AgenciaDeTurismo.Models;

namespace AgenciaDeTurismo.Services
{
    public interface IReservaService
    {
        Task<string?> ValidarAsync(Reserva reserva);
        Task VerificarLotacaoAsync(Reserva reserva);
    }
}
