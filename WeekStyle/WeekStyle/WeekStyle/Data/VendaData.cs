using Microsoft.Data.SqlClient;

namespace WeekStyle.Data
{
    public class VendaData
    {
        private readonly SqlConnection _con;

        public VendaData(SqlConnection con)
        {
            _con = con;
        }

        public List<VendaView> ListarVendas()
        {
            List<VendaView> lista = new();

            _con.Open();

            SqlCommand cmd = new SqlCommand(@"
                SELECT c.id, p.nome, p.valor
                FROM compra c
                INNER JOIN produto p ON c.produtoId = p.id
                ORDER BY c.id DESC", _con);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new VendaView
                {
                    Id = (int)dr["id"],
                    Produto = dr["nome"].ToString(),
                    Preco = (decimal)dr["valor"]
                });
            }

            _con.Close();
            return lista;
        }
    }

    public class VendaView
    {
        public int Id { get; set; }
        public string Produto { get; set; }
        public decimal Preco { get; set; }
    }
}
