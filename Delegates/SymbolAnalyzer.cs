namespace Lab3_4_Variant13.Delegates
{
    /// <summary>
    /// ЗАВДАННЯ 1. Опис делегата.
    /// Делегат CharAnalyzer може посилатися на будь-який метод,
    /// який приймає рядок і повертає рядок (результат аналізу).
    /// Компілятор перетворює це оголошення на клас, похідний від System.MulticastDelegate.
    /// </summary>
    public delegate string CharAnalyzer(string text);

    /// <summary>
    /// Делегат без значення, що повертається, — для демонстрації мультиадресного делегата
    /// (кілька методів в одному списку викликів).
    /// </summary>
    public delegate void TextReport(string text);

    /// <summary>
    /// Клас з іменованим (звичайним) методом для варіанту 13:
    /// «Визначення, яких символів (літер чи цифр) у рядку більше».
    /// </summary>
    public static class SymbolAnalyzer
    {
        /// <summary>
        /// Підраховує кількість літер і цифр у рядку.
        /// </summary>
        public static (int Letters, int Digits) Count(string text)
        {
            int letters = 0;
            int digits = 0;

            if (string.IsNullOrEmpty(text))
                return (0, 0);

            foreach (char c in text)
            {
                if (char.IsLetter(c)) letters++;      // латиниця, кирилиця тощо
                else if (char.IsDigit(c)) digits++;   // 0..9
            }

            return (letters, digits);
        }

        /// <summary>
        /// Формує текстовий результат порівняння.
        /// Спільний метод, щоб іменований метод, анонімний метод і лямбда
        /// виводили результат в однаковому форматі.
        /// </summary>
        public static string FormatResult(int letters, int digits)
        {
            if (letters == 0 && digits == 0)
                return "у рядку немає ні літер, ні цифр";

            if (letters > digits)
                return $"літер більше (літер: {letters}, цифр: {digits})";

            if (digits > letters)
                return $"цифр більше (літер: {letters}, цифр: {digits})";

            return $"літер і цифр порівну (по {letters})";
        }

        /// <summary>
        /// ІМЕНОВАНИЙ метод, сигнатура якого збігається з делегатом CharAnalyzer:
        /// string (string). Саме тому його можна присвоїти змінній типу CharAnalyzer.
        /// </summary>
        public static string CompareLettersAndDigits(string text)
        {
            var (letters, digits) = Count(text);
            return FormatResult(letters, digits);
        }
    }
}
