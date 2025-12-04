

namespace ProvaPOO2
{
    public abstract class Cliente
    {
        public int Id { get; set; } 
        public string Telefone { get; set; }
        public string Email { get; set; }   
        public DateOnly DataSistema { get; set; }           //= DateTime.Now;

        public abstract double DescontoEspecial(double valor);


    }
}
