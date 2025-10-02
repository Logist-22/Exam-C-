using System.Collections;
using System.Collections.Generic;
using System.Xml;

static void MainMenu()
{
    Console.WriteLine(@"    ===== ГЛАВНОЕ МЕНЮ =====
    1. Добавить слово или перевод к слову
    2. Найти перевод
    3. Показать весь словарь
    4. Удалить слово
    5. Изменить слово или его перевод
    6. Сохранить словарь в файл
    7. Загрузить словарь из файла    
    8. Выход");
    Console.Write("Выберите действие: ");
}

static void ChangeWordOrTranslation (Dictionary<string, List<string>> MyDictionary)
{
    Console.WriteLine(@"===== ИЗМЕНЕНИЕ СЛОВА ИЛИ ПЕРЕВОДА =====
    1. Изменить слово
    2. Изменить перевод
    3. Назад");
    Console.Write("Выберите действие: ");
    string choice = Console.ReadLine();
    switch (choice)
    {
        case "1":
            EditWord(MyDictionary);
            break;
        case "2":
            EditTranslations(MyDictionary);
            break;
        case "3":
            return;
        default:
            Console.WriteLine("Неверный выбор.");
            break;
    }
}

static void CheckWord(string word) 
{
    if (string.IsNullOrWhiteSpace(word))
    {
        Console.WriteLine("Слово не может быть пустым.");        
    }
}

        //1.Добавить слово или перевод к слову
static void AddWord(Dictionary<string, List<string>> MyDictionary)
{
    Console.Write("Введите новое слово либо слово для добавления перевода: ");
    string word = Console.ReadLine()?.Trim();
    CheckWord(word);
    if (MyDictionary.ContainsKey(word))                                 // Проверяем, существует ли уже слово
    {
        Console.WriteLine($"Слово \"{word}\" уже существует в словаре.");
        Console.Write("Хотите добавить дополнительные переводы? (y/n): ");
        string response = Console.ReadLine()?.ToLower();
        if (response == "y" || response == "yes")
        {
            AddTranslations(MyDictionary, word);
        }
        return;
    }
    Console.WriteLine($"Добавляем новое слово \"{word}\"");
    AddTranslations(MyDictionary, word);
}

static void AddTranslations (Dictionary<string, List<string>> MyDictionary, string word)
{
    string translationsInput;
    Console.Write("Введите переводы (через запятую): ");
    translationsInput = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(translationsInput))
    {
        Console.WriteLine("Нужно указать хотя бы один перевод.");
        return;
    }
    var translations = translationsInput.Split(',')
        .Select(t => t.Trim())
        .Where(t => !string.IsNullOrEmpty(t))
        .ToList();    
    MyDictionary[word] = translations;                                                                  // Добавляем к существующим переводам
    Console.WriteLine($"Слово \"{word}\" успешно добавлено с {translations.Count} переводами.");
}

            //2.Найти перевод
static void FindTranslation(Dictionary<string, List<string>> MyDictionary)
{
    Console.Write("Введите слово для поиска: ");
    string word = Console.ReadLine()?.Trim();
    CheckWord(word);
    if (MyDictionary.TryGetValue(word, out List<string> translations))
    {
        Console.WriteLine($"\nПеревод слова \"{word}\":");
        Console.WriteLine($" {string.Join("\n ", translations)}");        
    }
    else 
    {
        List<string> translationsKeys = MyDictionary
            .Where(pair => pair.Value.Contains(word, StringComparer.OrdinalIgnoreCase))
            .Select(pair => pair.Key)
            .ToList();
        if(translationsKeys.Any())
        { 
            Console.WriteLine($"\nПеревод слова \"{word}\":");
            Console.WriteLine($" {string.Join("\n ", translationsKeys)}");            
        }
        else
        { 
            Console.WriteLine($"\nСлово \"{word}\" не найдено в словаре."); 
        }
    }    
}

            //3.Показать весь словарь
static void ShowAllDictionary(Dictionary<string, List<string>> MyDictionary)
{
    if (MyDictionary.Count == 0)
    {
        Console.WriteLine("Словарь пуст.");
        return;
    }
    Console.WriteLine($"\nВсего слов в словаре: {MyDictionary.Count}\n");    
    foreach (var entry in MyDictionary.OrderBy(e => e.Key))                 // Сортировка по алфавиту
    {
        Console.WriteLine($"{entry.Key} - {string.Join(", ", entry.Value)}");
    }
}

            //4.Удалить слово
static void RemoveWord(Dictionary<string, List<string>> MyDictionary)
{
    Console.Write("Введите слово для удаления: ");
    string word = Console.ReadLine()?.Trim();
    CheckWord(word);
    if (MyDictionary.Remove(word))
    {
        Console.WriteLine($"Слово \"{word}\" успешно удалено из словаря.");
    }
    else
    {
        Console.WriteLine($"Слово \"{word}\" не найдено в словаре.");
    }
}

            //5.Изменить слово или его перевод
            //5.1. Изменить слово
static void EditWord(Dictionary<string, List<string>> MyDictionary)
{
    Console.Write("Введите слово, которое хотите изменить: ");
    string oldWord = Console.ReadLine()?.Trim();
    CheckWord(oldWord);
    if (!MyDictionary.ContainsKey(oldWord))
    {
        Console.WriteLine($"Слово \"{oldWord}\" не найдено в словаре.");
        return;
    }
    Console.Write("Введите новое слово: ");
    string newWord = Console.ReadLine()?.Trim();
    CheckWord(newWord);
    if (MyDictionary.ContainsKey(newWord))
    {
        Console.WriteLine($"Слово \"{newWord}\" уже существует в словаре.");
        Console.Write("Хотите объединить переводы? (y/n): ");
        string response = Console.ReadLine()?.ToLower();
        if (response == "y" || response == "yes")
        {            
            var oldTranslations = MyDictionary[oldWord];
            var existingTranslations = MyDictionary[newWord];            
            foreach (var translation in oldTranslations)        // Добавляем перевод
            {
                if (!existingTranslations.Contains(translation, StringComparer.OrdinalIgnoreCase))
                {
                    existingTranslations.Add(translation);
                }
            }
            MyDictionary.Remove(oldWord);
            Console.WriteLine($"Переводы объединены под словом \"{newWord}\".");
        }
        else
        {
            Console.WriteLine("Отменена...");
        }
        return;
    }    
    var translations = MyDictionary[oldWord];
    MyDictionary.Remove(oldWord);
    MyDictionary[newWord] = translations;
    Console.WriteLine($"Слово \"{oldWord}\" успешно изменено на \"{newWord}\".");
}

            //5.2. Изменить перевод
static void EditTranslations(Dictionary<string, List<string>> MyDictionary)
{
    Console.Write("Введите слово, для изменения перевода: ");
    string word = Console.ReadLine()?.Trim();
    CheckWord(word);
    if (!MyDictionary.ContainsKey(word))
    {
        Console.WriteLine($"Слово <<{word}>> не найдено в словаре.");
        return;
    }
    var currentTranslations = MyDictionary[word];
    Console.WriteLine($"Текущие переводы слова \"{word}\": {string.Join(", ", currentTranslations)}");
    Console.Write("Введите новые переводы (через запятую): ");
    string translationsInput = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(translationsInput))
    {
        Console.WriteLine("Нужно указать хотя бы один перевод.");
        return;
    }
    var newTranslations = translationsInput.Split(',')
        .Select(t => t.Trim())
        .Where(t => !string.IsNullOrEmpty(t))
        .ToList();
    MyDictionary[word] = newTranslations;
    Console.WriteLine($"Переводы слова \"{word}\" успешно обновлены.");
}

            //6. Сохранить словарь в файл
static void SaveDictionary(Dictionary<string, List<string>> MyDictionary)
{
    Console.Write("Введите имя файла для сохранения (например: fileName.txt): ");
    string fileName = Console.ReadLine()?.Trim();
    if (string.IsNullOrWhiteSpace(fileName))
    {
        Console.WriteLine("Имя файла не может быть пустым.");
        return;
    }
    try
    {
        using (StreamWriter writer = new StreamWriter(fileName))
        {
            foreach (var entry in MyDictionary)
            {                
                string translations = string.Join(", ", entry.Value);// Формат: слово: перевод1,перевод2,перевод3
                writer.WriteLine($"{entry.Key}: {translations}");
            }
        }
        Console.WriteLine($"Словарь успешно сохранен в файл: {fileName}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка при сохранении файла: {ex.Message}");
    }
}

            //7. Загрузить словарь из файла
static void LoadDictionary(Dictionary<string, List<string>> MyDictionary)
{
    Console.Write("Введите имя файла для загрузки (например: dictionary.txt (файл загружен в папку)): ");
    string fileName = Console.ReadLine()?.Trim();
    if (string.IsNullOrWhiteSpace(fileName))
    {
        Console.WriteLine("Имя файла не может быть пустым.");
        return;
    }
    if (!File.Exists(fileName))
    {
        Console.WriteLine($"Файл \"{fileName}\" не существует.");
        return;
    }
    try
    {
        var tempDictionary = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        using (StreamReader reader = new StreamReader(fileName))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;
                string[] parts = line.Split(':');
                if (parts.Length == 2)
                {
                    string word = parts[0].Trim();
                    string[] translations = parts[1].Split(',')
                        .Select(t => t.Trim())
                        .Where(t => !string.IsNullOrEmpty(t))
                        .ToArray();
                    if (!string.IsNullOrEmpty(word) && translations.Length > 0)
                    {
                        tempDictionary[word] = translations.ToList();
                    }
                }
            }
        }        
        MyDictionary.Clear();
        foreach (var entry in tempDictionary)
        {
            MyDictionary[entry.Key] = entry.Value;
        }
        Console.WriteLine($"Словарь успешно загружен из файла: {fileName}");
        Console.WriteLine($"Загружено слов: {MyDictionary.Count}");    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка при загрузке файла: {ex.Message}");
    }
}

static void TestDictionary(Dictionary<string, List<string>> MyDictionary)       // тестовый словарь
{
    var sampleData = new Dictionary<string, List<string>>
    {
        ["hello"] = new List<string> { "привет", "здравствуйте" },
        ["book"] = new List<string> { "книга" },
        ["computer"] = new List<string> { "компьютер" },
        ["house"] = new List<string> { "дом", "здание" },
        ["cat"] = new List<string> { "кот", "кошка" },
        ["dog"] = new List<string> { "собака", "пёс" }
    };
    foreach (var entry in sampleData)
    {
        MyDictionary[entry.Key] = entry.Value;
    }
    Console.WriteLine("Загружен тестовый словарь...");    
}

                        // ===== ОСНОВНАЯ ПРОГРАММА =====
Dictionary<string, List<string>> MyDictionary = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
TestDictionary(MyDictionary);
Console.WriteLine("\t=== ПРИЛОЖЕНИЕ АНГЛО-РУССКИЙ И РУССКО-АНГЛИЙСКИЙ СЛОВАРЬ ===\n");
bool flag = true;
while (flag)
{
    if (MyDictionary.Any())
    { 
        Console.WriteLine($"Количество слов в словаре: {MyDictionary.Count + MyDictionary.Values.Sum(list => list.Count)}");
        Console.WriteLine($"Все слова: {string.Join(", ", MyDictionary.Select(kvp => $"{kvp.Key}"))}, {string.Join(", ", MyDictionary.Values.SelectMany(list => list).ToList())}\n");
    }
    else
    {
        Console.WriteLine("Словарь пуст. Добавьте слова либо загрузите словарь из файла\n"); 
    }
    MainMenu();
    string choice = Console.ReadLine();
    switch (choice)
    {
        case "1":
            AddWord(MyDictionary);
            break;
        case "2":
            FindTranslation(MyDictionary);
            break;
        case "3":
            ShowAllDictionary(MyDictionary);
            break;
        case "4":
            RemoveWord(MyDictionary);
            break;
        case "5":            
            ChangeWordOrTranslation(MyDictionary);
            break;
        case "6":
            SaveDictionary(MyDictionary);
            break;
        case "7":
            LoadDictionary(MyDictionary);
            break;       
        case "8":
            flag = false;
            Console.WriteLine("Завершение работы...");
            break;
        default:
            Console.WriteLine("Неверный выбор. Попробуйте снова.");
            break;
    }
    if (flag)
    {
        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();
        Console.Clear();
    }    
}





  
