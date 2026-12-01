string[] igry = new string[100];   // названия игр
int[] ocenki = new int[100];       // оценки игр
int kolichestvo = 0;               // сколько игр в списке
int vybor = -1;                    // выбор в меню

// Цикл
while (vybor != 0)                 // меню повторяется, пока не введём 0
{
    Console.WriteLine("\n===== МОИ ИГРЫ =====");
    Console.WriteLine("1. Добавить игру");
    Console.WriteLine("2. Посмотреть все игры");
    Console.WriteLine("3. Найти игру");
    Console.WriteLine("4. Изменить игру");
    Console.WriteLine("5. Удалить игру");
    Console.WriteLine("6. Очистить список");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите действие: ");
    vybor = int.Parse(Console.ReadLine());

    if (vybor == 1) DobavitIgru();
    else if (vybor == 2) PokazatIgry();
    else if (vybor == 3) NaytiIgru();
    else if (vybor == 4) IzmenitIgru();
    else if (vybor == 5) UdalitIgru();
    else if (vybor == 6) OchistitSpisok();
}

// функции
void DobavitIgru()
{
    Console.Write("Название: ");
    string nazvanie = Console.ReadLine();
    Console.Write("Оценка (1-10): ");
    int ocenka = int.Parse(Console.ReadLine());
    if (ocenka < 1 || ocenka > 10)                    // проверка: оценка должна быть от 1 до 10
    {
        Console.WriteLine("Оценка должна быть от 1 до 10. Игра не добавлена.");
        return;                                       // выходим, ничего не записывая
    }
    igry[kolichestvo] = nazvanie;                     // кладём название в первую свободную ячейку
    ocenki[kolichestvo] = ocenka;                     // оценку - в ячейку с тем же номером
    kolichestvo++;                                    // игр стало больше на одну
}

void PokazatIgry()
{
    for (int i = 0; i < kolichestvo; i++)
    {
        Console.WriteLine($"{i + 1}. {igry[i]} - оценка: {ocenki[i]}");  // i + 1, чтобы счёт был с 1
    }
    Console.WriteLine($"Всего игр: {kolichestvo}");
}

void NaytiIgru()
{
    Console.Write("Название: ");
    string nazvanie = Console.ReadLine();
    bool naydena = false;                             // пока не нашли
    for (int i = 0; i < kolichestvo; i++)
    {
        if (igry[i] == nazvanie)
        {
            Console.WriteLine($"Найдена! Оценка: {ocenki[i]}");
            naydena = true;
        }
    }
    if (naydena == false) Console.WriteLine("Игра не найдена.");   // после цикла, один раз
}

void IzmenitIgru()
{
    PokazatIgry();
    Console.Write("Номер игры: ");
    int indeks = int.Parse(Console.ReadLine()) - 1;   // номер для человека -> индекс массива
    if (indeks < 0 || indeks >= kolichestvo) return;  // такого номера нет - выходим
    Console.Write("Новое название: ");
    igry[indeks] = Console.ReadLine();
    Console.Write("Новая оценка: ");
    ocenki[indeks] = int.Parse(Console.ReadLine());
}

void UdalitIgru()
{
    PokazatIgry();
    Console.Write("Номер игры: ");
    int indeks = int.Parse(Console.ReadLine()) - 1;
    if (indeks < 0 || indeks >= kolichestvo) return;
    for (int i = indeks; i < kolichestvo - 1; i++)    // сдвигаем всё после удалённой игры влево
    {
        igry[i] = igry[i + 1];
        ocenki[i] = ocenki[i + 1];
    }
    kolichestvo--;                                    // игр стало меньше на одну
}

void OchistitSpisok()
{
    kolichestvo = 0;                                  // программа видит только первые kolichestvo игр, значит список пуст
    Console.WriteLine("Список очищен!");
}

