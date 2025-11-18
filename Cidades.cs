using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELP4PAISESS
{
    internal class Cidades
    {
        protected string cidade;
        protected string ddd;
        protected Estados oEstado;
        public Cidades() : base()
        {
            cidade = string.Empty;
            ddd = string.Empty;
            oEstado = null;
        }

        public Cidades(int codigo, DateTime datcad, DateTime datalt, string cidade, string ddd, Estados oEstado)
        {
            this.cidade = cidade;
            this.ddd = ddd;
            this.oEstado = oEstado;
        }

        public string Cidade
        {
            get => cidade;
            set => cidade = value;
        }

        public string Ddd
        {
            get => ddd;
            set => ddd = value;
        }

        public Estados OEstado
        {
            get => oEstado;
            set => oEstado = value;
        }

    }
}
