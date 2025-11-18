using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELP4PAISESS
{
    internal class Coleções<T>
    {
        protected List<T> alista;
        public Coleções()
        {
            alista = new List<T>();
        }
        public virtual void Inserir(T item)
        {
            alista.Add(item);
        }
        public virtual bool Remover(T item)
        {
            return alista.Remove(item);
        }

        public virtual int Buscar(T item)
        {
            return alista.IndexOf(item);
        }
        public virtual T Acessar(int ind)
        {
            if (ind >= 0 && ind < alista.Count)
            {
                return alista[ind];
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(ind), "Index is out of range.");
            }
        }


        public virtual void Atualizar(int ind, T item)
        {
            if (ind >= 0 && ind < alista.Count)
            {
                alista[ind] = item;
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(ind), "Index is out of range.");
            }
        }
        public virtual int Tamanho()
        {
            return alista.Count;
        }
        public virtual void Imprimir()
        {
            foreach (var item in alista)
            {
                Console.WriteLine(item.ToString());
            }
        }

        public virtual void Ordenar()
        {
            alista.Sort();

        }

        
    }
}
