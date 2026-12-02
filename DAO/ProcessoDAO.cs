using AppWebIuri.Configs;
using AppWebIuri.Model;
using MySql.Data.MySqlClient;

namespace AppWebIuri.DAO
{
    public class ProcessoDAO
    {
        private readonly Conexao _conexao;
        public ProcessoDAO(Conexao conexao)
        {
            _conexao = conexao;
        }
        public List<Processo> Listar()
        {
            var lista = new List<Processo>();

            using var conn = _conexao.GetConnection();
            using var comando = _conexao.CreateCommand("SELECT * FROM processos;", conn);
            using var leitor = (MySqlDataReader)comando.ExecuteReader();

            while (leitor.Read())
            {
                lista.Add(MapearProcesso(leitor));
            }
            return lista;
        }
        private static Processo MapearProcesso(MySqlDataReader leitor)
        {
            return new Processo
            {
                Id = leitor.GetInt32("id_pro"),
                Numero = DAOHelper.GetString(leitor, "numero_pro"),
                Data = DAOHelper.GetDateTime(leitor, "data_pro"),
                Interessado = DAOHelper.GetString(leitor, "interessado_pro"),
                Assunto = DAOHelper.GetString(leitor, "assunto_pro"),
                Descricao = DAOHelper.GetString(leitor, "descricao_pro"),
                Situacao = DAOHelper.GetString(leitor, "situacao_pro")
            };
        }
    }
}