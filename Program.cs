using System.Collections.Generic;
List<string> tasks = new List<string> { "Код", "Тест", "Код" };
InsertTaskSafe(tasks, 1, "План");
tasks.Add("Отчёт");
PrintTasks(tasks);
Console.WriteLine();
List<string> removedTasks = new List<string> { "Код", "Тест", "Код" };

bool removed = removedTasks.Remove("Код");
Console.WriteLine(removed);
PrintTasks(removedTasks);
Console.WriteLine(removedTasks.Remove("Экзамен"));
Console.WriteLine(removedTasks.Count);
removedTasks.RemoveAt(1);
PrintTasks(removedTasks);

List<string> testSafeList = new List<string> { "Задача1", "Задача2", "Задача3" };
bool success1 = RemoveTaskAtSafe(testSafeList, 2);
Console.WriteLine($"Удаление по индексу 2: {success1}");

bool success2 = RemoveTaskAtSafe(testSafeList, 5);
Console.WriteLine($"Удаление по индексу 5: {success2}");

bool success3 = RemoveTaskAtSafe(testSafeList, 2);
Console.WriteLine($"Удаление по индексу 2: {success3}");

Console.WriteLine();
List<int> scores = new List<int> { 10, 20, 30};
scores.RemoveAt(1);

Console.WriteLine($"Количество элементов: {scores.Count} ");
foreach(int score in scores)
{
    Console.WriteLine(score);
}
Console.WriteLine();
List<string> searchableTasks = new List<string> { "Код", "Тест", "Код" };
int index = searchableTasks.IndexOf("Код");
if (index >= 0)
{
    Console.WriteLine($"Первый индекс: {index}");
}
else
{
    Console.WriteLine("Задача не найдена");
}
int index2 = searchableTasks.IndexOf("Тест");
if (index2 >= 0)
{
    Console.WriteLine($"Первый индекс: {index2}");
}
else
{
    Console.WriteLine("Задача не найдена");
}
int index3 = searchableTasks.IndexOf("План");
if (index3 >= 0)
{
    Console.WriteLine($"Первый индекс: {index3}");
}
else
{
    Console.WriteLine("Задача не найдена");
}
Console.WriteLine(searchableTasks.Contains("Код"));
Console.WriteLine(searchableTasks.Contains("План"));
Console.WriteLine(searchableTasks.IndexOf("Код"));
Console.WriteLine(searchableTasks.IndexOf("План"));



bool RemoveTaskAtSafe(List<string> tasks, int index)
{
    if (index < 0 || index >= tasks.Count)
    {
        return false;
    }
    tasks.RemoveAt(index);
    return true;
}

bool InsertTaskSafe(List<string> tasks, int index, string title)
{
    if (index < 0 || index > tasks.Count)
    {
        return false;
    }
    tasks.Insert(index, title);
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



