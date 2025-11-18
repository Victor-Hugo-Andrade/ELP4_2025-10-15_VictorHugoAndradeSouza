using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace ELP4PAISESS
{
    internal class DaoPaises : DAO
    {

        public override string Excluir(object obj)
        {
            Paises oPais = (Paises)obj;
            string msql = "DELETE FROM PAISES WHERE CODIGO = @codigo";
            string mOk = "";

            using (SqlCommand cmd = new SqlCommand(msql, cnn))
            {
                cmd.Parameters.AddWithValue("@codigo", oPais.codigo);
                int linhasAfetadas = cmd.ExecuteNonQuery();
                mOk = linhasAfetadas.ToString();
            }

            return mOk;
        }

        public virtual string Salvar(object obj)
        {
            Paises oPais = (Paises)obj;
            string msql = "", mOk = "";
            if (oPais.codigo == 0)
            {
                msql = "INSERT INTO PAISES (PAIS,SIGLA,DDI,MOEDA) VALUES ('" + oPais.Pais + "','" + oPais.Sigla + "','" + oPais.Ddi + "','" + oPais.Moeda + "')";
            }
            else
                msql = "UPDATE PAISES SET PAIS='" + oPais.Pais + "', SIGLA='" + oPais.Sigla + "', DDI='" + oPais.Ddi + "', MOEDA='" + oPais.Moeda + "' WHERE CODIGO=" + oPais.codigo;

            using (SqlCommand cmd = new SqlCommand(msql, cnn))
            {
                cmd.Parameters.AddWithValue("@PAIS", oPais.Pais);
                cmd.Parameters.AddWithValue("@SIGLA", oPais.Sigla);
                cmd.Parameters.AddWithValue("@DDI", oPais.Ddi);
                cmd.Parameters.AddWithValue("@MOEDA", oPais.Moeda);
                cmd.Parameters.AddWithValue("@datcad", oPais.Datcad);
                cmd.Parameters.AddWithValue("@codigo", oPais.codigo);
                cmd.ExecuteNonQuery();

                cmd.CommandText = "SELECT @@IDENTITY";
                mOk = cmd.ExecuteScalar().ToString();

            }
            return mOk;

        }

        public override string Alterar(object obj)
        {
            Paises oPais = (Paises)obj;
            string msql = "UPDATE PAISES SET PAIS = @PAIS, SIGLA = @SIGLA, DDI = @DDI, MOEDA = @MOEDA, DATCAD = @datcad WHERE CODIGO = @codigo";
            string mOk = "";

            using (SqlCommand cmd = new SqlCommand(msql, cnn))
            {
                cmd.Parameters.AddWithValue("@PAIS", oPais.Pais);
                cmd.Parameters.AddWithValue("@SIGLA", oPais.Sigla);
                cmd.Parameters.AddWithValue("@DDI", oPais.Ddi);
                cmd.Parameters.AddWithValue("@MOEDA", oPais.Moeda);
                cmd.Parameters.AddWithValue("@datcad", oPais.Datcad);
                cmd.Parameters.AddWithValue("@codigo", oPais.codigo);

                int linhasAfetadas = cmd.ExecuteNonQuery();
                mOk = linhasAfetadas.ToString();
            }

            return mOk;
        }
        public virtual List<object> Listar()
        {
            return null;
        }
        public virtual Object CarregaObj(int chave)
        {
            return null;
        }

        public virtual List<object> Pesquisar(string chave)
        {
            return null;
        }
    }
}
