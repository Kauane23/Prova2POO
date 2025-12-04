

namespace ProvaPOO2
{
    public class ItemServico
    {
        public int Id { get; set; }
        public double ValorUnitario { get; set; }

        public int quant_;

        
        public void SetQuant(int quant)
        {
           
            if (quant < 0)
            {
                throw new Exception("A quantidade deve ser maior que zero");
             
            }
            quant_ = quant;
        }
        public int GetQuant()
        {
            return quant_;
        }

        public Servico Servico { get; set; }
       

    }
}
