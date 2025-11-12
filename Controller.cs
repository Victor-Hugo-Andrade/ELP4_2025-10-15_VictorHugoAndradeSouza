using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELP4PAISESS
{
    internal class Controller
    {

        
        public Controller()
        {

        }

        public virtual void Excluir(object obj)
        {

        }

        public virtual string Salvar(object obj)
        {
            return null;
        }

        public virtual List<object> Listar()
        {
            return new List<object>();
        }
        public virtual Object CarregaObj(int chave)
        {
            return null;
        }

        public virtual List<object> Pesquisar(string chave)
        {
            return new List<object>();
        }
    }
}
