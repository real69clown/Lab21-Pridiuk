using System.Collections.Generic;

Console.WriteLine(">>> Список дел <<<");
Console.WriteLine();

Console.Write("Сколько задач добавить сначала: ");
int count = Convert.ToInt32(Console.ReadLine());

List<string> tasks = new List<string>();

for (int i = 0; i < count; i++)
{
    Console.Write($"Задача {i + 1}: ");
    string title = Console.ReadLine() ?? "";
    tasks.Add(title);
}

Console.WriteLine();
Console.WriteLine("Исходный список:");
PrintTasks(tasks);

Console.WriteLine();
Console.Write("Новая задача для добавления в конец: ");
string newTitle = Console.ReadLine() ?? "";
tasks.Add(newTitle);
Console.WriteLine("Задача добавлена");

Console.WriteLine();
Console.Write("Задача для вставки: ");
string insertTitle = Console.ReadLine() ?? "";
Console.Write("Индекс вставки: ");
int insertIndex = Convert.ToInt32(Console.ReadLine());

if (InsertTaskSafe(tasks, insertIndex, insertTitle))
{
    Console.WriteLine("Задача вставлена");
}
else
{
    Console.WriteLine("Недопустимый индекс вставки");
}

Console.WriteLine();
Console.Write("Название для удаления: ");
string removeTitle = Console.ReadLine() ?? "";

if (tasks.Remove(removeTitle))
{
    Console.WriteLine("Первое совпадение удалено");
}
else
{
    Console.WriteLine("Задача не найдена");
}

Console.WriteLine();
Console.Write("Индекс для удаления: ");
int removeIndex = Convert.ToInt32(Console.ReadLine());

if (RemoveTaskAtSafe(tasks, removeIndex))
{
    Console.WriteLine("Задача по индексу удалена");
}
else
{
    Console.WriteLine("Недопустимый индекс удаления");
}

Console.WriteLine();
Console.Write("Название для поиска: ");
string searchTitle = Console.ReadLine() ?? "";
int searchIndex = tasks.IndexOf(searchTitle);

if (searchIndex == -1)
{
    Console.WriteLine("Задача не найдена");
}
else
{
    Console.WriteLine($"Первый индекс: {searchIndex}");
}

Console.WriteLine();
Console.WriteLine(">>> Итоговый список дел <<<");
Console.WriteLine();
Console.WriteLine($"Количество задач: {tasks.Count}");
PrintTasks(tasks);


Console.WriteLine();
Console.Write("Название для подсчёта совпадений: ");
string countTitle = Console.ReadLine() ?? "";
int matches = CountTask(tasks, countTitle);
Console.WriteLine($"Совпадений: {matches}");

bool InsertTaskSafe(List<string> tasks, int index, string title)
{
    if (index < 0 || index > tasks.Count)
    {
        return false;
    }

    tasks.Insert(index, title);
    return true;
}

bool RemoveTaskAtSafe(List<string> tasks, int index)
{
    if (index < 0 || index >= tasks.Count)
    {
        return false;
    }

    tasks.RemoveAt(index);
    return true;
}

void PrintTasks(List<string> tasks)
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("Список пуст");
        return;
    }

    for (int i = 0; i < tasks.Count; i++)
    {
        Console.WriteLine($"{i}: {tasks[i]}");
    }
}

int CountTask(List<string> tasks, string title)
{
    int matches = 0;

    for (int i = 0; i < tasks.Count; i++)
    {
        if (tasks[i] == title)
        {
            matches++;
        }
    }

    return matches;
}