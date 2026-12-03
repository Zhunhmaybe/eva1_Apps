namespace Eva1_Ramos_David.Models
{
    public class Carro
    {
        public int Id { get; set; }
        public string Modelo { get; set; } = string.Empty;
        public int Anio { get; set; }
        public string Color { get; set; } = string.Empty;
        public double Precio { get; set; }
        public int IdMarca { get; set; }
    }
}
