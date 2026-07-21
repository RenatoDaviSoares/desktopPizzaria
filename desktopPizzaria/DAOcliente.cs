using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using desktopPizzaria;
using MySql.Data.MySqlClient;

namespace desktopPizzaria
{
    internal class DAOcliente
    {
        private DAOconexao Conexao = new DAOconexao();

        public DAOcliente() { }

        public void CadastrarCliente(string nome, string email, string telefone, string endereco, string login)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                string sql = "INSERT INTO cliente (nome, email, telefone, endereco, login) VALUES (@nome, @email, @telefone, @endereco, @login)";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@email", email);
                    comando.Parameters.AddWithValue("@telefone", telefone);
                    comando.Parameters.AddWithValue("@endereco", endereco);
                    comando.Parameters.AddWithValue("@login", login);

                    try
                    {
                        conexao.Open();
                        comando.ExecuteNonQuery();
                    }
                    catch (Exception erro)
                    {
                        throw new Exception($"Erro ao cadastrar cliente: {erro.Message}");
                    }
                }
            }
        }//fim do cadastrar cliente

        // Substitui o método de preencher vetor por uma busca direta via Reader
        public string BuscarEnderecoPorTelefone(string telefone)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                string sql = "SELECT endereco FROM cliente WHERE telefone = @telefone";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@telefone", telefone);

                    try
                    {
                        conexao.Open();
                        using (MySqlDataReader leitura = comando.ExecuteReader())
                        {
                            if (leitura.Read())
                            {
                                return leitura["endereco"].ToString();
                            }
                        }
                        return "Cliente não encontrado!";
                    }
                    catch (Exception erro)
                    {
                        throw new Exception($"Erro ao buscar cliente: {erro.Message}");
                    }
                }
            }
        }
    }//fim da DAO
}//fim do projeto 
