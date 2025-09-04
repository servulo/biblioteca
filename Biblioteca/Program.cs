using Biblioteca.Modelos;

List<Livro> biblioteca = new();

void ExibirLogo()
{
    Console.WriteLine("================================");
    Console.WriteLine("== Biblioteca");
    Console.WriteLine("================================\n");
}

void ExibirMenu()
{
    ExibirLogo();
    Console.WriteLine("(1) Cadastrar um Livro");
    Console.WriteLine("(2) Exibir Livros");
    Console.WriteLine("(3) Exibir Detalhes de um Livro");
    Console.WriteLine("(4) Avaliar um Livro");
    Console.WriteLine("(5) Excluir um Livro");
    Console.WriteLine("(0) Sair\n");
    Console.WriteLine("Digite a sua opção");

    String opcao = Console.ReadLine()!;
    int opcaoInt = int.Parse(opcao);

    switch(opcaoInt)
    {
        case 1:
            CadastrarLivro();
            break;
        case 2:
            ExibirLivros();
            break;
        case 3:
            ExibirDetalhesDeLivro();
            break;
        case 4:
            AvaliarLivro();
            break;
        case 5:
            ExcluirLivro();
            break;
        case 0:
            return;
        default:
            Console.WriteLine("Opção inválida");
            break;
    }

}

void CadastrarLivro()
{
    Console.Clear();
    ExibirTituloDaOpcao("Cadastrar um Livro");
    Console.WriteLine("Título: ");
    string titulo = Console.ReadLine()!;
    Livro livro = new(titulo);
    biblioteca.Add(livro);
}

void ExibirLivros()
{

}

void ExibirDetalhesDeLivro()
{

}

void AvaliarLivro()
{

}

void ExcluirLivro()
{

}

void ExibirTituloDaOpcao(string tituloDaOpcao)
{
    ExibirLogo();
    Console.WriteLine("================================");
    Console.WriteLine("== " + tituloDaOpcao);
    Console.WriteLine("================================\n");
}

ExibirMenu();