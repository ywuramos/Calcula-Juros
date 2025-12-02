using System;

class Program {
    static void Main(string[] args) {

        Console.WriteLine("<**> Calculadora de Juros <**>");
        Console.WriteLine();
        
        // Entrada de dados
        Console.Write("Digite o valor original: ");
        double valorOriginal = double.Parse(Console.ReadLine());

        Console.Write("Digite a data de vencimento (dd/mm/aaaa): ");
        DateTime dataVenc = DateTime.Parse(Console.ReadLine());

        // Data atual
        DateTime hoje = DateTime.Today;

        // Calculando dias de atraso
        int diasAtraso = (hoje - dataVenc).Days;

        // Se dias Atraso for menor que 0, significa que ainda não venceu
        if (diasAtraso <= 0) {
            Console.WriteLine("\nA conta ainda não está vencida.");
            Console.WriteLine("Valor a pagar: R$ " + valorOriginal.ToString("F2"));
        } else {
            // Calcula juros: 2,5% ao dia
            double multaPorDia = 0.025;
            double juros = valorOriginal * multaPorDia * diasAtraso;

            double valorFinal = valorOriginal + juros;

            Console.WriteLine("\nDias em atraso: " + diasAtraso);
            Console.WriteLine("Valor dos juros: R$ " + juros.ToString("F2"));
            Console.WriteLine("Valor final a pagar: R$ " + valorFinal.ToString("F2"));
        }
    }
}