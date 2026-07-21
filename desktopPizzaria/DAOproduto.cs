using desktopPizzaria;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System;

namespace desktopPizzaria
{
    internal class DAOproduto
    {
        private DAOconexao Conexao = new DAOconexao();

        public DAOproduto() { }

        public void CadastrarProduto(string nome, string descricao, decimal preco, string categoria, int administradorCodigo)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                string sql = "INSERT INTO produto (nome, descricao, preco, categoria, administrador_codigo) VALUES (@nome, @descricao, @preco, @categoria, @administradorCodigo)";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@descricao", descricao);
                    comando.Parameters.AddWithValue("@preco", preco);
                    comando.Parameters.AddWithValue("@categoria", categoria);
                    comando.Parameters.AddWithValue("@administradorCodigo", administradorCodigo);

                    try
                    {
                        conexao.Open();
                        comando.ExecuteNonQuery();
                    }
                    catch (Exception erro)
                    {
                        throw new Exception($"Erro ao cadastrar produto: {erro.Message}");
                    }
                }
            }//fim da conexão
        }//fim do cadastrar produto
    }//fim da DAO
}//fim do projeto