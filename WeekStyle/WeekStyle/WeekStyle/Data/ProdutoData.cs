using WeekStyle.Models;
using Microsoft.Data.SqlClient;
using WeekStyle.Models;

namespace WeekStyle.Data
{
   
    public class ProdutoData
    {
        private readonly SqlConnection _con;

        public ProdutoData(SqlConnection con)
        {
            _con = con;
        }

        public List<Produto> Listar()
        {
            List<Produto> lista = new();

            _con.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM produto", _con);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Produto
                {
                    Id = (int)dr["id"],
                    Nome = dr["nome"].ToString(),
                    Preco = (decimal)dr["valor"]
                });
            }

            _con.Close();
            return lista;
        }

        public void Inserir(Produto p)
        {
            _con.Open();
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO produto (nome, valor) VALUES (@nome, @valor)", _con);

            cmd.Parameters.AddWithValue("@nome", p.Nome);
            cmd.Parameters.AddWithValue("@valor", p.Preco);

            cmd.ExecuteNonQuery();
            _con.Close();
        }
    }
}


