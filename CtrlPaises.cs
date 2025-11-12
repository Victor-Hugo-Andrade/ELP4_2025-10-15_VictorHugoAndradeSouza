using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELP4PAISESS
{
    internal class CtrlPaises:Controller 
    {
        ColecoesPaises aColPaises; 
        DaoPaises aDaoPaises;

        public CtrlPaises()
        {
            aColPaises = new ColecoesPaises();
            aDaoPaises = new DaoPaises();
        }

        public override string Salvar(object obj)
        {
            return aDaoPaises.Salvar(obj);
        }
    }
}
