using System;
using System.Collections.Generic;
using System.Data;
using System.Xml;

namespace TextAnalyzer
{
    public class Analyzer
    {
        #region Поля
        private static readonly List<string> DefaultDelimiters = new List<string>
        {
            " ",
            "\t",
            "\r",
            "\n",
            ".",
            ",",
            ";",
            ":",
            "!",
            "?",
            "\"",
            "'",
            "(",
            ")",
            "[",
            "]",
            "{",
            "}",
            "-",
            "—"
        };
        #endregion

        #region Свойства
        #endregion

        #region Методы
        /// <summary>
        /// Получает список слов в тексте с разделителями по умолчанию.
        /// </summary>
        /// <param name="text">Исходный текст.</param>
        /// <returns>Словарь слов и количества вхождений.</returns>
        public Dictionary<string, AnalyzerItem> GetWordsList(string text)
        {
            return this.GetWordsList(text, new List<string>(DefaultDelimiters), new Dictionary<string, List<string>>());
        }

        /// <summary>
        /// Получает список слов в тексте в виде словаря.
        /// Ключом является слово, а значением - число вхождений слова в тексте.
        /// </summary>
        /// <param name="text">Исходный текст.</param>
        /// <param name="delimiters">Разделители слов.</param>
        /// <param name="wordForms">Словарь базовых слов и их словоформ.</param>
        /// <returns>Словарь слов и количества вхождений.</returns>
        public Dictionary<string, AnalyzerItem> GetWordsList(string text, List<string> delimiters, Dictionary<string, List<string>> wordForms)
        {
            if (String.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException("Не указан текст для составления словаря.", nameof(text));
            }

            if (delimiters == null)
            {
                throw new ArgumentNullException(nameof(delimiters), "Не указан список разделителей.");
            }

            if (wordForms == null)
            {
                throw new ArgumentNullException(nameof(wordForms), "Не передан словарь со склонениями слов.");
            }

            var result = new Dictionary<string, AnalyzerItem>();
            string[] words = text.Split(delimiters.ToArray(), StringSplitOptions.RemoveEmptyEntries);

            #region Инверсия словаря к виду склонение - базовое слово
            var wordFormsInversed = new Dictionary<string, string>();
            foreach (KeyValuePair<string, List<string>> baseWordItem in wordForms)
            {
                string baseWord = this.NormalizeWord(baseWordItem.Key);
                if (String.IsNullOrEmpty(baseWord))
                {
                    continue;
                }

                if (!wordFormsInversed.ContainsKey(baseWord))
                {
                    wordFormsInversed.Add(baseWord, baseWord);
                }

                if (baseWordItem.Value == null)
                {
                    continue;
                }

                foreach (string declinationWord in baseWordItem.Value)
                {
                    string normalizedDeclination = this.NormalizeWord(declinationWord);
                    if (String.IsNullOrEmpty(normalizedDeclination))
                    {
                        continue;
                    }

                    if (!wordFormsInversed.ContainsKey(normalizedDeclination))
                    {
                        wordFormsInversed.Add(normalizedDeclination, baseWord);
                    }
                }
            }
            #endregion

            foreach (string word in words)
            {
                string currentWord = this.NormalizeWord(word);
                if (String.IsNullOrEmpty(currentWord))
                {
                    continue;
                }

                if (wordFormsInversed.TryGetValue(currentWord, out string baseWord))
                {
                    currentWord = baseWord;
                }

                if (result.ContainsKey(currentWord))
                {
                    result[currentWord].Occurrences++;
                }
                else
                {
                    result[currentWord] = new AnalyzerItem(key: currentWord, value: currentWord, occurrences: 1);
                }
            }

            return result;
        }

        /// <summary>
        /// Получает табличное представление словаря слов.
        /// </summary>
        /// <param name="dictionary">Словарь слов.</param>
        /// <param name="isShowKey">Показывать технический ключ слова.</param>
        /// <returns>Таблица слов.</returns>
        public DataTable ToTable(Dictionary<string, AnalyzerItem> dictionary, bool isShowKey = false)
        {
            if (dictionary == null)
            {
                throw new ArgumentNullException(nameof(dictionary));
            }

            var dataTable = new DataTable();
            if (isShowKey)
            {
                _ = dataTable.Columns.Add("Ключ");
            }

            _ = dataTable.Columns.Add("Слово");
            _ = dataTable.Columns.Add("Число вхождений в тексте");

            foreach (KeyValuePair<string, AnalyzerItem> item in dictionary)
            {
                if (isShowKey)
                {
                    _ = dataTable.Rows.Add(new string[] { item.Value.Key, item.Value.Value, item.Value.Occurrences.ToString() });
                }
                else
                {
                    _ = dataTable.Rows.Add(new string[] { item.Value.Value, item.Value.Occurrences.ToString() });
                }
            }

            return dataTable;
        }

        /// <summary>
        /// Выделяет склонения слов из указанного корпуса языка.
        /// Корпус русского языка можно взять здесь:
        /// http://opencorpora.org/?page=downloads
        /// </summary>
        /// <param name="path">Путь до XML файла.</param>
        /// <returns>Словарь базовых слов и их словоформ.</returns>
        public Dictionary<string, List<string>> GetWordsForm(string path)
        {
            if (String.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Не указан путь к XML-файлу.", nameof(path));
            }

            var doc = new XmlDocument();
            doc.Load(path);
            XmlNodeList list = doc.SelectNodes("annotation/text/paragraphs/paragraph/sentence/tokens/token");
            var wordsForms = new Dictionary<string, List<string>>();

            if (list == null)
            {
                return wordsForms;
            }

            foreach (XmlNode node in list)
            {
                XmlNode subNode = node.SelectSingleNode("tfr/v/l");
                if (subNode != null && node.Attributes?["text"] != null && subNode.Attributes?["t"] != null)
                {
                    string currentStr = node.Attributes["text"].Value;
                    string baseStr = subNode.Attributes["t"].Value;
                    if (!wordsForms.ContainsKey(baseStr))
                    {
                        wordsForms[baseStr] = new List<string>();
                    }

                    if (!wordsForms[baseStr].Contains(currentStr))
                    {
                        wordsForms[baseStr].Add(currentStr);
                    }
                }
            }

            return wordsForms;
        }

        private string NormalizeWord(string word)
        {
            return word?.Trim().ToLowerInvariant() ?? string.Empty;
        }
        #endregion

        #region Конструкторы/Деструкторы
        #endregion

        #region Операторы
        #endregion

        #region Обработчики событий
        #endregion
    }
}
