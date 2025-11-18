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
             // base.Salvar(obj);
             return aDaoPaises.Salvar(obj);
            
        }   

        public override string Excluir(object obj)    
        {
            return aDaoPaises.Excluir(obj);
        }

        public override object CarregaObj(int chave)
        {
            return base.CarregaObj(chave);
        }

    }
}
