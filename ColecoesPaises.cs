using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ELP4PAISESS
{
    internal class ColecoesPaises : Coleções<Paises>
    {
        public Paises BuscarPorSigla(String sigla)
        {
            foreach (var opais in alista)

            {
                if (opais.Sigla.Equals(sigla, StringComparison.OrdinalIgnoreCase))
                {
                    return opais;
                }
                
        
            }
            return null;
        }


            public  override void Imprimir ()
            {
                foreach (var item in alista)
                {

                Console.WriteLine($"País: {item.Pais}");
                Console.WriteLine($"Sigla: {item.Sigla}");
                Console.WriteLine($"DDI: {item.Ddi}");  
                Console.WriteLine($"Moeda: {item.Moeda}");
            }
        }

        public override void Inserir(Paises obj)
        {
            alista.Add(obj);
        }
    }
}
