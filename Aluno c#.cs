public class Aluno
{
    public int codigo { get; set; }
    public string nome { get; set; }
    public int saldo_impressoes { get; set; }
    public List<string> historico { get; set; } = new List<string>();
}