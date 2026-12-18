public class Lançamento 
{
//Guarda a descrição da movimentação.
   public string Descrição { get; set; } ="";
  
   //Guarda o valor da receita ou despesa. 
   public double Valor { get; set; }

   //Guarda a data em que a movimentação aconteceu.
   public DateTime Data { get; set; }

   //Guarda a categoria, como alimentação ou transporte.
   public string Categoria { get; set; } ="";

   //Identifica se a movimentação é dispesa ou receita.
   public string Tipo { get; set; } ="";   
}
