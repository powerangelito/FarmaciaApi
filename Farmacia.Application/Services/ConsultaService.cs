using Farmacia.Infrastructure.Models;
using Farmacia.Application.Interfaces;
using Farmacia.Application.DTOs;

namespace Farmacia.Application.Services;

public class ConsultaService : IConsultaService
{
    private readonly FarmaciaContext _context;

    public ConsultaService(FarmaciaContext context)
    {
        _context = context;
    }

    public async Task<bool> CrearConsultaCompletaAsync(ConsultaMedicaDto dto, int doctorId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // 1. Crear la entidad de la Consulta (Mapeo)
            var nuevaConsulta = new Consulta
            {
                Pacienteid = dto.PacienteId,
                Doctorid = doctorId,
                Edad = dto.Edad,
                Presionarterial = dto.PresionArterial,
                Temperatura = dto.Temperatura,
                Peso = dto.Peso,
                Altura = dto.Altura,
                Diagnostico = dto.Diagnostico,
                Fechaconsulta = DateTime.UtcNow
            };

            _context.Consultas.Add(nuevaConsulta);
            await _context.SaveChangesAsync(); // Guardamos para obtener el ID

            // 2. Crear las Prescripciones (Medicamentos)
            if (dto.Medicamentos != null && dto.Medicamentos.Any())
            {
                var prescripciones = dto.Medicamentos.Select(m => new Prescripcione
                {
                    Consultaid = nuevaConsulta.Consultaid,
                    Medicamento = m.Nombre,
                    Dosis = m.Dosis,
                    Periocidad = m.Periocidad
                }).ToList();

                _context.Prescripciones.AddRange(prescripciones);
                await _context.SaveChangesAsync();
            }

            await transaction.CommitAsync();
            return true;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            return false;
        }
    }
}