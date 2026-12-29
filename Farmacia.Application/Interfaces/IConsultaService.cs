using Farmacia.Application.DTOs;

namespace Farmacia.Application.Interfaces;

public interface IConsultaService
{
    Task<bool> CrearConsultaCompletaAsync(ConsultaMedicaDto consultaDto, int doctorId);
}