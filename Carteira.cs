class Carteira
{
    public List<Lancamento> Lancamentos { get; set; } = new List<Lancamento>();

    // CALCULO DO SALDO (RECEITAS MENOS DESPESAS)
    public double Saldo()
    {
        double total = 0;

        // PROCURA NA LISTA E FAZ O CALCULO DO SALDO
        foreach (var lancamento in Lancamentos)
        {
            if (lancamento.Tipo.ToLower() == "receita")
            {
                total += lancamento.Valor;
            }
            else if (lancamento.Tipo.ToLower() == "despesa")
            {
                total -= lancamento.Valor;
            }
        }

        // RESULTADO DO SALDO FINAL
        return total;
    }
}
