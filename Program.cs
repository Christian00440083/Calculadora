// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
// crear una calculadora post fija
//debe pedirse al usuario que ingrese un numero o un signo de operacion: +, -, *, /
//si es un numero se agrega a la pila
//si es una operacion, se quitan los 2 ultimo numneros de la pila,
//se les opera y el resultado se devuelve a la pila. Ese resultado se mostrara en pantalla
using System;
using Calculadora;



class Nodo

{

    public double Valor;

    public Nodo Siguiente;

}

class Program

{
    Pila l = new Pila();

    static void Main()

    {

        Pila pila = new Pila();

        string entrada;



        Console.WriteLine("Calculadora Postfija");



        while (true)

        {

            Console.Write(">> ");

            entrada = Console.ReadLine();



            if (entrada == "salir")

                break;



            double numero;



            // Intentar convertir manualmente

            if (double.TryParse(entrada, out numero))

            {

                pila.Push(numero);

            }

            else

            {

                if (pila.Count() < 2)

                {

                    Console.WriteLine("Faltan datos");

                    continue;

                }



                double b = pila.Pop();

                double a = pila.Pop();

                double resultado = 0;



                if (entrada == "+") resultado = a + b;

                else if (entrada == "-") resultado = a - b;

                else if (entrada == "*") resultado = a * b;

                else if (entrada == "/")

                {

                    if (b == 0)

                    {

                        Console.WriteLine("Error división");

                        pila.Push(a);

                        pila.Push(b);

                        continue;

                    }

                    resultado = a / b;

                }

                else

                {

                    Console.WriteLine("Operador inválido");

                    pila.Push(a);

                    pila.Push(b);

                    continue;

                }



                pila.Push(resultado);

                Console.WriteLine("Resultado: " + resultado);

            }

        }



        Console.WriteLine("Final: " + pila.Peek());

    }

}