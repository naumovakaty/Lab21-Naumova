using System.Collections.Generic;
Console.Write("Сколько задач добавить сначала: ");
int count = Convert.ToInt32(Console.ReadLine());

List<string> tasks = new List<string>();

for (int i = 0; i < count; i++)
{
    Console.Write($"Задача {i + 1}: ");
    string title = Console.ReadLine() ?? "";
    tasks.Add(title);
}

Console.WriteLine("Исходный список дел: ");
PrintTasks(tasks);

Console.Write("Название новой задачи: ");
string newTask = Console.ReadLine() ?? "";
tasks.Add(newTask);
Console.WriteLine("Задача добавлена.");

Console.Write("Название задачи для вставки: ");
string insertTitle = Console.ReadLine() ?? "";
Console.Write("Индекс вставки: ");
int insertIndex = Convert.ToInt32(Console.ReadLine());

if (InsertTaskSafe(tasks, insertIndex, insertTitle))
{
    Console.WriteLine("Задача вставлена.");
}
else
{
    Console.WriteLine(" Недопустимый индекс вставки");
}

Console.Write("Название задачи для удаления: ");
string removeTitle = Console.ReadLine() ?? "";

if (tasks.Remove(removeTitle))
{
    Console.WriteLine("Первое совпадение удалено.");
}
else
{
    Console.WriteLine("Задача не найдена.");
}

Console.Write("Индекс задачи для удаления: ");
int removeIndex = Convert.ToInt32(Console.ReadLine());

if (RemoveTaskAtSafe(tasks, removeIndex))
{
    Console.WriteLine("Задача по индексу удалена.");
}
else
{
    Console.WriteLine("Недопустимый индекс удаления.");
}

Console.Write("Название задачи для поиска: ");
string searchTitle = Console.ReadLine() ?? "";
int foundIndex = tasks.IndexOf(searchTitle);

if (foundIndex >= 0)
{
    Console.WriteLine($"Первый индекс: {foundIndex}");
}
else
{
    Console.WriteLine("Задача не найдена.");
}

Console.WriteLine($"Количество задач : { tasks.Count}");
Console.WriteLine("   >>>  Итоговый список дел:  <<<");
PrintTasks(tasks);



//Самостоятельное задание
Console.Write("Введите название задач: ");
string searchTitle1 = Console.ReadLine() ?? "";
int matches = CountTask(tasks, searchTitle1);
Console.WriteLine($"Количество совпадений: {matches}");

List<string> checkList = new List<string> { "Код", "Тест", "Код" };
Console.WriteLine($"Проверка 'Код': {CountTask(checkList, "Код")}");
Console.WriteLine($"Проверка 'код': {CountTask(checkList, "код")}");
Console.WriteLine($"Проверка 'План': {CountTask(checkList, "План")}");
Console.WriteLine($"Пустой список: {CountTask(new List<string>(), "Код")}");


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

int CountTask(List<string> tasks, string title)
{
    int count = 0;
    for (int i = 0; i < tasks.Count; i++)
    {
        if (tasks[i] == title)
        {
            count++;
        }
    }
    return count;
}