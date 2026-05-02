 double saldo = 0;
int opcion;
            do
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Depositar dinero");
                Console.WriteLine("3. Retirar dinero");
                Console.WriteLine("4. Salir");
               Console.Write("¿Que desea hacer hoy? Elija una opcion: ");

                    if (!int.TryParse(Console.ReadLine(), out opcion))
                    {
                    Console.WriteLine("Opcion invalida");
                    continue;
                    }
                switch (opcion)
                {
                   case 1:
                        Console.WriteLine($"Su saldo actual es : {saldo}");
                        break;
                    case 2:
                         Console.Write("Ingrese el monto: ");
                        double deposito = double.Parse(Console.ReadLine());
                         saldo += deposito;
                         Console.WriteLine("Deposito exitoso");
                         break;
                   case 3:
                         Console.Write("Ingrese el monto: ");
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
                        Console.WriteLine("Gracias por su visita. Saliendo...");
                        break;
                }

            } while (opcion != 4);