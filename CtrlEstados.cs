using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELP4PAISESS
{
    internal class CtrlEstados : Controller
    {
        ColecoesEstados aColEstados;
        DaoEstados aDaoEstados;

        public CtrlEstados()
        {
            aColEstados = new ColecoesEstados();
            aDaoEstados = new DaoEstados();
        }

        public override string Salvar(object obj)
        {
            return null;
            // base.Salvar(obj);
            return aDaoEstados.Salvar(obj);

        }

        public override string Excluir(object obj)
        {
            return null;
            //    return aDaoEstados.Excluir(obj);
        }

        public override object CarregaObj(int chave)
        {
            return base.CarregaObj(chave);
        }
    }
}
