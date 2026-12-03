namespace Eva1_Ramos_David.Models
{
    public class Marca
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Pais { get; set; } = string.Empty;

        public override string ToString() => Nombre;
    }
}
