Console.WriteLine("Desafio Alura - Números de ponto flutuante \n");    

void Exibiraeb()
{
    double a = 2.1;
    double b = 2.2;
    Console.WriteLine($"Soma = {a + b:F1}"); // Com interpolalação de strings é possível formatar o número
    Console.WriteLine($"Subtração = {a - b:F1}");
    Console.WriteLine($"Multiplicação = {a * b:F1}");       
    Console.WriteLine($"Divisão = {a / b:F1}\n");

    Console.WriteLine("Tudo chamando apenas uma função que é Exibiraeb()");

}
Exibiraeb();