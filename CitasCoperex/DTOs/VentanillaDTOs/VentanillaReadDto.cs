using CitasCoperex.DTOs.HorarioVentanillaDTOs;
using CitasCoperex.DTOs.VendedorDTOs;

namespace CitasCoperex.DTOs.VentanillaDTOs
{
    public class VentanillaReadDto
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public bool? Estado { get; set; }
        public int? IdVendedor { get; set; }
        public List<HorarioVentanillaReadDto> HorarioVentanillas { get; set; } = new List<HorarioVentanillaReadDto>();
        public VendedorReadDto? Vendedor { get; set; }
    }
}
