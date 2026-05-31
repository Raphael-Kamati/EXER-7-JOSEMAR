using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXER_7_JOSEMAR
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero = -2;
            int contador = 0;
            int soma = 0;

            while (numero != -1)
            {
                Console.WriteLine("Digite um número (-1 para sair): ");
                numero = int.Parse(Console.ReadLine());
                if (numero != -1)
                {
                    Console.WriteLine($"Você digitou: {numero}");
                    contador++;
                    soma += numero;
                }
            }
            Console.WriteLine("Programa encerrado.");
            Console.WriteLine($"Soma total: {soma}");

            if (contador > 0)
            {

                Console.WriteLine($"Média: {(double)soma / contador}");
            }
            else
            {
                Console.WriteLine("Numero certo!");

            }
        }
    }
}
