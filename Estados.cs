using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELP4PAISESS
{
    internal class Estados:Pai
    {
        protected string estado;
        protected string uf;
        public Paises oPais;
        public Estados():base()
        {
            estado = "";
            uf = string.Empty;
           
        }

        public Estados(int codigo, DateTime datcad, DateTime datalt, string estado, string uf, Paises oPais)
            : base(codigo, datcad, datalt)
        {
            this.estado = estado;
            this.uf = uf;
           
        }

        public string Estado
        {
            get => estado;
            set => estado = value;
        }

        public string Uf
        {
            get => uf;
            set => uf = value;
        }   
       
    }
}
