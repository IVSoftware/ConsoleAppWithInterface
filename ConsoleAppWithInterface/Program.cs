// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

interface IMarkdownContext
{
    string SQL { get; }
}

class MarkdownContext : IMarkdownContext
{

}
