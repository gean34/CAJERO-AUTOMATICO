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

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Saldo actual: " + saldo);
                    break;

                case 2:
                    Console.Write("Monto a depositar: ");
                    if (double.TryParse(Console.ReadLine(), out double deposito) && deposito > 0)
                    {
                        saldo += deposito;
                        Console.WriteLine("Depósito exitoso.");
                    }
                    else
                    {
                        Console.WriteLine("Monto inválido.");
                    }
                    break;

                case 3:
                    Console.Write("Monto a retirar: ");
                    if (double.TryParse(Console.ReadLine(), out double retiro) && retiro > 0)
                    {
                        if (retiro <= saldo)
                        {
                            saldo -= retiro;
                            Console.WriteLine("Retiro exitoso.");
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
                    break;

                case 4:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

        } while (opcion != 4);
    }
}

