namespace TaskManager.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public bool Concluida { get; set; }

    public override string ToString()
    {
        return $"{Id} - {Titulo} | {(Concluida ? "✅ Concluída" : "❌ Pendente")}";
    }
}