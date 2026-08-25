using System;

namespace CineCidade
{
    class Sessao
    {
        public int QuantidadeIngressos { get; set; }
        public string CupomDesconto { get; set; }

        public double CalcularPreco()
        {
            const double TAXA_CONVENIENCIA = 5.0;
            const double VALOR_INGRESSO = 25.00;

            return (TAXA_CONVENIENCIA + VALOR_INGRESSO) * QuantidadeIngressos;
        }

        public double CalcularPrecoComDesconto()
        {
            double percentualDesconto = 0.0;

            if (CupomDesconto == "CINEMA10")
            {
                percentualDesconto = 0.1;
            }

            return CalcularPreco() * (1 - percentualDesconto);
        }

        public bool EhSessaoNoturna(int idade)
        {
            return QuantidadeIngressos > 1 || idade >= 18;
        }
    }
}