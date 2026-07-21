using desktopPizzaria;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RED
{
    internal class DAOevento
    {
        private DAOconexao Conexao = new DAOconexao();

        public DAOevento() { }

        // Retorna uma tabela cheia de dados para o DataGridView ler na tela principal
        public DataTable ListarOrcamentosPendentes()
        {
            using (MySqlConnection conexao = Conexao.ObterConexao())
            {
                string sql = "SELECT codigo, nome_evento, data_evento, quantidade_de_pessoas, valor_estimado FROM evento WHERE status_reserva = 'pendente'";

                // O DataAdapter funciona como o caminhão que busca todas as linhas sem precisar de loops 'for'
                using (MySqlDataAdapter adaptador = new MySqlDataAdapter(sql, conexao))
                {
                    DataTable tabelaDados = new DataTable();
                    try
                    {
                        adaptador.Fill(tabelaDados);
                        return tabelaDados;
                    }
                    catch (Exception erro)
                    {
                        throw new Exception($"Erro ao listar orçamentos: {erro.Message}");
                    }
                }
            }
        }//fim do listar orçamentos pendentes
    }//fim da DAO
}//fim do projeto
