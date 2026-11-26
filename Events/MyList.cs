using System.Collections;
using System.Text;

namespace Lab3_4_Variant13.Events
{
    /// <summary>
    /// ЗАВДАННЯ 2 (вимога на «відмінно», п. 2). КЛАС, У ЯКОМУ ГЕНЕРУЄТЬСЯ ПОДІЯ.
    /// Компонент багаторазового використання «Список» (однозв'язний список).
    /// Функціональність за варіантом 13: ініціалізація списку,
    /// розміщення (додавання/вставка) та видалення даних зі списку.
    /// Подія: «Очищення списку» — список став порожнім.
    /// Клас узагальнений (generic), тому його можна використовувати з будь-яким типом даних.
    /// </summary>
    public class MyList<T> : IEnumerable<T>
    {
        // Вузол однозв'язного списку
        private class Node
        {
            public T Value;
            public Node Next;

            public Node(T value)
            {
                Value = value;
            }
        }

        private Node _head;   // перший елемент
        private Node _tail;   // останній елемент (для швидкого додавання в кінець)
        private int _count;

        /// <summary>
        /// ЧЛЕН-ПОДІЯ. Використано наявний делегат бібліотеки FCL —
        /// узагальнений EventHandler&lt;TEventArgs&gt;, тобто сигнатура обробника:
        /// void Handler(object sender, ListClearedEventArgs e) — як у стандартних подіях .NET.
        /// Ключове слово event дозволяє зовнішньому коду лише підписуватися (+=)
        /// та відписуватися (-=), але не викликати подію і не присвоювати її (=).
        /// </summary>
        public event EventHandler<ListClearedEventArgs> ListCleared;

        /// <summary>Назва списку (щоб обробник знав, який саме список очищено).</summary>
        public string Name { get; }

        public int Count => _count;

        public bool IsEmpty => _count == 0;

        public MyList(string name)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Без назви" : name;
        }

        /// <summary>Конструктор з одночасною ініціалізацією списку.</summary>
        public MyList(string name, IEnumerable<T> items) : this(name)
        {
            Initialize(items);
        }

        // ================= ІНІЦІАЛІЗАЦІЯ =================

        /// <summary>
        /// Ініціалізація списку набором значень.
        /// Попередній вміст замінюється без генерації події,
        /// бо після ініціалізації список не порожній (це не «очищення» в сенсі події).
        /// </summary>
        public void Initialize(IEnumerable<T> items)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            _head = null;
            _tail = null;
            _count = 0;

            foreach (T item in items)
                Add(item);
        }

        /// <summary>Перевантаження для зручного виклику: list.Initialize(1, 2, 3).</summary>
        public void Initialize(params T[] items)
        {
            Initialize((IEnumerable<T>)items);
        }

        // ================= РОЗМІЩЕННЯ ДАНИХ =================

        /// <summary>Додавання елемента в кінець списку.</summary>
        public void Add(T value)
        {
            Node node = new Node(value);

            if (_head == null)
            {
                _head = node;
                _tail = node;
            }
            else
            {
                _tail.Next = node;
                _tail = node;
            }

            _count++;
        }

        /// <summary>Додавання елемента на початок списку.</summary>
        public void AddFirst(T value)
        {
            Node node = new Node(value);
            node.Next = _head;
            _head = node;

            if (_tail == null)
                _tail = node;

            _count++;
        }

        /// <summary>Вставка елемента за індексом (0..Count).</summary>
        public void Insert(int index, T value)
        {
            if (index < 0 || index > _count)
                throw new ArgumentOutOfRangeException(nameof(index), "Індекс поза межами списку.");

            if (index == 0)
            {
                AddFirst(value);
                return;
            }

            if (index == _count)
            {
                Add(value);
                return;
            }

            Node prev = GetNode(index - 1);
            Node node = new Node(value);
            node.Next = prev.Next;
            prev.Next = node;
            _count++;
        }

        // ================= ВИДАЛЕННЯ ДАНИХ =================

        /// <summary>Видалення першого входження значення. Повертає true, якщо елемент знайдено.</summary>
        public bool Remove(T value)
        {
            Node prev = null;
            Node current = _head;
            var comparer = EqualityComparer<T>.Default;

            while (current != null)
            {
                if (comparer.Equals(current.Value, value))
                {
                    Unlink(prev, current);
                    CheckBecameEmpty();
                    return true;
                }

                prev = current;
                current = current.Next;
            }

            return false;
        }

        /// <summary>Видалення елемента за індексом.</summary>
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= _count)
                throw new ArgumentOutOfRangeException(nameof(index), "Індекс поза межами списку.");

            Node prev = index == 0 ? null : GetNode(index - 1);
            Node current = prev == null ? _head : prev.Next;

            Unlink(prev, current);
            CheckBecameEmpty();
        }

        /// <summary>Видалення та повернення першого елемента.</summary>
        public T RemoveFirst()
        {
            if (_head == null)
                throw new InvalidOperationException("Список порожній.");

            T value = _head.Value;
            Unlink(null, _head);
            CheckBecameEmpty();
            return value;
        }

        /// <summary>
        /// Повне очищення списку. Якщо в списку були елементи — генерується подія ListCleared.
        /// </summary>
        public void Clear()
        {
            if (_count == 0)
                return; // список і так порожній — подія не потрібна

            int removed = _count;
            _head = null;
            _tail = null;
            _count = 0;

            OnListCleared(new ListClearedEventArgs(Name, removed, ClearReason.ClearCalled));
        }

        // ================= ГЕНЕРАЦІЯ ПОДІЇ =================

        /// <summary>
        /// МЕТОД, ЩО ВИКЛИКАЄ ПОДІЮ (стандартний шаблон .NET: protected virtual OnXxx).
        /// virtual — щоб похідні класи могли змінити поведінку.
        /// Оператор ?. — подію викликаємо лише тоді, коли є хоча б один підписник
        /// (інакше ListCleared == null і виникло б NullReferenceException).
        /// Перший аргумент this — об'єкт-ініціатор події (sender).
        /// </summary>
        protected virtual void OnListCleared(ListClearedEventArgs e)
        {
            ListCleared?.Invoke(this, e);
        }

        /// <summary>Після видалення одного елемента перевіряє, чи не став список порожнім.</summary>
        private void CheckBecameEmpty()
        {
            if (_count == 0)
                OnListCleared(new ListClearedEventArgs(Name, 1, ClearReason.LastItemRemoved));
        }

        // ================= ДОПОМІЖНІ МЕТОДИ =================

        /// <summary>Доступ до елемента за індексом.</summary>
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index), "Індекс поза межами списку.");
                return GetNode(index).Value;
            }
        }

        public bool Contains(T value)
        {
            var comparer = EqualityComparer<T>.Default;
            for (Node n = _head; n != null; n = n.Next)
                if (comparer.Equals(n.Value, value))
                    return true;
            return false;
        }

        private Node GetNode(int index)
        {
            Node current = _head;
            for (int i = 0; i < index; i++)
                current = current.Next;
            return current;
        }

        /// <summary>Від'єднує вузол current (prev — попередній вузол або null, якщо current — голова).</summary>
        private void Unlink(Node prev, Node current)
        {
            if (prev == null)
                _head = current.Next;
            else
                prev.Next = current.Next;

            if (current == _tail)
                _tail = prev;

            _count--;
        }

        public override string ToString()
        {
            if (_count == 0)
                return $"{Name}: [порожній]";

            var sb = new StringBuilder();
            sb.Append($"{Name} ({_count}): [");
            for (Node n = _head; n != null; n = n.Next)
            {
                sb.Append(n.Value);
                if (n.Next != null) sb.Append(", ");
            }
            sb.Append(']');
            return sb.ToString();
        }

        // Реалізація IEnumerable<T> — щоб список можна було обходити через foreach
        public IEnumerator<T> GetEnumerator()
        {
            for (Node n = _head; n != null; n = n.Next)
                yield return n.Value;
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
