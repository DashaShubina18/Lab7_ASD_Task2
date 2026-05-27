
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;

namespace Lab7_ASD_Task2
{
    class Program
    {
        private const string EMPTY = "-";
        private const string DELETED = "[видалено]";

        struct HashEntry
        {
            public string Keyword;
            public string HelpText;
        }

        static HashEntry[] hashTable;
        static string[] hashState; 
        static int tableSize;
        static int elementCount;
        static int totalComparisons; 

        static string outputPath = "output_task2_3.txt";
        static StreamWriter fileWriter;
        static readonly Dictionary<string, string> KEYWORDS_POOL = new Dictionary<string, string>
        {
            {"if", "Умовний оператор. Виконує блок коду, якщо умова True."},
            {"else", "Альтернативна гілка умовного оператора if."},
            {"while", "Цикл з передумовою. Виконується, поки умова True."},
            {"for", "Цикл із лічильником (ітератор по послідовності)."},
            {"class", "Визначення класу (тип даних, що об'єднує дані та методи)."},
            {"struct", "Тип значення, легковагова структура даних."},
            {"using", "Підключення простору імен або очищення ресурсів."},
            {"static", "Модифікатор, що оголошує статичний член класу."},
            {"public", "Модифікатор доступу: код доступний для будь-якого іншого коду."},
            {"private", "Модифікатор доступу: код доступний тільки всередині класу."},
            {"return", "Повертає значення з функції та завершує її виконання."},
            {"void", "Вказує, що метод (функція) не повертає значення."},
            {"namespace", "Визначення логічного простору імен проєкту."},
            {"new", "Оператор створення нового об'єкта або екземпляра."},
            {"break", "Оператор негайного виходу з циклу або конструкції switch."},
            {"continue", "Перехід на наступну ітерацію поточного циклу."},
            {"switch", "Оператор багатонаправленого вибору (перемикач)."},
            {"try", "Початок блоку обробки виключних ситуацій (помилок)."},
            {"catch", "Перехоплення та обробка помилок із блоку try."},
            {"finally", "Блок коду, який виконується завжди після try/catch."}
        };

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            fileWriter = new StreamWriter(outputPath, false, Encoding.UTF8);

            PrintAndLog("=========================================================");
            PrintAndLog("ЗАВДАННЯ 2 | Ключові слова мови C# + HELP");
            PrintAndLog("Хеш-таблиця | Закрите хешування (лінійне пробування)");
            PrintAndLog("=========================================================");

            BuildInitialTable(0.7f);

            bool running = true;
            while (running)
            {
                Console.WriteLine("\nМеню:");
                Console.WriteLine("1 – Пошук підказки (HELP) для слова");
                Console.WriteLine("2 – Додати нове ключове слово");
                Console.WriteLine("3 – Видалити слово");
                Console.WriteLine("4 – Показати всю таблицю");
                Console.WriteLine("5 – Реструктуризувати таблицю");
                Console.WriteLine("6 – Порівняти ефективність");
                Console.WriteLine("0 – Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1": ExecuteSearch(); break;
                    case "2": ExecuteInsert(); break;
                    case "3": ExecuteDelete(); break;
                    case "4": DisplayTable(); break;
                    case "5": ExecuteManualRestructure(); break;
                    case "6": CompareLoadFactors(); break;
                    case "0": running = false; PrintAndLog("\nДо побачення!"); break;
                    default: Console.WriteLine("Невідома команда."); break;
                }
            }

            fileWriter.Close();
        }

        static int PolyHash(string word, int size)
        {
            int h = 0;
            int @base = 31;
            foreach (char ch in word.ToLower())
            {
                h = (h * @base + ch) % size;
            }
            return Math.Abs(h) % size;
        }

        static int NextPrime(int n)
        {
            while (true)
            {
                n++;
                bool isPrime = true;
                if (n <= 1) continue;
                for (int i = 2; i <= Math.Sqrt(n); i++)
                {
                    if (n % i == 0) { isPrime = false; break; }
                }
                if (isPrime) return n;
            }
        }

        static void BuildInitialTable(float loadFactor)
        {
            int baseSize = (int)(KEYWORDS_POOL.Count / loadFactor) + 1;
            tableSize = NextPrime(baseSize);

            hashTable = new HashEntry[tableSize];
            hashState = Enumerable.Repeat(EMPTY, tableSize).ToArray();
            elementCount = 0;
            totalComparisons = 0;

            foreach (var kp in KEYWORDS_POOL)
            {
                RawInsert(kp.Key, kp.Value);
            }

            PrintAndLog($"\nЗавантажено {elementCount} ключових слів C#.");
            PrintAndLog($"Розмір таблиці: {tableSize}  |  Коефіцієнт заповнення: {GetLoadFactor():F2}\n");
            DisplayTable();
        }

        static bool RawInsert(string keyword, string helpText)
        {
            if (elementCount >= tableSize) return false;

            int bucket = PolyHash(keyword, tableSize);
            int start = bucket;

            while (hashState[bucket] == "Так")
            {
                if (hashTable[bucket].Keyword == keyword)
                {
                    hashTable[bucket].HelpText = helpText;
                    return true;
                }
                bucket = (bucket + 1) % tableSize;
                if (bucket == start) return false;
            }

            hashTable[bucket].Keyword = keyword;
            hashTable[bucket].HelpText = helpText;
            hashState[bucket] = "Так";
            elementCount++;
            return true;
        }

        static void InsertWithCheck(string keyword, string helpText)
        {
            if ((double)(elementCount + 1) / tableSize > 0.75)
            {
                int oldSize = tableSize;
                int newSize = NextPrime(tableSize * 2);

                PrintAndLog($"\n[!] Коефіцієнт заповнення ({GetLoadFactor():F2}) > 0.75!");
                RestructureTable(newSize);
            }

            if (RawInsert(keyword, helpText))
                PrintAndLog($"✓ Слово '{keyword}' додано (хеш={PolyHash(keyword, tableSize)}).");
            else
                PrintAndLog("X Не вдалося додати слово.");
        }

        static void RestructureTable(int newSize)
        {
            int oldSize = tableSize;
            var oldTable = hashTable;
            var oldState = hashState;

            tableSize = newSize;
            hashTable = new HashEntry[tableSize];
            hashState = Enumerable.Repeat(EMPTY, tableSize).ToArray();
            elementCount = 0;

            for (int i = 0; i < oldSize; i++)
            {
                if (oldState[i] == "Так")
                {
                    RawInsert(oldTable[i].Keyword, oldTable[i].HelpText);
                }
            }
            PrintAndLog($"✓ Таблицю реструктуризовано. Розмір: {oldSize} -> {tableSize}, Коефіцієнт: {GetLoadFactor():F2}");
        }

        static (string help, int comps) Find(string keyword)
        {
            int bucket = PolyHash(keyword, tableSize);
            int start = bucket;
            int comps = 0;

            while (hashState[bucket] != EMPTY)
            {
                comps++;
                if (hashState[bucket] == "Так" && hashTable[bucket].Keyword == keyword)
                {
                    totalComparisons += comps;
                    return (hashTable[bucket].HelpText, comps);
                }
                bucket = (bucket + 1) % tableSize;
                if (bucket == start) break;
            }
            return (null, comps == 0 ? 1 : comps);
        }

        static bool Delete(string keyword)
        {
            int bucket = PolyHash(keyword, tableSize);
            int start = bucket;

            while (hashState[bucket] != EMPTY)
            {
                if (hashState[bucket] == "Так" && hashTable[bucket].Keyword == keyword)
                {
                    hashState[bucket] = DELETED;
                    elementCount--;
                    return true;
                }
                bucket = (bucket + 1) % tableSize;
                if (bucket == start) break;
            }
            return false;
        }

        static void DisplayTable()
        {
            PrintAndLog("\n┌───────┬───────────────┬──────────────────────────────────────────────────┐");
            PrintAndLog("│Idx    │Слово          │Підказка (початок)                                │");
            PrintAndLog("├───────┼───────────────┼──────────────────────────────────────────────────┤");
            for (int i = 0; i < tableSize; i++)
            {
                if (hashState[i] == "Так")
                {
                    string word = hashTable[i].Keyword;
                    string tip = hashTable[i].HelpText;
                    if (tip.Length > 46) tip = tip.Substring(0, 46) + "...";
                    PrintAndLog($"│{i,5}  │{word,-15}│{tip,-50}│");
                }
            }
            PrintAndLog("└───────┴───────────────┴──────────────────────────────────────────────────┘");
            PrintAndLog($"Записів: {elementCount}/{tableSize}  |  Коефіцієнт заповнення: {GetLoadFactor():F2}");
        }

        static void CompareLoadFactors()
        {
            PrintAndLog("\n--- Порівняння ефективності (коефіцієнт заповнення) ---");
            PrintAndLog($"{"Розмір",7} | {"Записів",7} | {"К.заповн.",9} | {"Порівнянь",9} | {"Сер. на пошук",13}");
            PrintAndLog("-----------------------------------------------------------------");

            double[] targets = { 0.3, 0.5, 0.7, 0.85 };
            var testWords = KEYWORDS_POOL.Keys.Take(10).ToList();

            foreach (double target in targets)
            {
                int sz = NextPrime((int)(KEYWORDS_POOL.Count / target) + 1);
                var tTable = new HashEntry[sz];
                var tState = Enumerable.Repeat(EMPTY, sz).ToArray();
                int tActive = 0;

                foreach (var kp in KEYWORDS_POOL)
                {
                    int b = PolyHash(kp.Key, sz);
                    while (tState[b] == "Так") b = (b + 1) % sz;
                    tTable[b].Keyword = kp.Key;
                    tTable[b].HelpText = kp.Value;
                    tState[b] = "Так";
                    tActive++;
                }

                int totalSteps = 0;
                foreach (string tw in testWords)
                {
                    int b = PolyHash(tw, sz);
                    int steps = 0;
                    while (tState[b] != EMPTY)
                    {
                        steps++;
                        if (tState[b] == "Так" && tTable[b].Keyword == tw) break;
                        b = (b + 1) % sz;
                    }
                    totalSteps += steps;
                }

                double avg = (double)totalSteps / testWords.Count;
                double currentRatio = (double)tActive / sz;
                PrintAndLog($"{sz,7} | {tActive,7} | {currentRatio,9:F2} | {totalSteps,9} | {avg,13:F2}");
            }
        }

        static void ExecuteSearch()
        {
            Console.Write("Введіть ключове слово: ");
            string word = Console.ReadLine()?.Trim().ToLower();
            var (help, comps) = Find(word);
            if (help != null)
            {
                PrintAndLog($"\n== HELP: {word} ==");
                PrintAndLog(help);
                PrintAndLog($"(знайдено за {comps} порівнянь)");
            }
            else PrintAndLog($"X Слово '{word}' не знайдено.");
        }

        static void ExecuteInsert()
        {
            Console.Write("Нове ключове слово: ");
            string w = Console.ReadLine()?.Trim().ToLower();
            if (string.IsNullOrEmpty(w)) return;
            Console.Write("Підказка (HELP): ");
            string h = Console.ReadLine();
            InsertWithCheck(w, h);
        }

        static void ExecuteDelete()
        {
            Console.Write("Слово для видалення: ");
            string w = Console.ReadLine()?.Trim().ToLower();
            if (Delete(w)) PrintAndLog($"✓ Слово '{w}' видалено.");
            else PrintAndLog($"X Слово '{w}' не знайдено.");
        }

        static void ExecuteManualRestructure()
        {
            Console.Write($"Новий розмір таблиці (поточний {tableSize}): ");
            int newSz = NextPrime(Convert.ToInt32(Console.ReadLine()));
            RestructureTable(newSz);
        }

        static double GetLoadFactor() => (double)elementCount / tableSize;

        static void PrintAndLog(string msg)
        {
            Console.WriteLine(msg);
            fileWriter.WriteLine(msg);
        }
    }
}
