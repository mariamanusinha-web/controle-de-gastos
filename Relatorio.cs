using System;
using System.Collections.Generic;

public class Relatorio
{
    // Calcula as receitas de um determinado período.
    public decimal CalcularReceitas(List<Lancamento> lancamentos, DateTime inicio, DateTime fim)
    {
        decimal total = 0;

        foreach (Lancamento lancamento in lancamentos)
        {
            if (lancamento.Tipo == "Receita" &&
                lancamento.Data.Date >= inicio.Date &&
                lancamento.Data.Date <= fim.Date)
            {
                total += lancamento.Valor;
            }
        }

        return total;
    }

    // Calcula as despesas de um determinado período.
    public decimal CalcularDespesas(List<Lancamento> lancamentos, DateTime inicio, DateTime fim)
    {
        decimal total = 0;

        foreach (Lancamento lancamento in lancamentos)
        {
            if (lancamento.Tipo == "Despesa" &&
                lancamento.Data.Date >= inicio.Date &&
                lancamento.Data.Date <= fim.Date)
            {
                total += lancamento.Valor;
            }
        }

        return total;
    }

    // Mostra os gastos separados por categoria em um período.
    public Dictionary<string, decimal> GastosPorCategoria(
        List<Lancamento> lancamentos, DateTime inicio, DateTime fim)
    {
        Dictionary<string, decimal> gastos =
            new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

        foreach (Lancamento lancamento in lancamentos)
        {
            if (lancamento.Tipo == "Despesa" &&
                lancamento.Data.Date >= inicio.Date &&
                lancamento.Data.Date <= fim.Date)
            {
                string categoria = lancamento.Categoria;

                if (gastos.ContainsKey(categoria))
                {
                    gastos[categoria] += lancamento.Valor;
                }
                else
                {
                    gastos.Add(categoria, lancamento.Valor);
                }
            }
        }

        return gastos;
    }

    // Calcula a diferença entre dois períodos.
    public decimal CompararDespesas(decimal despesasAtuais, decimal despesasAnteriores)
    {
        return despesasAtuais - despesasAnteriores;
    }

    public decimal CompararReceitas(decimal receitasAtuais, decimal receitasAnteriores)
    {
        return receitasAtuais - receitasAnteriores;
    }
}