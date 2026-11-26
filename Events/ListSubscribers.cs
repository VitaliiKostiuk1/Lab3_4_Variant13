namespace Lab3_4_Variant13.Events
{
    /// <summary>
    /// ЗАВДАННЯ 3 (вимога на «відмінно», п. 3–4). КЛАС З МЕТОДОМ-ОБРОБНИКОМ ПОДІЇ.
    /// Реакція додатка на подію — повідомлення користувачеві в консолі.
    /// </summary>
    public class ConsoleNotifier
    {
        /// <summary>Підписка на подію будь-якого списку MyList&lt;T&gt;.</summary>
        public void Subscribe<T>(MyList<T> list)
        {
            list.ListCleared += OnListCleared;
        }

        /// <summary>Скасування підписки.</summary>
        public void Unsubscribe<T>(MyList<T> list)
        {
            list.ListCleared -= OnListCleared;
        }

        /// <summary>
        /// МЕТОД-ОБРОБНИК. Сигнатура як у стандартних подіях .NET Framework:
        ///   sender — об'єкт-ініціатор події (список, який очистився);
        ///   e      — аргумент події з додатковою інформацією.
        /// </summary>
        public void OnListCleared(object sender, ListClearedEventArgs e)
        {
            ConsoleColor old = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("  [ConsoleNotifier] УВАГА! Список очищено.");
            Console.WriteLine($"     Ініціатор (sender): {sender.GetType().Name} -> {sender}");
            Console.WriteLine($"     Назва списку:       {e.ListName}");
            Console.WriteLine($"     Причина:            {e.ReasonText}");
            Console.WriteLine($"     Видалено елементів: {e.RemovedCount}");
            Console.WriteLine($"     Час:                {e.ClearedAt:HH:mm:ss}");

            Console.ForegroundColor = old;
        }
    }

    /// <summary>
    /// Другий клас-підписник: веде журнал (історію) очищень.
    /// Демонструє, що на одну подію може бути підписано кілька обробників (мультиадресність).
    /// </summary>
    public class ClearHistoryLogger
    {
        private readonly List<string> _log = new List<string>();

        public IReadOnlyList<string> Log => _log;

        public void Subscribe<T>(MyList<T> list)
        {
            list.ListCleared += OnListCleared;
        }

        public void Unsubscribe<T>(MyList<T> list)
        {
            list.ListCleared -= OnListCleared;
        }

        /// <summary>МЕТОД-ОБРОБНИК зі стандартною сигнатурою (object sender, TEventArgs e).</summary>
        public void OnListCleared(object sender, ListClearedEventArgs e)
        {
            string entry = $"{e.ClearedAt:HH:mm:ss} | {e.ListName} | {e.ReasonText} | " +
                           $"видалено: {e.RemovedCount} | тип ініціатора: {sender.GetType().Name}";
            _log.Add(entry);
            Console.WriteLine($"  [ClearHistoryLogger] Запис №{_log.Count} додано до журналу.");
        }

        public void PrintLog()
        {
            Console.WriteLine("Журнал очищень списків:");
            if (_log.Count == 0)
            {
                Console.WriteLine("  (порожній)");
                return;
            }

            for (int i = 0; i < _log.Count; i++)
                Console.WriteLine($"  {i + 1}. {_log[i]}");
        }
    }
}
