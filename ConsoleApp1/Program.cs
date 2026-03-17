int contadorcodigo = 1;

Entrega e = new Entrega();
e.Codigo = contadorcodigo++;

Console.WriteLine.Write("Remetente: ");
e.Remetente = Console.ReadLine();

Console.WriteLine("peso (gramas):");
e.Peso = double.Parse( Console.ReadLine ());

Console.WriteLine("Distancia (km): ");
e.Distancia =
double.Parse(Console.ReadLine());

Console.WriteLine("Tipo (eco, normal, expressa, prioritaria): ");
e.TipoFrete = Console.ReadLine();

e.DataEnvio = DateTime.Now;

double Valor = e.CalcularFrete();

Console.WriteLine("\nCódigo: " + e.Codigo);
Console.WriteLine("Frete: R$ " + valor);


