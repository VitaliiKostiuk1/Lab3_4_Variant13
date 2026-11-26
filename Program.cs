using System.Text;
using Lab3_4_Variant13.Delegates;
using Lab3_4_Variant13.Events;

namespace Lab3_4_Variant13
{
    /// <summary>
    /// Лабораторна робота 3.4 «Створення та використання делегатів, подій та лямбда-виразів».
    /// Варіант 13:
    ///   метод для виклику через делегат — визначення, яких символів (літер чи цифр) у рядку більше;
    ///   клас — Список: ініціалізація списку, розміщення та видалення даних зі списку;
    ///   подія — Очищення списку.
    /// </summary>
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            // На Windows для коректного введення кирилиці з консолі
            if (OperatingSystem.IsWindows())
                Console.InputEncoding = Encoding.Unicode;

            Task1_Delegates();
            Task2And3_Events();

            if (!Console.IsInputRedirected)
            {
                Console.WriteLine();
                Console.WriteLine("Натисніть будь-яку клавішу для завершення...");
                Console.ReadKey(true);
            }
        }

        // =====================================================================
        // ЗАВДАННЯ 1. Делегат + іменований метод, анонімний метод і лямбда-вираз
        // =====================================================================
        static void Task1_Delegates()
        {
            PrintHeader("ЗАВДАННЯ 1. Делегати, анонімні методи, лямбда-вирази");

            // 1) Делегат на ІМЕНОВАНИЙ метод (повна та скорочена форми створення)
            CharAnalyzer byMethod = new CharAnalyzer(SymbolAnalyzer.CompareLettersAndDigits);
            CharAnalyzer byMethodShort = SymbolAnalyzer.CompareLettersAndDigits; // те саме, скорочений запис

            // 2) Делегат на АНОНІМНИЙ метод: тіло методу записано прямо в місці створення делегата
            CharAnalyzer byAnonymous = delegate (string text)
            {
                int letters = 0;
                int digits = 0;

                if (text != null)
                {
                    foreach (char c in text)
                    {
                        if (char.IsLetter(c)) letters++;
                        else if (char.IsDigit(c)) digits++;
                    }
                }

                return SymbolAnalyzer.FormatResult(letters, digits);
            };

            // 3) Делегат на ЛЯМБДА-ВИРАЗ (тип параметра text виводиться з типу делегата)
            CharAnalyzer byLambda = text =>
                SymbolAnalyzer.FormatResult(
                    text?.Count(char.IsLetter) ?? 0,   // LINQ: кількість літер
                    text?.Count(char.IsDigit) ?? 0);   // LINQ: кількість цифр

            // Тестові рядки + рядок користувача
            var samples = new List<string>
            {
                "abc123de",
                "2026-11-26 Kyiv",
                "a1b2c3",
                "Лабораторна 3.4",
                "!!! ???"
            };

            Console.Write("Введіть свій рядок для аналізу (Enter — пропустити): ");
            string userInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(userInput))
                samples.Add(userInput);

            foreach (string s in samples)
            {
                Console.WriteLine();
                Console.WriteLine($"Рядок: \"{s}\"");
                // Делегат передається в інший метод як параметр
                RunAnalyzer("іменований метод   ", byMethod, s);
                RunAnalyzer("анонімний метод    ", byAnonymous, s);
                RunAnalyzer("лямбда-вираз       ", byLambda, s);
            }

            // Явний виклик через Invoke і перевірка, що обидві форми створення еквівалентні
            Console.WriteLine();
            Console.WriteLine($"Виклик через Invoke(): {byMethodShort.Invoke("x9y8z7w")}");
            Console.WriteLine($"Метод, на який посилається делегат: {byMethod.Method.Name}");

            // Мультиадресний делегат: в одному списку викликів кілька методів
            Console.WriteLine();
            Console.WriteLine("Мультиадресний делегат TextReport:");
            TextReport report = t => Console.WriteLine($"  1) Рядок: \"{t}\"");
            report += t => Console.WriteLine($"  2) Довжина: {t.Length}");
            report += delegate (string t) { Console.WriteLine($"  3) Результат: {byLambda(t)}"); };
            report("Group B-F2-25-1, 2026");
            Console.WriteLine($"  Методів у списку викликів: {report.GetInvocationList().Length}");

            // Побічний ефект лямбди: захоплення (замикання) зовнішньої змінної
            Console.WriteLine();
            int callCounter = 0;
            CharAnalyzer countingAnalyzer = t =>
            {
                callCounter++;               // змінюється змінна, оголошена ПОЗА лямбдою
                return byMethod(t);
            };
            countingAnalyzer("abc");
            countingAnalyzer("123");
            Console.WriteLine($"Замикання: лямбда змінила зовнішню змінну callCounter = {callCounter}");
        }

        /// <summary>Метод, який приймає делегат як параметр і викликає його.</summary>
        static void RunAnalyzer(string title, CharAnalyzer analyzer, string text)
        {
            Console.WriteLine($"  {title}: {analyzer(text)}");
        }

        // =====================================================================
        // ЗАВДАННЯ 2–3. Компонент «Список» з подією «Очищення списку»
        // =====================================================================
        static void Task2And3_Events()
        {
            PrintHeader("ЗАВДАННЯ 2–3. Клас «Список» і подія «Очищення списку»");

            // Об'єкти-підписники (класи з методами-обробниками)
            var notifier = new ConsoleNotifier();
            var logger = new ClearHistoryLogger();

            // ---------- Список цілих чисел ----------
            var numbers = new MyList<int>("Список чисел", new[] { 10, 20, 30 }); // ініціалізація
            notifier.Subscribe(numbers);
            logger.Subscribe(numbers);

            Console.WriteLine($"Після ініціалізації:   {numbers}");
            numbers.Add(40);
            numbers.Insert(1, 15);
            numbers.AddFirst(5);
            Console.WriteLine($"Після розміщення:      {numbers}");
            numbers.Remove(15);
            numbers.RemoveAt(0);
            Console.WriteLine($"Після видалення:       {numbers}");

            Console.WriteLine();
            Console.WriteLine("Виклик numbers.Clear():");
            numbers.Clear();                     // -> подія ListCleared (причина: Clear())

            Console.WriteLine();
            Console.WriteLine("Повторний виклик numbers.Clear() (список уже порожній — події немає):");
            numbers.Clear();
            Console.WriteLine("  ...жоден обробник не викликався.");

            try
            {
                numbers.RemoveFirst();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Спроба RemoveFirst() з порожнього списку: {ex.Message}");
            }

            // ---------- Список рядків ----------
            Console.WriteLine();
            var students = new MyList<string>("Список студентів");
            students.Initialize("Іван", "Олена", "Петро");
            notifier.Subscribe(students);
            logger.Subscribe(students);

            // Третій обробник — лямбда-вираз (підписка без окремого класу)
            students.ListCleared += (sender, e) =>
                Console.WriteLine($"  [лямбда-обробник] \"{e.ListName}\" порожній — його можна заповнити знову.");

            Console.WriteLine($"Після ініціалізації:   {students}");
            students.Remove("Олена");
            Console.WriteLine($"Remove(\"Олена\"):       {students}");
            string first = students.RemoveFirst();
            Console.WriteLine($"RemoveFirst() -> {first}:  {students}");

            Console.WriteLine();
            Console.WriteLine("Remove(\"Петро\") — видаляємо останній елемент:");
            students.Remove("Петро");            // -> подія ListCleared (причина: останній елемент)

            // Скасування підписки
            Console.WriteLine();
            Console.WriteLine("ConsoleNotifier відписується від списку студентів (-=).");
            notifier.Unsubscribe(students);
            students.Initialize("Марія");
            Console.WriteLine($"Після ініціалізації:   {students}");
            Console.WriteLine("RemoveAt(0):");
            students.RemoveAt(0);                // спрацюють лише logger і лямбда-обробник

            Console.WriteLine();
            logger.PrintLog();
        }

        static void PrintHeader(string title)
        {
            Console.WriteLine();
            Console.WriteLine(new string('=', 70));
            Console.WriteLine(title);
            Console.WriteLine(new string('=', 70));
        }
    }
}
