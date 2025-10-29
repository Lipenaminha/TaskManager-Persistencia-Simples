# 📝 Task Manager — Persistência em Arquivo (JSON)

Sistema simples de **gerenciamento de tarefas** feito em **C#**, com foco em **POO** e **persistência de dados** através de **serialização JSON**.  
As tarefas são salvas em arquivo (`tasks.json`) e carregadas automaticamente quando o programa inicia.

---

## 🚀 Tecnologias Utilizadas
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![JSON](https://img.shields.io/badge/JSON-000000?style=for-the-badge&logo=json&logoColor=white)


---

## 📦 Estrutura do Projeto
TaskManager/
│
├── Program.cs
├── Models/
│ └── TaskItem.cs
├── Repositories/
│ └── TaskRepository.cs
└── tasks.json


---

## 🧠 Funcionalidades

- ➕ Adicionar nova tarefa  
- 📋 Listar todas as tarefas  
- ✅ Marcar tarefa como concluída  
- ❌ Remover tarefa  
- 💾 Salvar e carregar tarefas automaticamente (JSON)

---

## ⚙️ Como Executar

1. Clone o repositório:
git@github.com:Lipenaminha/TaskManager-Persistencia-Simples.git

2. Entre na pasta do projeto:
cd TaskManager


3. Execute o programa:
dotnet run


---

## 💡 Conceitos Praticados

- Programação Orientada a Objetos (POO)
- Serialização e Desserialização com `System.Text.Json`
- Manipulação de arquivos com `System.IO.File`
- Persistência de dados simples (sem banco)
- Atomicidade na gravação do arquivo

---

## 🧾 Licença
Este projeto é licenciado sob a licença GIT.  
![Git](https://img.shields.io/badge/Git-black?style=for-the-badge&logo=git)
