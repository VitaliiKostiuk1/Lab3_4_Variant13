namespace Lab3_4_Variant13.Events
{
    /// <summary>
    /// Причина, через яку список став порожнім.
    /// </summary>
    public enum ClearReason
    {
        /// <summary>Явно викликано метод Clear().</summary>
        ClearCalled,

        /// <summary>Видалено останній елемент списку (Remove / RemoveAt / RemoveFirst).</summary>
        LastItemRemoved
    }

    /// <summary>
    /// ЗАВДАННЯ 2 (вимога на «відмінно», п. 1). КЛАС-АРГУМЕНТ ПОДІЇ.
    /// За стандартом .NET аргументи події успадковуються від System.EventArgs.
    /// Передає обробникам інформацію про подію «Очищення списку».
    /// Властивості тільки для читання — обробник не може змінити дані події.
    /// </summary>
    public class ListClearedEventArgs : EventArgs
    {
        /// <summary>Назва списку, який було очищено.</summary>
        public string ListName { get; }

        /// <summary>Скільки елементів було видалено під час очищення.</summary>
        public int RemovedCount { get; }

        /// <summary>Причина очищення.</summary>
        public ClearReason Reason { get; }

        /// <summary>Час, коли список став порожнім.</summary>
        public DateTime ClearedAt { get; }

        public ListClearedEventArgs(string listName, int removedCount, ClearReason reason)
        {
            ListName = listName;
            RemovedCount = removedCount;
            Reason = reason;
            ClearedAt = DateTime.Now;
        }

        /// <summary>Опис причини українською для виведення в консоль.</summary>
        public string ReasonText =>
            Reason == ClearReason.ClearCalled
                ? "викликано метод Clear()"
                : "видалено останній елемент";
    }
}
