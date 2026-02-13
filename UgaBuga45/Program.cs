using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UgaBuga45
{
    internal class Program
    {
        // Существующие методы
        static int CounterWords(string text)
        {
            string[] words = text.Split(new char[] { ' ', ',', '.', '!', '?' },
                StringSplitOptions.RemoveEmptyEntries);
            return words.Length;
        }

        static int CountSymbolsWithoutSpaces(string text)
        {
            int count = 0;
            foreach (char symbol in text)
            {
                if (symbol != ' ')
                    count++;
            }
            return count;
        }

        static bool IsItQuestion(string text)
        {
            string clearText = text.Trim();
            if (clearText.Length == 0)
                return false;
            return clearText[clearText.Length - 1] == '?';
        }

        static string SearchLongestWord(string text)
        {
            string[] words = text.Split(new char[] { ' ', ',', '.', '!', '?' },
                StringSplitOptions.RemoveEmptyEntries);

            string longestWord = "";
            foreach (string word in words)
            {
                if (word.Length > longestWord.Length) longestWord = word;
            }
            return longestWord;
        }

        // 1. Метод для подсчета уникальных слов
        static int CountUniqueWords(string text)
        {
            string[] words = text.Split(new char[] { ' ', ',', '.', '!', '?' },
                StringSplitOptions.RemoveEmptyEntries);

            List<string> uniqueWords = new List<string>();

            foreach (string word in words)
            {
                string lowerWord = word.ToLower();
                if (!uniqueWords.Contains(lowerWord))
                {
                    uniqueWords.Add(lowerWord);
                }
            }

            return uniqueWords.Count;
        }

        // 2. Метод для определения тона текста
        static string DetermineTextTone(string text)
        {
            string[] words = text.Split(new char[] { ' ', ',', '.', '!', '?', ';', ':', '-', '"', '(', ')' },
                StringSplitOptions.RemoveEmptyEntries);

            string[] positiveWords = { "хороший", "отличный", "прекрасный", "замечательный", "красивый",
                                       "радость", "счастье", "любовь", "добрый", "позитивный", "успех",
                                       "победа", "здоровье", "друг", "спасибо", "класс", "круто", "супер",
                                       "отлично", "хорошо" };

            string[] negativeWords = { "плохой", "ужасный", "отвратительный", "грустный", "злой",
                                       "ненависть", "гнев", "проблема", "боль", "страх", "смерть",
                                       "война", "кризис", "враг", "обида", "плохо", "дурак", "глупый" };

            int positiveCount = 0;
            int negativeCount = 0;

            foreach (string word in words)
            {
                string lowerWord = word.ToLower();

                foreach (string positive in positiveWords)
                {
                    if (lowerWord == positive || lowerWord.Contains(positive))
                    {
                        positiveCount++;
                        break;
                    }
                }

                foreach (string negative in negativeWords)
                {
                    if (lowerWord == negative || lowerWord.Contains(negative))
                    {
                        negativeCount++;
                        break;
                    }
                }
            }

            if (positiveCount > negativeCount)
                return "Позитивный";
            else if (negativeCount > positiveCount)
                return "Негативный";
            else if (positiveCount > 0 && positiveCount == negativeCount)
                return "Нейтральный (смешанный)";
            else
                return "Нейтральный";
        }

        static void AnalyzeText(string text)
        {
            Console.WriteLine("РЕЗУЛЬТАТ АНАЛИЗА:");
            Console.WriteLine($"Текст: \"{text}\"");
            Console.WriteLine($"Самое длинное слово: {SearchLongestWord(text)}");
            Console.WriteLine($"Количество слов: {CounterWords(text)}");
            Console.WriteLine($"Количество уникальных слов: {CountUniqueWords(text)}");
            Console.WriteLine($"Количество символов без пробелов: {CountSymbolsWithoutSpaces(text)}");
            Console.WriteLine($"Это вопрос?: {IsItQuestion(text)}");
            Console.WriteLine($"Тон текста: {DetermineTextTone(text)}");
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            bool continueAnalysis = true;

            while (continueAnalysis)
            {
                Console.WriteLine("ПРОГРАММА АНАЛИЗА ТЕКСТА");
                Console.WriteLine("1. Ввести текст для анализа");
                Console.WriteLine("2. Выйти из программы");
                Console.Write("Выберите действие (1-2): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введите текст для анализа: ");
                        string sentence = Console.ReadLine();

                        if (string.IsNullOrEmpty(sentence))
                        {
                            Console.WriteLine("Вы ввели пустую строку. Попробуйте снова.");
                            Console.WriteLine();
                        }
                        else
                        {
                            AnalyzeText(sentence);
                        }
                        break;

                    case "2":
                        continueAnalysis = false;
                        Console.WriteLine("До свидания!");
                        break;

                    default:
                        Console.WriteLine("Неверный выбор. Пожалуйста, выберите 1 или 2.");
                        Console.WriteLine();
                        break;
                }
            }
        }
    }
}