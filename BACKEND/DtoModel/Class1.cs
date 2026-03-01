namespace DtoModel
{
    public class PezDto
    {
        public int Id { get; set; }
        public string Especie { get; set; } = null!;
        public string NombreComun { get; set; } = null!;
        public string Color { get; set; } = null!;
        public int EdadMeses { get; set; }
        public string PeceraAsignada { get; set; } = null!;
        public string NombreCategoria { get; set; } = null!;
    }
}