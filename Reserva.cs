public class Reserva
{
    //Indica se o usuário ativou o planejamento da reserva.
    public bool Ativa { get; set; } = false;

    //Valor que o usuário deseja guardar.
    public decimal ValorDesejado { get; set; } = 0;

    //Calcula quanto ainda pode ser gasto sem comprometer a reserva.
    public decimal
    CalcularDisponivel(decimal saldo)
    {
        decimal disponivel = saldo - ValorDesejado;
        if (disponivel <0)
        {
            return 0;
        }
   
        return disponivel;
   
    }

    //Calcula quanto da reserva já foi comprometido.
    public decimal
    CalcularComprometido(decimal saldo)
    {
        if (saldo >= ValorDesejado)
        {
            return 0;
        }
  
        return ValorDesejado - saldo;
   
    }

}