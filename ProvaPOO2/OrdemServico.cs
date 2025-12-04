

namespace ProvaPOO2
{
    public class OrdemServico
    {
        public int Id { get; set; } 
        public DateOnly DataIni { get; set; }
        public List<ItemServico> Items { get; set; }
        public string status { get; set; }
        public double PorDesc { get; set; } 
        public double ValorFinal { get; set; }  
        public Veiculo Veiculo { get; set; }
        public Cliente Cliente { get; set; }

        public OrdemServico() 
        {
            Items = new List<ItemServico>();
            ValorFinall();

          

        }

        public double ValorFinall()
        {
            foreach (ItemServico item in Items) 
            {
              double cal = item.quant_ * item.ValorUnitario;
                double desc = cal - (cal * PorDesc/100);
                
                ValorFinal = Cliente.DescontoEspecial(desc);   
            }
           
            return ValorFinal;
        }
      

    }

}
