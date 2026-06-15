using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace CustomControlsWPF
{
    /// <summary>
    /// Хранит данные из таблиц типа DbSet.
    /// </summary>
    public class TableData
    {
        #region Поля
        private ObservableCollection<object> itemsAll = new ObservableCollection<object>();
        private ObservableCollection<object> sourceItems = new ObservableCollection<object>();
        #endregion

        #region Свойства
        /// <summary>
        /// Получает или задает заголовок таблицы.
        /// </summary>
        public String Title
        {
            set; get;
        }
        /// <summary>
        /// Получает или задает отображаемый заголовок таблицы.
        /// </summary>
        public String TitleDisplay
        {
            set; get;
        }

        /// <summary>
        /// Получает или задает тип элементов, которые хранятся в коллекции.
        /// </summary>
        public Type ItemsType
        {
            set; get;
        }
        /// <summary>
        /// Получает или задает имена колонок таблицы.
        /// </summary>
        public List<string> ColumnNames
        {
            get; set;
        }
        /// <summary>
        /// Получает или задает отображаемые колонки таблицы.
        /// </summary>
        public List<string> DisplayColumnNames
        {
            get; set;
        }
        /// <summary>
        /// Получает или задает коллекцию всех элементов.
        /// </summary>
        public ObservableCollection<object> ItemsAll
        {
            get => this.itemsAll;
            set
            {
                this.itemsAll = value ?? new ObservableCollection<object>();
                this.sourceItems = new ObservableCollection<object>(this.itemsAll);
            }
        }
        #endregion

        #region Методы
        // Получение элементов указанной страницы из коллекции ItemsAll.
        // Нумерация страниц начинается с 1.
        /// <summary>
        /// Получает элементы указанной страницы из коллекции ItemsAll.
        /// </summary>
        /// <param name="pageNumber">Номер страницы (начиная с 1).</param>
        /// <param name="itemsPerPage">Количество элементов на странице.</param>
        /// <returns>Коллекция элементов страницы.</returns>
        public IEnumerable GetPage(int pageNumber, int itemsPerPage)
        {
            ValidatePaging(pageNumber, itemsPerPage);

            return this.ItemsAll
                .Skip((pageNumber - 1) * itemsPerPage)
                .Take(itemsPerPage)
                .ToList();
        }

        /// <summary>
        /// Получает количество строк в коллекции ItemsAll.
        /// </summary>
        /// <returns>Количество строк.</returns>
        public int GetRowsCount()
        {
            return this.ItemsAll.Count;
        }

        /// <summary>
        /// Проверяет, существует ли указанная страница.
        /// </summary>
        /// <param name="pageNumber">Номер страницы (начиная с 1).</param>
        /// <param name="itemsPerPage">Количество элементов на странице.</param>
        /// <returns>True, если страница существует, иначе False.</returns>
        public bool HasPage(int pageNumber, int itemsPerPage)
        {
            ValidatePaging(pageNumber, itemsPerPage);

            return this.ItemsAll.Skip((pageNumber - 1) * itemsPerPage).Any();
        }

        // Метод фильтрации элементов по определенному условию. Вы можете его изменить под ваши нужды.
        /// <summary>
        /// Применяет фильтр к элементам коллекции на основе заданного условия.
        /// </summary>
        /// <param name="filterCriteria">Условие фильтрации.</param>
        public void ApplyFilter(Predicate<object> filterCriteria)
        {
            if (filterCriteria == null)
            {
                throw new ArgumentNullException(nameof(filterCriteria));
            }

            var filtered = new ObservableCollection<object>();

            foreach (object item in this.sourceItems)
            {
                if (filterCriteria(item))
                {
                    filtered.Add(item);
                }
            }

            this.itemsAll = filtered;
        }

        /// <summary>
        /// Сбрасывает фильтр и возвращает все элементы в коллекцию.
        /// </summary>
        public void ResetFilter()
        {
            this.itemsAll = new ObservableCollection<object>(this.sourceItems);
        }

        /// <summary>
        /// Добавляет коллекцию элементов к существующей коллекции ItemsAll.
        /// </summary>
        /// <param name="items">Коллекция элементов для добавления.</param>
        public void AddRange(IEnumerable items)
        {
            if (items == null)
            {
                throw new ArgumentNullException(nameof(items));
            }

            foreach (object item in items)
            {
                this.sourceItems.Add(item);
            }

            this.ResetFilter();
        }

        /// <summary>
        /// Заменяет элемент в коллекции ItemsAll на основе идентификатора id.
        /// </summary>
        /// <param name="newItem">Новый элемент, который следует вставить вместо существующего.</param>
        /// <exception cref="ArgumentException">Вызывается, если <paramref name="newItem"/> не содержит свойства id или если элемент с таким id не найден в коллекции.</exception>
        public void ReplaceItemById(object newItem)
        {
            if (newItem == null)
            {
                throw new ArgumentNullException(nameof(newItem));
            }

            System.Reflection.PropertyInfo idProperty = GetIdProperty(newItem.GetType()) ?? throw new ArgumentException("Объект не содержит свойства id.");

            // Получаем значение id для нового элемента
            object newId = idProperty.GetValue(newItem) ?? throw new ArgumentException("Значение id не может быть null.");

            object itemToReplace = this.ItemsAll.FirstOrDefault(item =>
                item != null && Equals(GetIdProperty(item.GetType())?.GetValue(item), newId)) ?? throw new ArgumentException($"Элемент с id = {newId} не найден.");

            int index = this.ItemsAll.IndexOf(itemToReplace);
            this.ItemsAll[index] = newItem;
            int sourceIndex = this.sourceItems.IndexOf(itemToReplace);
            if (sourceIndex >= 0)
            {
                this.sourceItems[sourceIndex] = newItem;
            }
        }

        /// <summary>
        /// Очищает коллекцию ItemsAll.
        /// </summary>
        public void Clear()
        {
            this.sourceItems.Clear();
            this.itemsAll.Clear();
        }

        /// <summary>
        /// Добавляет отображаемую колонку к коллекции DisplayColumnNames.
        /// </summary>
        /// <param name="columnName">Имя колонки для добавления.</param>
        public void AddDisplayColumn(string columnName)
        {
            if (!this.ColumnNames.Contains(columnName))
            {
                throw new ArgumentException($"Столбец с именем {columnName} отсутствует в данных.");
            }
            if (this.ColumnNames.Contains(columnName) && !this.DisplayColumnNames.Contains(columnName))
            {
                this.DisplayColumnNames.Add(columnName);
            }
        }

        /// <summary>
        /// Добавляет список отображаемых колонок к коллекции DisplayColumnNames.
        /// </summary>
        /// <param name="displayColumnNames">Список имен колонок для добавления.</param>
        public void AddDisplayColumns(List<string> displayColumnNames)
        {
            if (displayColumnNames == null)
            {
                throw new ArgumentNullException(nameof(displayColumnNames));
            }

            foreach (string item in displayColumnNames)
                this.AddDisplayColumn(item);
            //this.DisplayColumnNames = displayColumnNames.Where(c => ColumnNames.Contains(c)).ToList();
        }

        /// <summary>
        /// Устанавливает список отображаемых колонок в коллекцию DisplayColumnNames.
        /// </summary>
        /// <param name="displayColumnNames">Список имен колонок для установки.</param>
        public void SetDisplayColumns(List<string> displayColumnNames)
        {
            if (displayColumnNames == null)
            {
                throw new ArgumentNullException(nameof(displayColumnNames));
            }

            this.DisplayColumnNames.Clear();
            this.AddDisplayColumns(displayColumnNames);
        }

        /// <summary>
        /// Удаляет отображаемую колонку из коллекции DisplayColumnNames.
        /// </summary>
        /// <param name="columnName">Имя колонки для удаления.</param>
        public void RemoveDisplayColumn(string columnName)
        {
            if (this.DisplayColumnNames.Contains(columnName))
            {
                _ = this.DisplayColumnNames.Remove(columnName);
            }
        }

        private static void ValidatePaging(int pageNumber, int itemsPerPage)
        {
            if (pageNumber < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(pageNumber), "Номер страницы должен начинаться с 1.");
            }

            if (itemsPerPage < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(itemsPerPage), "Размер страницы должен быть положительным.");
            }
        }

        private static System.Reflection.PropertyInfo GetIdProperty(Type type)
        {
            return type.GetProperties()
                .FirstOrDefault(p => String.Equals(p.Name, "id", StringComparison.OrdinalIgnoreCase));
        }
        #endregion

        #region Конструкторы/Деструкторы
        // Конструктор
        /// <summary>
        /// Инициализирует новый экземпляр класса TableData с заданными параметрами.
        /// </summary>
        /// <param name="title">Заголовок таблицы.</param>
        /// <param name="titleDisplay">Отображаемый заголовок таблицы.</param>
        /// <param name="itemsType">Тип элементов, которые хранятся в коллекции.</param>
        /// <param name="columnNames">Имена колонок таблицы.</param>
        /// <param name="items">Коллекция элементов для инициализации. Может быть null.</param>
        public TableData(String title, String titleDisplay, Type itemsType, List<string> columnNames, ObservableCollection<object> items)
        {
            this.Title = title;
            this.TitleDisplay = titleDisplay;
            this.ItemsType = itemsType;
            this.ColumnNames = columnNames ?? throw new ArgumentNullException(nameof(columnNames));
            this.DisplayColumnNames = columnNames.Where(c => this.ColumnNames.Contains(c)).ToList();
            this.ItemsAll = items ?? new ObservableCollection<object>();
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса TableData с заданными параметрами.
        /// </summary>
        /// <param name="title">Заголовок таблицы.</param>
        /// <param name="titleDisplay">Отображаемый заголовок таблицы.</param>
        /// <param name="itemsType">Тип элементов, которые хранятся в коллекции.</param>
        /// <param name="columnNames">Имена колонок таблицы.</param>
        public TableData(String title, String titleDisplay, Type itemsType, List<string> columnNames) :
            this(title, titleDisplay, itemsType, columnNames, null)
        {

        }

        /// <summary>
        /// Инициализирует новый экземпляр класса TableData на основе существующего экземпляра.
        /// </summary>
        /// <param name="other">Существующий экземпляр класса TableData для копирования.</param>
        public TableData(TableData other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            this.Title = other.Title;
            this.TitleDisplay = other.TitleDisplay;
            this.ItemsType = other.ItemsType;

            // Копирование списка имен колонок
            this.ColumnNames = new List<string>(other.ColumnNames);
            this.DisplayColumnNames = new List<string>(other.DisplayColumnNames);

            // Копируем ссылки на строки: TableData не знает, как корректно клонировать произвольные модели.
            this.ItemsAll = new ObservableCollection<object>(other.ItemsAll);
        }

        #endregion

        #region Операторы

        #endregion

        #region Обработчики событий

        #endregion

    }
}
