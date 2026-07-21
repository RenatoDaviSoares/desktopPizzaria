using desktopPizzaria;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System;

namespace desktopPizzaria
{
    internal class DAOadministrador
    {
        // Instancia a classe de conexão centralizada
        private DAOconexao Conexao = new DAOconexao();

        // Começo do construtor
        public DAOadministrador() { }

        public void CadastrarAdministrador(string nome, string email, string senha)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                // SQL parametrizado para segurança total
                string sql = "INSERT INTO administrador (nome, email, senha) VALUES (@nome, @email, @senha)";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@email", email);
                    comando.Parameters.AddWithValue("@senha", senha);

                    try
                    {
                        conexao.Open();
                        comando.ExecuteNonQuery();
                    }
                    catch (Exception erro)
                    {
                        throw new Exception($"Erro ao cadastrar administrador: {erro.Message}");
                    }
                }
            }
        }//fim do cadastrar administrador

        public bool ValidarLogin(string email, string senha)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                // O banco de dados faz a contagem. Não precisa de laço 'for' ou vetores.
                string sql = "SELECT COUNT(*) FROM administrador WHERE email = @email AND senha = @senha";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@email", email);
                    comando.Parameters.AddWithValue("@senha", senha);

                    try
                    {
                        conexao.Open();
                        int resultado = Convert.ToInt32(comando.ExecuteScalar());

                        // Retorna true se encontrou o usuário, ou false se as credenciais estão erradas
                        return resultado > 0;
                    }
                    catch (Exception erro)
                    {
                        throw new Exception($"Erro na validação de acesso: {erro.Message}");
                    }
                }
            }
        }//fim do validar login

        public void AtualizarSenha(int codigo, string novaSenha)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                string sql = "UPDATE administrador SET senha = @novaSenha WHERE codigo = @codigo";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@novaSenha", novaSenha);
                    comando.Parameters.AddWithValue("@codigo", codigo);

                    try
                    {
                        conexao.Open();
                        comando.ExecuteNonQuery();
                    }
                    catch (Exception erro)
                    {
                        throw new Exception($"Erro ao atualizar senha: {erro.Message}");
                    }
                }
            }
        }//fim do atualizar senha 

        public void ExcluirAdministrador(int codigo)
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                string sql = "DELETE FROM administrador WHERE codigo = @codigo";

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@codigo", codigo);

                    try
                    {
                        conexao.Open();
                        comando.ExecuteNonQuery();
                    }
                    catch (Exception erro)
                    {
                        throw new Exception($"Erro ao excluir administrador: {erro.Message}");
                    }
                }
            }
        }//fim do excluir administrador
    }//fim da classe
}//fim do projeto