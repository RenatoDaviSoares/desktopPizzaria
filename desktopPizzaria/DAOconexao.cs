using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace desktopPizzaria
{   
    // Começo DAO conexão
    internal class DAOconexao
    {
        // Centralizar de acordo com as credenciais do banco de dados
        private readonly string conexaoString = "server=localhost;database=pizzaria_shu;uid=root;pwd=;";

        // cria e retorna um objeto de conexão para ser usado

        public MySqlConnection ObterConexao()
        {
            return new MySqlConnection(conexaoString);
        }
    }// Fim do DAO conexão 
}//fim do projeto
