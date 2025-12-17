using Microsoft.Data.SqlClient;

namespace WeekStyle.Data
{
    public class CompraData
    {
        private readonly SqlConnection _con;

        public CompraData(SqlConnection con)
        {
            _con = con;
        }

        // ✅ REGISTRAR COMPRA
        public void Inserir(int produtoId)
        {
            _con.Open();

            var cmd = new SqlCommand(
                "INSERT INTO compra (produtoId) VALUES (@produtoId)", _con);

            cmd.Parameters.AddWithValue("@produtoId", produtoId);
            cmd.ExecuteNonQuery();

            _con.Close();
        }

        // ✅ LISTAR VENDAS COM PRODUTO + PREÇO
        public List<(int id, string produto, decimal preco)> Listar()
        {
            List<(int, string, decimal)> lista = new();

            _con.Open();

            var cmd = new SqlCommand(@"
            SELECT c.id, ISNULL(p.nome,'Produto removido') AS nome, 
                   ISNULL(p.valor,0) AS valor
            FROM compra c
            LEFT JOIN produto p ON c.produtoId = p.id", _con);

            var dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add((
                    (int)dr["id"],
                    dr["nome"].ToString(),
                    (decimal)dr["valor"]
                ));
            }

            _con.Close();
            return lista;
        }

        // ✅ EXCLUIR COMPRA
        public void Excluir(int id)
        {
            _con.Open();
            var cmd = new SqlCommand("DELETE FROM compra WHERE id = @id", _con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            _con.Close();
        }
    }
}