using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Data;

namespace Logger
{
    #region Логгер сообщений
    /// <summary>
    /// Лог для отладочных сообщений или событий программы.
    /// </summary>
    public class Log
    {
        #region Поля
        /// <summary>
        /// Сообщения.
        /// </summary>
        private readonly ObservableCollection<LogMessage> messages;

        /// <summary>
        /// Объект синхронизации для доступа к коллекции сообщений.
        /// </summary>
        private readonly object syncRoot = new object();

        /// <summary>
        /// Запоминает, изменялась коллекция или нет.
        /// </summary>
        private bool isChanged;
        #endregion

        #region Свойства
        /// <summary>
        /// Сообщения.
        /// </summary>
        public ObservableCollection<LogMessage> Messages => this.messages;

        /// <summary>
        /// Таблица с сообщениями.
        /// </summary>
        public DataTable Table => this.ToTable();

        /// <summary>
        /// Получает текущее число сообщений.
        /// </summary>
        public int MessagesCount => this.messages.Count;

        /// <summary>
        /// Указывает, добавлялись или удалялись ли сообщения.
        /// </summary>
        public bool IsChanged => this.isChanged;
        #endregion

        #region Методы
        /// <summary>
        /// Добавляет сообщение в лог.
        /// </summary>
        /// <param name="message">Сообщение.</param>
        public void Add(string message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message), "Передано пустое сообщение.");
            }

            this.Add(new LogMessage(message, string.Empty, MessageType.Message, DateTime.Now));
        }

        /// <summary>
        /// Добавляет сообщение указанного типа в лог.
        /// </summary>
        /// <param name="message">Сообщение.</param>
        /// <param name="messageType">Тип.</param>
        public void Add(string message, MessageType messageType)
        {
            this.Add(new LogMessage(text: message, type: messageType));
        }

        /// <summary>
        /// Добавляет сообщения в лог.
        /// </summary>
        /// <param name="messages">Сообщения.</param>
        public void Add(IEnumerable<string> messages)
        {
            if (messages == null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            foreach (string message in messages)
            {
                this.Add(message);
            }
        }

        /// <summary>
        /// Добавляет сообщения в лог.
        /// </summary>
        /// <param name="messages">Сообщения.</param>
        public void Add(IEnumerable<LogMessage> messages)
        {
            if (messages == null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            foreach (LogMessage message in messages)
            {
                this.Add(message);
            }
        }

        /// <summary>
        /// Добавляет форматированное сообщение.
        /// </summary>
        /// <param name="format">Формат.</param>
        /// <param name="args">Аргументы формата.</param>
        public void Add(string format, params object[] args)
        {
            this.Add(String.Format(format, args));
        }

        /// <summary>
        /// Добавляет сообщение в лог.
        /// </summary>
        /// <param name="message">Сообщение.</param>
        public void Add(LogMessage message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message), "Передано пустое сообщение.");
            }

            lock (this.syncRoot)
            {
                this.messages.Add(message);
            }
        }

        /// <summary>
        /// Очищает лог.
        /// </summary>
        public void Clear()
        {
            lock (this.syncRoot)
            {
                this.messages.Clear();
            }
        }

        /// <summary>
        /// Сбрасывает флаг изменений после обработки новых сообщений.
        /// </summary>
        public void AcceptChanges()
        {
            this.isChanged = false;
        }

        /// <summary>
        /// Получает лог в качестве таблицы.
        /// Столбцы: дата сообщения, текст, описание, тип.
        /// </summary>
        /// <returns>Таблица сообщений.</returns>
        public DataTable ToTable()
        {
            var dataTable = new DataTable();
            _ = dataTable.Columns.Add("Дата сообщения");
            _ = dataTable.Columns.Add("Текст");
            _ = dataTable.Columns.Add("Описание");
            _ = dataTable.Columns.Add("Тип");

            lock (this.syncRoot)
            {
                foreach (LogMessage message in this.messages)
                {
                    _ = dataTable.Rows.Add(new object[] { message.CreateDate, message.Text, message.Description, message.Type });
                }
            }

            return dataTable;
        }
        #endregion

        #region Конструкторы/Деструкторы
        /// <summary>
        /// Создает лог с пустыми сообщениями.
        /// </summary>
        public Log() : this(new ObservableCollection<LogMessage>())
        {
        }

        /// <summary>
        /// Создает лог с указанными сообщениями.
        /// </summary>
        /// <param name="messages">Сообщения.</param>
        public Log(ObservableCollection<LogMessage> messages)
        {
            this.messages = messages ?? throw new ArgumentNullException(nameof(messages));
            this.messages.CollectionChanged += this.MessagesCollectionChanged;
        }

        /// <summary>
        /// Создает лог с указанными сообщениями.
        /// </summary>
        /// <param name="messages">Сообщения.</param>
        public Log(List<LogMessage> messages) : this(new ObservableCollection<LogMessage>())
        {
            this.Add(messages);
        }
        #endregion

        #region Операторы
        #endregion

        #region Обработчики событий
        private void MessagesCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            this.isChanged = true;
        }
        #endregion
    }
    #endregion
}
