namespace Farmacia.Application.DTOs;

public class ConsultaMedicaDto
{
    public int PacienteId { get; set; }
    public int? Edad { get; set; }
    public string? PresionArterial { get; set; }
    public decimal? Temperatura { get; set; }
    public decimal? Peso { get; set; }
    public int? Altura { get; set; }
    public string? Diagnostico { get; set; }
    public List<MedicamentoDto>? Medicamentos { get; set; }
}

public class MedicamentoDto
{
    public string Nombre { get; set; } = string.Empty;
    public string? Dosis { get; set; }
    public string? Periocidad { get; set; }
}
