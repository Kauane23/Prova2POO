
namespace ProvaPOO2
{
    public class ClientePF : Cliente
    {
        public string Cpf {  get; set; }    
        public DateOnly DataNasc { get; set; }
        public string Nome { get; set; }

        public override double DescontoEspecial(double valor)
        {
        
            
            double conta;
            if(valor > 500.00 && valor < 1000.00)
            {
                conta = valor - (valor * 0.05);
                return conta;

            }
            else if(valor > 1000.00)
            {
                conta = valor - (valor * 0.7);
                return conta;
            }
            return valor; 
        }
        

    }
}
