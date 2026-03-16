//Calculadora de IMC 

Console.Writeline("informe o seu peso: ");
double peso = Convert.ToDouble(Console.ReadLine());

Console.Writeline("digite sua altura: ");
double altura = Convert.ToDouble(Console.ReadLine());

double imc = peso / Math.Pow(altura, 2);

Console.WriteLine($"Sua altura é {altura}, seu peso é {peso}" + "/n"
                        "seu IMC é " IMC);