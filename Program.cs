using Microsoft.Data.SqlClient;
using System.Data.SqlTypes;

string conexao = "Server=localhost;Database=MeuBanco;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";

using SqlConnection conn = new SqlConnection(conexao);
conn.Open();
Console.WriteLine("conectando");
Thread.Sleep(1000);
Console.WriteLine("conectado");
Thread.Sleep(1000);
Console.Clear();

MenuOpcoes();
void MenuOpcoes()
{
    Console.WriteLine(@" ███████████                         █████             █████                    
░░███░░░░░███                       ░░███             ░░███                     
 ░███    ░███ ████████   ██████   ███████  █████ ████ ███████    ██████   █████ 
 ░██████████ ░░███░░███ ███░░███ ███░░███ ░░███ ░███ ░░░███░    ███░░███ ███░░  
 ░███░░░░░░   ░███ ░░░ ░███ ░███░███ ░███  ░███ ░███   ░███    ░███ ░███░░█████ 
 ░███         ░███     ░███ ░███░███ ░███  ░███ ░███   ░███ ███░███ ░███ ░░░░███
 █████        █████    ░░██████ ░░████████ ░░████████  ░░█████ ░░██████  ██████ 
░░░░░        ░░░░░      ░░░░░░   ░░░░░░░░   ░░░░░░░░    ░░░░░   ░░░░░░  ░░░░░░                                                               ");
    Console.WriteLine("\ndigite o numero da operacao desejada:\n" +
        "\n1-inserir produtos\n" +
        "2-consultar Produtos\n" +
        "3-excluir Produtos\n" +
        "4-editar Produtos\n" +
        "5-Sair\n");

    int opcao = int.Parse(Console.ReadLine()!);

    switch (opcao)
    {
        case 1:
            Inserir();
            break;
        case 2:
            Consultar();
            break;
        case 3:
            Excluir();
            break;
        case 4:
            Editar();
            break;
        case 5:
            break;
    }
}



void Inserir()
{
    Console.Clear();
    string sql = "insert into testeProdutos (Nome,Descricao,Preco,QuantidadeEstoque,Ativo,DataCadastro) values (@Nome,@Descricao,@Preco,@QuantidadeEstoque,@Ativo,@DataCadastro)";
    using SqlCommand cmd = new SqlCommand(sql, conn);

    Console.WriteLine("Digite o nome do produto: ");
    string nome = Console.ReadLine()!;

    Console.WriteLine("Digite a descricao: ");
    string descricao = Console.ReadLine()!;

    Console.WriteLine("Digite o preço: ");
    string preco = Console.ReadLine()!;

    Console.WriteLine("Digite a quantidade no estoque: ");
    string estoque = Console.ReadLine()!;
     
    Console.WriteLine("Digite se é ativo  < 1 para Sim > < 0 para não >: ");
    string ativo = Console.ReadLine()!;


    cmd.Parameters.AddWithValue("@Nome", nome);
    cmd.Parameters.AddWithValue("@Descricao", descricao);
    cmd.Parameters.AddWithValue("@Preco", preco);
    cmd.Parameters.AddWithValue("@QuantidadeEstoque", estoque);
    cmd.Parameters.AddWithValue("@Ativo", ativo);
    cmd.Parameters.AddWithValue("@DataCadastro",DateTime.Now);

    cmd.ExecuteNonQuery();

    Console.WriteLine("Produto Inserido\n");
    Thread.Sleep(1000);
    Console.Clear();
    MenuOpcoes();
}

void Consultar()
{
    Console.Clear();
    string sql = "select * from testeProdutos";
    using SqlCommand cmd = new SqlCommand(sql, conn);

    using SqlDataReader reader = cmd.ExecuteReader();

    Console.WriteLine("--Lista de Produtos--");

    while (reader.Read())
    {
        Console.WriteLine($"ID: {reader["id"]} | Nome: {reader["nome"]} | Descricao: {reader["Descricao"]}| Preco: {reader["Preco"]} " +
            $"| Quantidade no Estoque: {reader["QuantidadeEstoque"]} | Ativo: {reader["Ativo"]} | DataCadastro: {reader["DataCadastro"]}");
    }

    Console.WriteLine("pressione qualquer tecla para sair");
    Console.ReadKey();
    Console.Clear();
    MenuOpcoes();
}

void Excluir()
{
    Console.Clear();
    string sql = "delete testeProdutos where Id = @Id";
    using SqlCommand cmd = new SqlCommand(sql, conn);

    Console.WriteLine("Digite o ID: ");
    string id = Console.ReadLine()!;

    cmd.Parameters.AddWithValue("@Id", id);

    cmd.ExecuteNonQuery();

    Console.WriteLine("Produto excluido\n");

    Thread.Sleep(1000);
    Console.Clear();
    MenuOpcoes();
}

void Editar()
{
    Console.Clear();
    string sql = "update testeProdutos set Nome = @NovoNome, Descricao = @Novadescricao, Preco =@Novopreco, QuantidadeEstoque = @Novoestoque, Ativo = @Novoativo where Id = @Id";
    using SqlCommand cmd = new SqlCommand(sql, conn);

    Console.WriteLine("Digite o ID do produto:");
    string Id = Console.ReadLine()!;

    Console.WriteLine("Digite o novo nome do produto: ");
    string Novonome = Console.ReadLine()!;

    Console.WriteLine("Digite a nova descricao: ");
    string Novadescricao = Console.ReadLine()!;

    Console.WriteLine("Digite o novo preço: ");
    SqlMoney Novopreco = decimal.Parse(Console.ReadLine()!);

    Console.WriteLine("Digite a nova quantidade no estoque: ");
    int Novoestoque = int.Parse(Console.ReadLine()!);

    Console.WriteLine("Digite se é ativo  < 1 para Sim > < 0 para não >: ");
    int Novoativo = int.Parse(Console.ReadLine()!);

    cmd.Parameters.AddWithValue("@Id", Id);
    cmd.Parameters.AddWithValue("@NovoNome", Novonome);
    cmd.Parameters.AddWithValue("@Novadescricao", Novadescricao);
    cmd.Parameters.AddWithValue("@Novopreco", Novopreco);
    cmd.Parameters.AddWithValue("@Novoestoque", Novoestoque);
    cmd.Parameters.AddWithValue("@Novoativo", Novoativo);

    cmd.ExecuteNonQuery();

    Console.WriteLine("Produto alterado \n");

    Thread.Sleep(1000);
    Console.Clear();
    MenuOpcoes();
}
