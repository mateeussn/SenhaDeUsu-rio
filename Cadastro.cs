using Cdastro;
using System;
using System.Collections.Concurrent;

namespace Curso
{
    class Program
    {
        static void Main(string[] Args)
        {
            User U = new User();

            Console.WriteLine("CADASTRO DE USUÁRIO");
            Console.WriteLine("-----------------------");

            Console.Write("Digite o seu nome completo: ");
            U.Name = Console.ReadLine();

                Console.WriteLine();

            Console.Write("Digite o seu CPF: ");
            U.CPF = Console.ReadLine();

                Console.WriteLine();

            Console.Write("Digite o nome de usuário: ");
            U.NameUser = Console.ReadLine();

                Console.WriteLine();

            Console.Write("Digite a sua senha: ");
            U.Password = Console.ReadLine();

            Console.WriteLine();

            Console.WriteLine(U);

            Console.WriteLine();

            Console.Write("Usuário: ");
            string N = Console.ReadLine();

            Console.Write("Password: ");
            string P = Console.ReadLine();

            if (N != U.NameUser ||  P != U.Password)
            {
                Console.WriteLine("Usuário ou senha incorretos!");

                for (int i = 3; i > 0; i--)
                {
                    Console.WriteLine("Restam " + i + " tentativas");
                    Console.WriteLine();

                    Console.Write("Usuário: ");
                    N = Console.ReadLine();

                    Console.Write("Password: ");
                    P = Console.ReadLine();

                    if (i == 0)
                    {
                        Console.WriteLine("Acesso bloqueado!");
                    }
                    else
                    {
                        Console.WriteLine("Acesso concedido! ");
                    }
                }
            }
        }
    }
}
