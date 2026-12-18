using System.Collections.Generic;

public class Carteira
{
    //Lista que guarda todas as receitas e despesas cadastradas.
    public List<Lançamento> Lançamentos { get; set; }

    //Construtor: é executado quando criamos uma nova Carteira.
    public Carteira()
    {
        //Inicia uma lista vazia para receber os lançamentos.
        Lançamentos = new 
        List<Lançamento>();
    }
    //Adiciona uma nova movimentação.
    public void
    AdicionarLançamento(Lançamento lançamento)
    {
        Lançamentos.Add(lançamento);
    }
    

    //Retorna a lista com todas as movimentações cadastradas.
    public List<Lançamento> ConsultarLançamentos()
    {
        return Lançamentos;
    }
    
    //Calcula o total de gastos em cada categoria.
    public Dictionary<string, double> CalcularGastosPorCategoria()
    {
      Dictionary<string, double> gastos = new Dictionary<string, double>();

      foreach (Lançamento lançamento in Lançamentos)
        {
            if (lançamento.Tipo == "Despesa")
            {
                if
                (gastos.ContainsKey(lançamento.Categoria))
                {
                    gastos[lançamento.Categoria] += lançamento.Valor;
                }
                else
                {
                    gastos.Add(lançamento.Categoria, lançamento.Valor);
                }
            }
        }
        
        return gastos;
    }
    
    //Atualiza uma movimentação existente.
    public bool EditarLançamento(int índice, Lançamento novoLançamento)
    {
        if (índice < 0 || índice >= Lançamentos.Count)
        {
            return false;
        }
        Lançamentos[índice] = novoLançamento;

        return true; 
    }

    //Remove uma movimentação da lista.
    public bool RemoverLançamento(int índice)
    {
        if (índice < 0 || índice >= Lançamentos.Count)
        {
            return false;
        }
        Lançamentos.RemoveAt(índice);

        return true; 
    }


    //Calcula o saldo: soma as receitas e subtrai as dispesas.
    public double CalcularSaldo()
    {
        double saldo = 0;
        foreach (Lançamento lançamento in Lançamentos)
        {
            if (lançamento.Tipo == "Receita")
            {
                saldo += lançamento.Valor;
            }
            else if (lançamento.Tipo == "Despesa")
            {
                saldo -= lançamento.Valor;
            }
        }
        return saldo;
    }
}   