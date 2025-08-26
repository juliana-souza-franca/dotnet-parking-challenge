using System.Text.RegularExpressions;

namespace DesafioFundamentos.Models
{
    public class Estacionamento
    {
        private decimal precoInicial = 0;
        private decimal precoPorHora = 0;
        private List<string> veiculos = new List<string>();

       
        private static readonly Regex padraoAntigo = new(@"^[A-Z]{3}-?[0-9]{4}$", RegexOptions.Compiled);
        private static readonly Regex padraoMercosul = new(@"^[A-Z]{3}[0-9][A-Z][0-9]{2}$", RegexOptions.Compiled);

        public Estacionamento(decimal precoInicial, decimal precoPorHora)
        {
            this.precoInicial = precoInicial;
            this.precoPorHora = precoPorHora;
        }

        public void AdicionarVeiculo()
        {
            Console.WriteLine("Digite a placa do veículo para estacionar:");
            string placa = Console.ReadLine()?.ToUpper().Trim();

            if (string.IsNullOrWhiteSpace(placa))
            {
                Console.WriteLine("Placa não pode estar vazia.");
                return;
            }

            if (!ValidarPlaca(placa))
            {
                Console.WriteLine("Placa inválida. Use o formato AAA-1234 ou AAA1A23.");
                return;
            }

           
            placa = NormalizarPlaca(placa);

            if (veiculos.Contains(placa))
            {
                Console.WriteLine("Esse veículo já está estacionado.");
            }
            else
            {
                veiculos.Add(placa);
                Console.WriteLine($"Veículo {placa} adicionado com sucesso!");
            }
        }

        public void RemoverVeiculo()
        {
            Console.WriteLine("Digite a placa do veículo para remover:");
            string placa = Console.ReadLine()?.ToUpper().Trim();

            if (!veiculos.Contains(placa))
            {
                Console.WriteLine("Esse veículo não está estacionado aqui. Confira se digitou a placa corretamente.");
                return;
            }

            Console.WriteLine("Digite a quantidade de horas que o veículo permaneceu estacionado:");

            int horas = LerHorasValidas();

            decimal valorPorHoras = precoPorHora * horas;
            decimal valorTotal = precoInicial + valorPorHoras;

            veiculos.Remove(placa);

            Console.WriteLine($"\nCálculo do valor para o veículo {placa}:");
            Console.WriteLine($"Preço inicial: R$ {precoInicial}");
            Console.WriteLine($"{horas} hora(s) x R$ {precoPorHora} = R$ {valorPorHoras}");
            Console.WriteLine($"Valor total a pagar: R$ {valorTotal}\n");
        }

        public void ListarVeiculos()
        {
            if (veiculos.Any())
            {
                Console.WriteLine("Veículos estacionados:");
                foreach (var v in veiculos)
                {
                    Console.WriteLine($" - {v}");
                }
            }
            else
            {
                Console.WriteLine("Não há veículos estacionados.");
            }
        }

        private bool ValidarPlaca(string placa)
        {
            return padraoAntigo.IsMatch(placa) || padraoMercosul.IsMatch(placa);
        }

        private string NormalizarPlaca(string placa)
        {
            
            if (padraoAntigo.IsMatch(placa) && !placa.Contains("-"))
            {
                return placa.Insert(3, "-");
            }
            return placa;
        }

        private int LerHorasValidas()
        {
            int horas;
            while (true)
            {
                string entrada = Console.ReadLine();
                if (int.TryParse(entrada, out horas) && horas > 0)
                {
                    return horas;
                }
                Console.WriteLine("Valor inválido. Digite um número inteiro positivo para as horas:");
            }
        }
    }
}
