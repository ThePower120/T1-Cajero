double saldo = 0;
int opcion;
do
{
    Console.WriteLine("\n--- MENÚ ---");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Depositar dinero");
                Console.WriteLine("3. Retirar dinero");
                Console.WriteLine("4. Salir");
                Console.Write("Elige una opción: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                   case 1:
                     Console.WriteLine($"Saldo actual: {saldo}");
                     break;case 2:
                    Console.Write("Ingrese monto: ");
                    double deposito;

                     if (double.TryParse(Console.ReadLine(), out deposito))
                     {
                    saldo += deposito;
                         Console.WriteLine("Depósito realizado");
                             }
                        else
                             {
                          Console.WriteLine("Entrada inválida");
                            }
                            break;
                    case 3:
                                Console.Write("Ingrese monto: ");
                             double retiro = double.Parse(Console.ReadLine());

                            if (retiro <= saldo)
                             {
                             saldo -= retiro;
                          Console.WriteLine("Retiro realizado");
                        }
                            else
                         {
                             Console.WriteLine("Fondos insuficientes");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Saliendo...");
                        break;
}
 } while (opcion != 4);
 