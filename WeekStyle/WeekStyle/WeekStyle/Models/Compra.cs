namespace WeekStyle.Models
{
    public class Compra
    {
            public int Id { get; set; }
            public int UsuarioId { get; set; }
            public DateTime Data { get; set; }
            public decimal Total { get; set; }
    }
}
