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
            string tipo = lancamento.Tipo?.Trim().ToLower() ?? "";

            if (tipo == "receita")
            {
                total += lancamento.Valor;
            }
            else if (tipo == "despesa")
            {
                total -= lancamento.Valor;
            }
        }

        // RESULTADO DO SALDO FINAL
        return total;
    }
}
