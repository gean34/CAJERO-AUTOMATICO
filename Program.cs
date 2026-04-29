using System;

class Program
{
    static void Main()
    {
        double saldo = 0;
        int opcion;

        do
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Consultar saldo");
            Console.WriteLine("2. Depositar dinero");
            Console.WriteLine("3. Retirar dinero");
            Console.WriteLine("4. Salir");
            Console.Write("Elige una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Entrada inválida.");
                continue;
            }

            if (opcion == 1)
            {
                Console.WriteLine("Saldo actual: " + saldo);
            }
            else if (opcion == 2)
            {
                Console.Write("Monto a depositar: ");
                if (double.TryParse(Console.ReadLine(), out double deposito) && deposito > 0)
                {
                    saldo += deposito;
                }
                else
                {
                    Console.WriteLine("Monto inválido.");
                }
            }
            else if (opcion == 3)
            {
                Console.Write("Monto a retirar: ");
                if (double.TryParse(Console.ReadLine(), out double retiro) && retiro > 0)
                {
                    if (retiro <= saldo)
                    {
                        saldo -= retiro;
                    }
                    else
                    {
                        Console.WriteLine("Fondos insuficientes.");
                    }
                }
                else
                {
                    Console.WriteLine("Monto inválido.");
                }
            }

        } while (opcion != 4);
    }
}
