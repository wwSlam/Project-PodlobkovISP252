List<string> zagalovok = new List<string>();      // заголовки заметок
List<string> information = new List<string>();    // текст заметок
int vybor = -1;                                   // выбор в меню

while (vybor != 0)                                // меню повторяется, пока не введём 0
{
    Console.WriteLine("---===== ЗАМЕТКИ =====---");
    Console.WriteLine("1. Создать новую заметку ");
    Console.WriteLine("2. Показать заметки      ");
    Console.WriteLine("3. Прочитать заметку     ");
    Console.WriteLine("4. Удалить заметку       ");
    Console.WriteLine("0. Выход                 ");
    Console.Write("Выберите действие:           ");

    if (!int.TryParse(Console.ReadLine(), out vybor))   // защита от ввода букв
    {
        Console.WriteLine("Нужно ввести число.");
        vybor = -1;
        continue;
    }

    if (vybor == 1) SozdatZametku();
    else if (vybor == 2) PokazatZametki();
    else if (vybor == 3) ProchitatZametku();
    else if (vybor == 4) UdalitZametku();
    else if (vybor == 0) Console.WriteLine("Хорошего дня!");
    else Console.WriteLine("Неверный пункт меню.");
}

void SozdatZametku()
{
    Console.Write("Введите заголовок: ");
    string zagolovok = (Console.ReadLine() ?? "").Trim();
    if (zagolovok == "")                          // заголовок не должен быть пустым
    {
        Console.WriteLine("Заголовок не может быть пустым. Заметка не создана.");
        return;
    }

    Console.Write("Введите информацию для хранения: ");
    string tekst = (Console.ReadLine() ?? "").Trim();
    if (tekst == "")                              // текст тоже не должен быть пустым
    {
        Console.WriteLine("Текст не может быть пустым. Заметка не создана.");
        return;
    }

    zagalovok.Add(zagolovok);                     // кладём заголовок в конец списка
    information.Add(tekst);                       // текст - в список с тем же индексом
    Console.WriteLine($"Заметка {zagolovok} создана.");
}

void PokazatZametki()
{
    if (zagalovok.Count == 0)
    {
        Console.WriteLine("Заметок нет.");
        return;
    }

    Console.WriteLine("Ваши заметки:");
    for (int i = 0; i < zagalovok.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {zagalovok[i]}");   // i + 1, чтобы счёт был с 1
    }
    Console.WriteLine($"Всего заметок: {zagalovok.Count}");
}

void ProchitatZametku()
{
    PokazatZametki();
    if (zagalovok.Count == 0) return;

    Console.Write("Номер заметки: ");
    if (!int.TryParse(Console.ReadLine(), out int nomer) || nomer < 1 || nomer > zagalovok.Count)
    {
        Console.WriteLine("Неверный номер.");
        return;
    }

    int indeks = nomer - 1;
    Console.WriteLine(zagalovok[indeks]);
    Console.WriteLine(information[indeks]);
}

void UdalitZametku()
{
    PokazatZametki();
    if (zagalovok.Count == 0)
    {
        return;
    }
    Console.Write("Номер заметки для удаления: ");
    if (!int.TryParse(Console.ReadLine(), out int nomer) || nomer < 1 || nomer > zagalovok.Count)
    {
        Console.WriteLine("Неверный номер.");
        return;
    }

    int indeks = nomer - 1;
    string udaleny = zagalovok[indeks];
    zagalovok.RemoveAt(indeks);                   // удаляем заголовок
    information.RemoveAt(indeks);                 // и текст с тем же индексом
    Console.WriteLine($"Заметка {udaleny} удалена.");
}
