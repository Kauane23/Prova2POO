// PrecoO -(precoO * por/100)

// git.config --global user.name ""

// foricht (var nomeVariavel lista)
//CW ({nomeVariavel.NomeCli}

using ProvaPOO2;
try
{
    ItemServico item = new ItemServico();
    ClientePF clientePF = new ClientePF();
    OrdemServico ordem = new OrdemServico();
    Servico serv = new Servico();

    clientePF.Telefone = "69 998078976";
    clientePF.DataSistema = new DateOnly(2025, 12, 03);
    clientePF.Nome = "João do Teste";
    clientePF.DataNasc = new DateOnly(1989, 09, 22);
    clientePF.Cpf = "023.589.756-75";


    serv.Descricao = "Troca de Óleo";
    serv.ValorSugerido = 180.00;
    serv.TempoEst = new TimeSpan(0, 30, 00);
    item.ValorUnitario = 180.00;
    item.SetQuant(2);
    item.Servico = serv;


    ordem.DataIni = new DateOnly(2025, 12, 03);
    ordem.status = "Aberto";
    ordem.PorDesc = 2;
    ordem.Cliente = clientePF;
    ordem.ValorFinall();
    ordem.Items.Add(item);
    

    Console.WriteLine($"Nome do Cliente: {clientePF.Nome}");
    Console.WriteLine($"Tempo de Espera: {serv.TempoEst}");
    Console.WriteLine($"Quantidade de Produtos: {item.GetQuant()}");
    Console.WriteLine($"Valor Unitário: {item.ValorUnitario}");
    Console.WriteLine($"Valor final {ordem.ValorFinall()}");

}
catch (Exception ex)
{
    Console.WriteLine("Quantidade deve ser maior que 0");
}







