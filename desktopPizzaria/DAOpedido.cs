using desktopPizzaria;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace desktopPizzaria
{
    internal class DAOpedido
    {
        private DAOconexao Conexao = new DAOconexao();

        public DAOpedido() { }

        public void CriarPedido(decimal valorTotal, int clienteCodigo)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                
                string sql = "INSERT INTO pedido (data_hora, statuss, valor_total, cliente_codigo) VALUES (NOW(), 'pendente', @valorTotal, @clienteCodigo)";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@valorTotal", valorTotal);
                    comando.Parameters.AddWithValue("@clienteCodigo", clienteCodigo);

                    try
                    {
                        conexao.Open();
                        comando.ExecuteNonQuery();
                    }
                    catch (Exception erro)
                    {
                        throw new Exception($"Erro ao criar pedido: {erro.Message}");
                    }
                }
            }
        }//fim do criar pedido
    }//fim da DAO 
}//fim do projeto
