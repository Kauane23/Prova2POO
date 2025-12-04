

namespace ProvaPOO2
{
    public class ClientePJ : Cliente
    {
        public string Cnpj {  get; set; }   
        public string NomeFantasia {  get; set; }   
        public string RazaoSocial { get; set; }

        public override double DescontoEspecial(double valor)
        {
            double conta;
           if(valor > 500.00 && valor < 1000.00)
            {
               conta = (valor - (valor * 0.06));
                return conta;

            }else if(valor > 1000.00)
            {
                conta = (valor - (valor * 0.09));
                return conta;
            }
            return valor;
        }
    }
}
