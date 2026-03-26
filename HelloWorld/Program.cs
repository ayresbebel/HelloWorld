namespace HelloWorld
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.Write("Nome: ");
            string? nome = Console.ReadLine();
            Console.Write("Idade: ");;
            string? idade = Console.ReadLine();
            Console.WriteLine(nome + " tem " + idade + " anos.");
            Console.WriteLine("O nome " + nome + " tem " + nome?.Length + " letra(s).");
            Console.WriteLine("Pressione qualquer tecla para fechar.");
            Console.ReadLine();

        }
    }
}
