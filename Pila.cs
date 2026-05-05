using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculadora
{
    class Pila

    {

        private Nodo cima = null;



        public void Push(double valor)

        {

            Nodo nuevo = new Nodo();

            nuevo.Valor = valor;

            nuevo.Siguiente = cima;

            cima = nuevo;

        }



        public double Pop()

        {

            if (cima == null)

            {

                Console.WriteLine("Pila vacía");

                return 0;

            }



            double valor = cima.Valor;

            cima = cima.Siguiente;

            return valor;

        }



        public int Count()

        {

            int contador = 0;

            Nodo actual = cima;

            while (actual != null)

            {

                contador++;

                actual = actual.Siguiente;

            }

            return contador;

        }



        public double Peek()

        {

            if (cima != null)

                return cima.Valor;



            return 0;

        }

    }

}
