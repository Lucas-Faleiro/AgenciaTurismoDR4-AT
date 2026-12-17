using AgenciaDeTurismo.Data;
using AgenciaDeTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaDeTurismo.Services
{
    public class ReservaService : IReservaService
    {
        private readonly AgenciaDeTurismoContext _context;

        public ReservaService(AgenciaDeTurismoContext context) => _context = context;

        public async Task<string?> ValidarAsync(Reserva reserva)
        {
            var pacote = await _context.PacotesTuristicos.FindAsync(reserva.PacoteTuristicoId);
            if (pacote == null)
            {
                return "Pacote não encontrado.";
            }

            if (pacote.DataInicio <= DateTime.Today)
            {
                return "Este pacote já partiu e não aceita reservas.";
            }

            if (await _context.Reservas.AnyAsync(r => r.Id != reserva.Id && r.ClienteId == reserva.ClienteId && r.PacoteTuristicoId == reserva.PacoteTuristicoId))
            {
                return "Este cliente já possui uma reserva neste pacote.";
            }

            var ocupadas = await _context.Reservas.CountAsync(r => r.Id != reserva.Id && r.PacoteTuristicoId == reserva.PacoteTuristicoId);
            if (ocupadas >= pacote.CapacidadeMaxima)
            {
                reserva.CapacityReached += RegistrarLotacao;
                reserva.VerificarOcupacao(ocupadas, pacote.CapacidadeMaxima);
                return "Não há vagas disponíveis neste pacote.";
            }

            return null;
        }

        public async Task VerificarLotacaoAsync(Reserva reserva)
        {
            var pacote = await _context.PacotesTuristicos.FindAsync(reserva.PacoteTuristicoId);
            if (pacote == null)
            {
                return;
            }

            var ocupadas = await _context.Reservas.CountAsync(r => r.PacoteTuristicoId == reserva.PacoteTuristicoId);

            reserva.CapacityReached += RegistrarLotacao;
            reserva.VerificarOcupacao(ocupadas, pacote.CapacidadeMaxima);
        }

        private static void RegistrarLotacao(int pacoteTuristicoId, int ocupadas, int capacidade)
        {
            var log = LogService.LogsHandler();
            log($"Pacote {pacoteTuristicoId} atingiu a capacidade: {ocupadas}/{capacidade}");
        }
    }
}
