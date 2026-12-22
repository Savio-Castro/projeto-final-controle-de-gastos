class Carteira
{
    public List<Lancamento> Lancamentos { get; private set; } = new List<Lancamento>();

    public void Adicionar(Lancamento lancamento)
    {
        Lancamentos.Add(lancamento);
    }

    public void Editar(int indice, Lancamento lancamento)
    {
        Lancamentos[indice] = lancamento;
    }

    public void Remover(int indice)
    {
        Lancamentos.RemoveAt(indice);
    }

    public double Saldo()
    {
        double total = 0;

        foreach (var lancamento in Lancamentos)
        {
            string tipo = lancamento.Tipo?.Trim().ToLower() ?? "";

            if (tipo == "receita")
                total += lancamento.Valor;
            else if (tipo == "despesa")
                total -= lancamento.Valor;
        }

        return total;
    }

    public double SomarPorCategoria(string categoria, string tipo = "despesa")
    {
        double total = 0;

        foreach (var lancamento in Lancamentos)
        {
            if (lancamento.Categoria == categoria &&
                (lancamento.Tipo?.Trim().ToLower() ?? "") == tipo.ToLower())
            {
                total += lancamento.Valor;
            }
        }

        return total;
    }
}