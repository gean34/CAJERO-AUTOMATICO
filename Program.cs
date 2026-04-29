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

            opcion = int.Parse(Console.ReadLine());

            if (opcion == 1)
            {
                Console.WriteLine("Saldo actual: " + saldo);
            }
            else if (opcion == 2)
            {
                Console.Write("Monto a depositar: ");
                double deposito = double.Parse(Console.ReadLine());
                saldo += deposito;
            }
            else if (opcion == 3)
            {
                Console.Write("Monto a retirar: ");
                double retiro = double.Parse(Console.ReadLine());
                saldo -= retiro;
            }

        } while (opcion != 4);
    }
}