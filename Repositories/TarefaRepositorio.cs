using System.Text.Json;
using TaskManager.Models;

namespace TaskManager.Repositories;

public class TaskRepository
{
    private readonly string _filePath = "tasks.json";
    private List<TaskItem> _tasks = new();

    public TaskRepository()
    {
        Load();
    }

    public void Add(TaskItem task)
    {
        task.Id = _tasks.Count > 0 ? _tasks.Max(t => t.Id) + 1 : 1;
        _tasks.Add(task);
        Save();
    }

    public List<TaskItem> GetAll() => _tasks;

    public TaskItem? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

    public void Update(TaskItem task)
    {
        var existing = GetById(task.Id);
        if (existing != null)
        {
            existing.Titulo = task.Titulo;
            existing.Descricao = task.Descricao;
            existing.Concluida = task.Concluida;
            Save();
        }
    }

    public void Remove(int id)
    {
        var task = GetById(id);
        if (task != null)
        {
            _tasks.Remove(task);
            Save();
        }
    }

    private void Save()
    {
        string json = JsonSerializer.Serialize(_tasks, new JsonSerializerOptions { WriteIndented = true });
        string tempFile = "tasks_temp.json";
        File.WriteAllText(tempFile, json);
        File.Copy(tempFile, _filePath, true);
        File.Delete(tempFile);
    }

    private void Load()
    {
        if (File.Exists(_filePath))
        {
            string json = File.ReadAllText(_filePath);
            _tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new();
        }
    }
}