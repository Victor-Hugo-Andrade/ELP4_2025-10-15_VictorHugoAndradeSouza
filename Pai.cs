using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELP4PAISESS
{
    internal class Pai
    {
        protected int _codigo;
        protected DateTime datcad;
        protected DateTime datalt;

        public Pai()
        {
            _codigo = 0;
            datcad = DateTime.Now;
            datalt = DateTime.Now;
        }

        public Pai(int codigo, DateTime datcad, DateTime datalt)
        {
            this._codigo = codigo;
            this.datcad = datcad;
            this.datalt = datalt;
        }

        public Pai(int codigo, DateTime datcad)
        {
            this._codigo = codigo;
            this.datcad = datcad;
            this.datalt = DateTime.Now;
        }

        public int codigo
        {
            get => _codigo;
            set => _codigo = value;
        }

        public DateTime Datcad
        {
            get => datcad;
            set => datcad = value;
        }
        public DateTime Datalt
        {
            get => datalt;
            set => datalt = value;
        }

       
    }
}
