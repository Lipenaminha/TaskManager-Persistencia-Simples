﻿using TaskManager.Models;
using TaskManager.Repositories;

var repo = new TaskRepository();

while (true)
{
    Console.Clear();
    Console.WriteLine("=== TASK MANAGER ===");
    Console.WriteLine("1 - Listar tarefas");
    Console.WriteLine("2 - Adicionar tarefa");
    Console.WriteLine("3 - Marcar como concluída");
    Console.WriteLine("4 - Remover tarefa");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha: ");

    string opcao = Console.ReadLine()!;

    switch (opcao)
    {
        case "1":
            Console.Clear();
            foreach (var task in repo.GetAll())
                Console.WriteLine(task);
            Console.ReadKey();
            break;

        case "2":
            Console.Clear();
            Console.Write("Título: ");
            string titulo = Console.ReadLine()!;
            Console.Write("Descrição: ");
            string descricao = Console.ReadLine()!;
            repo.Add(new TaskItem { Titulo = titulo, Descricao = descricao });
            break;

        case "3":
            Console.Clear();
            Console.Write("ID da tarefa: ");
            int idConcluir = int.Parse(Console.ReadLine()!);
            var tarefa = repo.GetById(idConcluir);
            if (tarefa != null)
            {
                tarefa.Concluida = true;
                repo.Update(tarefa);
            }
            break;

        case "4":
            Console.Clear();
            Console.Write("ID da tarefa: ");
            int idRemover = int.Parse(Console.ReadLine()!);
            repo.Remove(idRemover);
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Opção inválida!");
            break;
    }
}
