using System;
using System.IO;
using System.Threading;

namespace GrammarAnalyzer
{
    // Типи лексем
    enum TokenType { None, Identifier, Number, Operation }

    class Program
    {
        static void Main(string[] args)
        {
            // === НАЛАШТУВАННЯ ===
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.Unicode;

            Console.Title = "Laboratory Work #6 - Grammar Analyzer";
            Console.CursorVisible = false;

            // 1. Вступна анімація (ГЕНЕРУЄТЬСЯ НА ХОДУ)
            ShowIntroAnimation();

            // Очищення після заставки
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("    АНАЛІЗАТОР АРИФМЕТИЧНОЇ ГРАМАТИКИ");
            Console.WriteLine("==========================================");

            bool continueProgram = true;

            // 2. Головний цикл
            while (continueProgram)
            {
                Console.WriteLine("\n------------------------------------------");
                string inputString = GetInputString();

                // Якщо обрали вихід (0)
                if (inputString == null)
                {
                    break;
                }

                Console.WriteLine($"Аналізуємо стрічку: \"{inputString}\"");

                bool isValid = AnalyzeString(inputString);

                if (isValid)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("[УСПІХ] >>> Стрічка Є правильною продукцією граматики.");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("[ВІДМОВА] >>> Стрічка НЕ відповідає правилам граматики.");
                }
                Console.ResetColor();

                Console.WriteLine("------------------------------------------");

                // Запит на повторення
                while (true)
                {
                    Console.Write("Бажаєте перевірити ще одну стрічку? (1 - ТАК / 0 - НІ): ");
                    string answer = Console.ReadLine()?.Trim();

                    if (answer == "1")
                    {
                        break;
                    }
                    else if (answer == "0")
                    {
                        continueProgram = false;
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Невірний ввід! Введіть '1' або '0'.");
                        Console.ResetColor();
                    }
                }
            }

            // 3. Фінал
            ShowHolidayEnding();
        }

        // === ВВІД ===
        static string GetInputString()
        {
            while (true)
            {
                Console.WriteLine("Оберіть дію:");
                Console.WriteLine("1. Ввести вручну з клавіатури");
                Console.WriteLine("2. Вставити шлях до файлу");
                Console.WriteLine("0. Вихід з програми");
                Console.Write("> ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Введіть вираз: ");
                    return Console.ReadLine();
                }
                else if (choice == "2")
                {
                    Console.Write("Вставте шлях до файлу: ");
                    string path = Console.ReadLine();
                    if (!string.IsNullOrEmpty(path)) path = path.Trim('"');
                    try
                    {
                        if (File.Exists(path)) return File.ReadAllText(path);
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Помилка: Файл не знайдено!");
                            Console.ResetColor();
                        }
                    }
                    catch
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Помилка читання файлу!");
                        Console.ResetColor();
                    }
                }
                else if (choice == "0")
                {
                    return null;
                }
                else
                {
                    Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                }
            }
        }

        // === АНАЛІЗ ===
        static bool AnalyzeString(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return false;
            TokenType lastToken = TokenType.None;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (char.IsWhiteSpace(c)) continue;

                if (char.IsLetter(c))
                {
                    if (lastToken == TokenType.Number)
                    {
                        Console.WriteLine($" -> Помилка (поз. {i}): Буква '{c}' після цифри.");
                        return false;
                    }
                    lastToken = TokenType.Identifier;
                }
                else if (char.IsDigit(c))
                {
                    if (lastToken == TokenType.Identifier)
                    {
                        Console.WriteLine($" -> Помилка (поз. {i}): Цифра '{c}' після букви.");
                        return false;
                    }
                    lastToken = TokenType.Number;
                }
                else if (IsOperation(c))
                {
                    if (lastToken == TokenType.None)
                    {
                        Console.WriteLine($" -> Помилка (поз. {i}): Старт з операції '{c}'.");
                        return false;
                    }
                    if (lastToken == TokenType.Operation)
                    {
                        Console.WriteLine($" -> Помилка (поз. {i}): Подвійна операція '{c}'.");
                        return false;
                    }
                    lastToken = TokenType.Operation;
                }
                else
                {
                    Console.WriteLine($" -> Помилка (поз. {i}): Недопустимий символ '{c}'.");
                    return false;
                }
            }
            if (lastToken == TokenType.Operation)
            {
                Console.WriteLine(" -> Помилка: Кінець на операції.");
                return false;
            }
            return true;
        }
        static bool IsOperation(char c) => c == '+' || c == '-' || c == '*' || c == '/';

        // === ВСТУП (Динамічна генерація) ===
        static void ShowIntroAnimation()
        {
            Console.Clear();
            Console.CursorVisible = false;
            Console.ForegroundColor = ConsoleColor.Cyan;

            Random rand = new Random();
            int w = Console.WindowWidth;
            int h = Console.WindowHeight;
            DateTime start = DateTime.Now;

            // Анімація триває 2.5 секунди
            while ((DateTime.Now - start).TotalSeconds < 2.5)
            {
                int x = rand.Next(0, w);
                int y = rand.Next(0, h / 2);

                Console.SetCursorPosition(x, y);

                // === ГЕНЕРАЦІЯ "НА УГАД" ===
                // Кидаємо кубик від 0 до 100
                int chance = rand.Next(0, 100);
                char symbolToDraw;

                if (chance < 15) // 15% шанс на святковий символ
                {
                    // Використовуємо надійні символи, які точно відобразяться
                    string holidayChars = "*+oO#@";
                    symbolToDraw = holidayChars[rand.Next(holidayChars.Length)];
                }
                else if (chance < 40) // 25% шанс на цифру
                {
                    // Випадкова цифра від '0' до '9'
                    symbolToDraw = (char)rand.Next('0', '9' + 1);
                }
                else if (chance < 70) // 30% шанс на велику літеру
                {
                    // Випадкова літера від 'A' до 'Z'
                    symbolToDraw = (char)rand.Next('A', 'Z' + 1);
                }
                else // 30% шанс на спецсимвол граматики
                {
                    string grammarChars = "+-*/=>S";
                    symbolToDraw = grammarChars[rand.Next(grammarChars.Length)];
                }

                Console.Write(symbolToDraw);

                if (rand.Next(0, 10) > 8) Thread.Sleep(1);
            }

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(@"
   _____  _____           __  __ __  __          _____ 
  / ____||  __ \    /\   |  \/  |  \/  |   /\   |  __ \
 | |  __ | |__) |  /  \  | \  / | \  / |  /  \  | |__) |
 | | |_ ||  _  /  / /\ \ | |\/| | |\/| | / /\ \ |  _  / 
 | |__| || | \ \ / ____ \| |  | | |  | |/ ____ \| | \ \ 
  \_____||_|  \_/_/    \_\_|  |_|_|  |_/_/    \_\_|  \_\ ");
            Console.ResetColor();
            Console.WriteLine("\n\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
            Console.CursorVisible = true;
        }

        // === ФІНАЛ: ЯЛИНКА ТА СНІГОВИК ===
        static void ShowHolidayEnding()
        {
            Console.Clear();
            Console.CursorVisible = false;

            int centerY = Console.WindowHeight / 2 - 5;
            int centerX = Console.WindowWidth / 2;

            int treeX = centerX - 20;
            int snowX = centerX + 10;

            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(centerX - 10, centerY - 10);
            Console.WriteLine("РОБОТУ ЗАВЕРШЕНО. ВЕСЕЛИХ СВЯТ!");

            int frame = 0;

            while (true)
            {
                if (Console.KeyAvailable) break;

                DrawBigTree(treeX, centerY - 4, frame);
                DrawStaticSnowman(snowX, centerY, frame);

                frame++;
                Thread.Sleep(300);
            }

            Console.ResetColor();
            Console.SetCursorPosition(0, centerY + 15);
            Console.CursorVisible = true;
        }

        static void DrawBigTree(int x, int y, int frame)
        {
            string[] bigTree = {
                "         * ",
                "        / \\        ",
                "       /   \\       ",
                "      /     \\      ",
                "     /_ _ _ _\\     ",
                "       /   \\       ",
                "      /     \\      ",
                "     /       \\     ",
                "    /_________\\    ",
                "      /     \\      ",
                "     /       \\     ",
                "    /         \\    ",
                "   /___________\\   ",
                "       |___|       "
            };

            Console.ForegroundColor = ConsoleColor.Green;
            for (int i = 0; i < bigTree.Length; i++)
            {
                DrawAt(x, y + i, bigTree[i]);
            }

            DrawAt(x + 9, y, "*", ConsoleColor.Yellow);

            if (frame % 2 == 0)
            {
                DrawAt(x + 9, y + 2, "o", ConsoleColor.Red);
                DrawAt(x + 7, y + 3, "+", ConsoleColor.Yellow);
                DrawAt(x + 11, y + 3, "+", ConsoleColor.Yellow);
                DrawAt(x + 9, y + 6, "@", ConsoleColor.Cyan);
                DrawAt(x + 6, y + 7, "*", ConsoleColor.White);
                DrawAt(x + 12, y + 7, "*", ConsoleColor.White);
                DrawAt(x + 5, y + 11, "o", ConsoleColor.Magenta);
                DrawAt(x + 9, y + 11, "o", ConsoleColor.Red);
                DrawAt(x + 13, y + 11, "o", ConsoleColor.Magenta);
            }
            else
            {
                DrawAt(x + 9, y + 3, "*", ConsoleColor.White);
                DrawAt(x + 8, y + 6, "o", ConsoleColor.Red);
                DrawAt(x + 10, y + 6, "o", ConsoleColor.Red);
                DrawAt(x + 7, y + 10, "+", ConsoleColor.Yellow);
                DrawAt(x + 11, y + 10, "+", ConsoleColor.Yellow);
                DrawAt(x + 4, y + 12, "@", ConsoleColor.Cyan);
                DrawAt(x + 9, y + 10, "@", ConsoleColor.Cyan);
                DrawAt(x + 14, y + 12, "@", ConsoleColor.Cyan);
            }
        }

        static void DrawStaticSnowman(int x, int y, int frame)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            DrawAt(x, y, "      _==_       ");
            if (frame % 2 == 0)
            {
                DrawAt(x, y + 1, "     ( ^.^ )     ");
                DrawAt(x, y + 2, "    /(  :  )\\    ");
            }
            else
            {
                DrawAt(x, y + 1, "     ( ^.- )     ");
                DrawAt(x, y + 2, "   --(  :  )/    ");
            }
            DrawAt(x, y + 3, "    (_______)    ");
        }

        static void DrawAt(int x, int y, string text, ConsoleColor color = ConsoleColor.Gray)
        {
            try
            {
                if (x >= 0 && x < Console.WindowWidth && y >= 0 && y < Console.WindowHeight)
                {
                    Console.SetCursorPosition(x, y);
                    if (color != ConsoleColor.Gray) Console.ForegroundColor = color;
                    Console.Write(text);
                }
            }
            catch { }
        }
    }
}