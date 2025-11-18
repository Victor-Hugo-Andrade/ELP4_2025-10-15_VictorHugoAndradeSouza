using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELP4PAISESS
{
    internal class DAO
    {
        protected SqlConnection cnn;
        public DAO()
        {
            cnn= Banco.Abrir();
        }

        public virtual string Excluir(object obj)
        {


            
            return "";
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

            using (SqlCommand cmd = new SqlCommand(msql, cnn ))
            {
                cmd.Parameters.AddWithValue("@PAIS", oPais.Pais);
                cmd.Parameters.AddWithValue("@SIGLA", oPais.Sigla);
                cmd.Parameters.AddWithValue("@DDI", oPais.Ddi);
                cmd.Parameters.AddWithValue("@MOEDA", oPais.Moeda);
                cmd.Parameters.AddWithValue("@CODIGO", oPais.codigo);
                cmd.ExecuteNonQuery();

                cmd.CommandText = "SELECT @@IDENTITY";
                mOk = cmd.ExecuteScalar().ToString();

            }
            return mOk;
        }

        public virtual string Alterar(object obj)
        {
            return "";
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
