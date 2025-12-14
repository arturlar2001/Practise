// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagement
{
    // Класс, представляющий писателя
    public class Writer
    {
        public int Id { get; set; }           // Код писателя
        public string LastName { get; set; }  // Фамилия писателя
        public string Citizenship { get; set; } // Гражданство

        public override string ToString()
        {
            return $"{Id}: {LastName} ({Citizenship})";
        }
    }

    // Класс, представляющий книгу
    public class Book
    {
        public int Id { get; set; }           // Код книги
        public string Title { get; set; }     // Название книги
        public string Language { get; set; }  // Язык издания
        public int Year { get; set; }         // Год издания

        public override string ToString()
        {
            return $"{Id}: \"{Title}\" ({Language}, {Year}г.)";
        }
    }

    // Класс, связывающий книги и писателей (авторов)
    public class BookAuthor
    {
        public int BookId { get; set; }      // Код книги
        public int WriterId { get; set; }    // Код писателя
    }

    // Основной класс программы для управления библиотекой
    public class LibraryManager
    {
        private List<Writer> writers;        // Список писателей
        private List<Book> books;            // Список книг
        private List<BookAuthor> bookAuthors; // Список авторов книг

        private int nextWriterId = 1;        // Счетчик для генерации ID писателей
        private int nextBookId = 1;          // Счетчик для генерации ID книг

        // Конструктор
        public LibraryManager()
        {
            writers = new List<Writer>();
            books = new List<Book>();
            bookAuthors = new List<BookAuthor>();

            // Добавляем тестовые данные
            InitializeTestData();
        }

        // Инициализация тестовыми данными
        private void InitializeTestData()
        {
            // Добавляем писателей
            AddWriter("Толстой", "Россия");
            AddWriter("Достоевский", "Россия");
            AddWriter("Оруэлл", "Великобритания");
            AddWriter("Кинг", "США");

            // Добавляем книги
            AddBook("Война и мир", "русский", 1869);
            AddBook("1984", "английский", 1949);
            AddBook("Программирование на C#", "русский", 2020);
            AddBook("Книга о программировании", "английский", 2019);
            AddBook("Преступление и наказание", "русский", 1866);

            // Назначаем авторов книгам
            AddBookAuthor(1, 1);  // "Война и мир" -> Толстой
            AddBookAuthor(2, 3);  // "1984" -> Оруэлл
            AddBookAuthor(3, 1);  // "Программирование на C#" -> Толстой (пример)
            AddBookAuthor(4, 4);  // "Книга о программировании" -> Кинг
            AddBookAuthor(5, 2);  // "Преступление и наказание" -> Достоевский
        }

        // МЕТОДЫ ДЛЯ РАБОТЫ С ПИСАТЕЛЯМИ

        // Добавление нового писателя
        public void AddWriter(string lastName, string citizenship)
        {
            var writer = new Writer
            {
                Id = nextWriterId++,
                LastName = lastName,
                Citizenship = citizenship
            };
            writers.Add(writer);
            Console.WriteLine($"Добавлен писатель: {writer}");
        }

        // Удаление писателя по ID
        public bool RemoveWriter(int id)
        {
            var writer = writers.FirstOrDefault(w => w.Id == id);
            if (writer != null)
            {
                writers.Remove(writer);
                // Удаляем также все связи с книгами
                bookAuthors.RemoveAll(ba => ba.WriterId == id);
                Console.WriteLine($"Удален писатель: {writer}");
                return true;
            }
            Console.WriteLine($"Писатель с ID {id} не найден");
            return false;
        }

        // Редактирование писателя
        public bool EditWriter(int id, string lastName, string citizenship)
        {
            var writer = writers.FirstOrDefault(w => w.Id == id);
            if (writer != null)
            {
                writer.LastName = lastName;
                writer.Citizenship = citizenship;
                Console.WriteLine($"Отредактирован писатель: {writer}");
                return true;
            }
            Console.WriteLine($"Писатель с ID {id} не найден");
            return false;
        }

        // Просмотр всех писателей
        public void ViewAllWriters()
        {
            Console.WriteLine("\n=== СПИСОК ПИСАТЕЛЕЙ ===");
            if (writers.Count == 0)
            {
                Console.WriteLine("Список пуст");
                return;
            }

            foreach (var writer in writers)
            {
                Console.WriteLine(writer);
            }
        }

        // МЕТОДЫ ДЛЯ РАБОТЫ С КНИГАМИ

        // Добавление новой книги
        public void AddBook(string title, string language, int year)
        {
            var book = new Book
            {
                Id = nextBookId++,
                Title = title,
                Language = language,
                Year = year
            };
            books.Add(book);
            Console.WriteLine($"Добавлена книга: {book}");
        }

        // Удаление книги по ID
        public bool RemoveBook(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                books.Remove(book);
                // Удаляем также все связи с авторами
                bookAuthors.RemoveAll(ba => ba.BookId == id);
                Console.WriteLine($"Удалена книга: {book}");
                return true;
            }
            Console.WriteLine($"Книга с ID {id} не найден");
            return false;
        }

        // Редактирование книги
        public bool EditBook(int id, string title, string language, int year)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                book.Title = title;
                book.Language = language;
                book.Year = year;
                Console.WriteLine($"Отредактирована книга: {book}");
                return true;
            }
            Console.WriteLine($"Книга с ID {id} не найден");
            return false;
        }

        // Просмотр всех книг
        public void ViewAllBooks()
        {
            Console.WriteLine("\n=== СПИСОК КНИГ ===");
            if (books.Count == 0)
            {
                Console.WriteLine("Список пуст");
                return;
            }

            foreach (var book in books)
            {
                Console.WriteLine(book);
            }
        }

        // МЕТОДЫ ДЛЯ РАБОТЫ С АВТОРАМИ КНИГ

        // Добавление связи книга-автор
        public void AddBookAuthor(int bookId, int writerId)
        {
            // Проверяем существование книги и писателя
            if (!books.Any(b => b.Id == bookId))
            {
                Console.WriteLine($"Книга с ID {bookId} не существует");
                return;
            }

            if (!writers.Any(w => w.Id == writerId))
            {
                Console.WriteLine($"Писатель с ID {writerId} не существует");
                return;
            }

            var bookAuthor = new BookAuthor
            {
                BookId = bookId,
                WriterId = writerId
            };
            bookAuthors.Add(bookAuthor);
            Console.WriteLine($"Добавлена связь: книга {bookId} -> писатель {writerId}");
        }

        // Удаление связи книга-автор
        public bool RemoveBookAuthor(int bookId, int writerId)
        {
            var bookAuthor = bookAuthors.FirstOrDefault(ba => ba.BookId == bookId && ba.WriterId == writerId);
            if (bookAuthor != null)
            {
                bookAuthors.Remove(bookAuthor);
                Console.WriteLine($"Удалена связь: книга {bookId} -> писатель {writerId}");
                return true;
            }
            Console.WriteLine($"Связь книга {bookId} -> писатель {writerId} не найдена");
            return false;
        }

        // ОСНОВНЫЕ ФУНКЦИИ ПОИСКА

        // Поиск книг по ключевому слову в названии
        public void SearchBooksByKeyword(string keyword)
        {
            Console.WriteLine($"\n=== ПОИСК КНИГ ПО КЛЮЧЕВОМУ СЛОВУ: '{keyword}' ===");

            // Находим книги, содержащие ключевое слово в названии
            var foundBooks = books.Where(b => b.Title.ToLower().Contains(keyword.ToLower())).ToList();

            if (foundBooks.Count == 0)
            {
                Console.WriteLine("Книги не найдены");
                return;
            }

            foreach (var book in foundBooks)
            {
                // Находим авторов этой книги
                var authorIds = bookAuthors.Where(ba => ba.BookId == book.Id).Select(ba => ba.WriterId);
                var authors = writers.Where(w => authorIds.Contains(w.Id)).ToList();

                Console.WriteLine($"\nКнига: {book}");
                Console.WriteLine("Авторы:");

                if (authors.Count > 0)
                {
                    foreach (var author in authors)
                    {
                        Console.WriteLine($"  - {author.LastName} ({author.Citizenship})");
                    }
                }
                else
                {
                    Console.WriteLine("  Авторы не указаны");
                }
            }
        }

        // Поиск книг по фамилии автора
        public void SearchBooksByAuthor(string authorLastName)
        {
            Console.WriteLine($"\n=== ПОИСК КНИГ ПО АВТОРУ: '{authorLastName}' ===");

            // Находим писателей с указанной фамилией
            var foundWriters = writers.Where(w => w.LastName.ToLower().Contains(authorLastName.ToLower())).ToList();

            if (foundWriters.Count == 0)
            {
                Console.WriteLine("Автор не найден");
                return;
            }

            bool booksFound = false;

            foreach (var writer in foundWriters)
            {
                // Находим книги этого автора
                var bookIds = bookAuthors.Where(ba => ba.WriterId == writer.Id).Select(ba => ba.BookId);
                var authorBooks = books.Where(b => bookIds.Contains(b.Id)).ToList();

                if (authorBooks.Count > 0)
                {
                    booksFound = true;
                    Console.WriteLine($"\nАвтор: {writer.LastName} ({writer.Citizenship})");
                    Console.WriteLine("Книги:");

                    foreach (var book in authorBooks)
                    {
                        Console.WriteLine($"  - {book}");
                    }
                }
            }

            if (!booksFound)
            {
                Console.WriteLine("Книги не найдены");
            }
        }

        // Просмотр всех связей книга-автор
        public void ViewAllBookAuthors()
        {
            Console.WriteLine("\n=== СВЯЗИ КНИГИ-АВТОРЫ ===");
            if (bookAuthors.Count == 0)
            {
                Console.WriteLine("Список пуст");
                return;
            }

            foreach (var ba in bookAuthors)
            {
                var book = books.FirstOrDefault(b => b.Id == ba.BookId);
                var writer = writers.FirstOrDefault(w => w.Id == ba.WriterId);

                if (book != null && writer != null)
                {
                    Console.WriteLine($"Книга: \"{book.Title}\" -> Автор: {writer.LastName}");
                }
            }
        }

        // ГЛАВНОЕ МЕНЮ ПРОГРАММЫ
        public void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("\n=== БИБЛИОТЕКА - ГЛАВНОЕ МЕНЮ ===");
                Console.WriteLine("1. Просмотреть все книги");
                Console.WriteLine("2. Просмотреть всех писателей");
                Console.WriteLine("3. Просмотреть все связи книга-автор");
                Console.WriteLine("4. Поиск книг по ключевому слову");
                Console.WriteLine("5. Поиск книг по автору");
                Console.WriteLine("6. Добавить новую книгу");
                Console.WriteLine("7. Добавить нового писателя");
                Console.WriteLine("8. Добавить связь книга-автор");
                Console.WriteLine("9. Редактировать книгу");
                Console.WriteLine("10. Редактировать писателя");
                Console.WriteLine("11. Удалить книгу");
                Console.WriteLine("12. Удалить писателя");
                Console.WriteLine("13. Удалить связь книга-автор");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewAllBooks();
                        break;

                    case "2":
                        ViewAllWriters();
                        break;

                    case "3":
                        ViewAllBookAuthors();
                        break;

                    case "4":
                        Console.Write("Введите ключевое слово для поиска: ");
                        string keyword = Console.ReadLine();
                        SearchBooksByKeyword(keyword);
                        break;

                    case "5":
                        Console.Write("Введите фамилию автора: ");
                        string authorName = Console.ReadLine();
                        SearchBooksByAuthor(authorName);
                        break;

                    case "6":
                        Console.Write("Введите название книги: ");
                        string title = Console.ReadLine();
                        Console.Write("Введите язык издания: ");
                        string lang = Console.ReadLine();
                        Console.Write("Введите год издания: ");
                        if (int.TryParse(Console.ReadLine(), out int year))
                            AddBook(title, lang, year);
                        else
                            Console.WriteLine("Некорректный год");
                        break;

                    case "7":
                        Console.Write("Введите фамилию писателя: ");
                        string lastName = Console.ReadLine();
                        Console.Write("Введите гражданство: ");
                        string citizenship = Console.ReadLine();
                        AddWriter(lastName, citizenship);
                        break;

                    case "8":
                        Console.Write("Введите ID книги: ");
                        if (int.TryParse(Console.ReadLine(), out int bookId))
                        {
                            Console.Write("Введите ID писателя: ");
                            if (int.TryParse(Console.ReadLine(), out int writerId))
                                AddBookAuthor(bookId, writerId);
                            else
                                Console.WriteLine("Некорректный ID писателя");
                        }
                        else
                            Console.WriteLine("Некорректный ID книги");
                        break;

                    case "9":
                        Console.Write("Введите ID книги для редактирования: ");
                        if (int.TryParse(Console.ReadLine(), out int editBookId))
                        {
                            Console.Write("Введите новое название: ");
                            string newTitle = Console.ReadLine();
                            Console.Write("Введите новый язык: ");
                            string newLang = Console.ReadLine();
                            Console.Write("Введите новый год: ");
                            if (int.TryParse(Console.ReadLine(), out int newYear))
                                EditBook(editBookId, newTitle, newLang, newYear);
                            else
                                Console.WriteLine("Некорректный год");
                        }
                        else
                            Console.WriteLine("Некорректный ID книги");
                        break;

                    case "10":
                        Console.Write("Введите ID писателя для редактирования: ");
                        if (int.TryParse(Console.ReadLine(), out int editWriterId))
                        {
                            Console.Write("Введите новую фамилию: ");
                            string newLastName = Console.ReadLine();
                            Console.Write("Введите новое гражданство: ");
                            string newCitizenship = Console.ReadLine();
                            EditWriter(editWriterId, newLastName, newCitizenship);
                        }
                        else
                            Console.WriteLine("Некорректный ID писателя");
                        break;

                    case "11":
                        Console.Write("Введите ID книги для удаления: ");
                        if (int.TryParse(Console.ReadLine(), out int removeBookId))
                            RemoveBook(removeBookId);
                        else
                            Console.WriteLine("Некорректный ID книги");
                        break;

                    case "12":
                        Console.Write("Введите ID писателя для удаления: ");
                        if (int.TryParse(Console.ReadLine(), out int removeWriterId))
                            RemoveWriter(removeWriterId);
                        else
                            Console.WriteLine("Некорректный ID писателя");
                        break;

                    case "13":
                        Console.Write("Введите ID книги: ");
                        if (int.TryParse(Console.ReadLine(), out int removeBaBookId))
                        {
                            Console.Write("Введите ID писателя: ");
                            if (int.TryParse(Console.ReadLine(), out int removeBaWriterId))
                                RemoveBookAuthor(removeBaBookId, removeBaWriterId);
                            else
                                Console.WriteLine("Некорректный ID писателя");
                        }
                        else
                            Console.WriteLine("Некорректный ID книги");
                        break;

                    case "0":
                        Console.WriteLine("Выход из программы...");
                        return;

                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
        }
    }

    // Главный класс программы
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== ПРОГРАММА УПРАВЛЕНИЯ БИБЛИОТЕКОЙ ===\n");

            // Создаем менеджер библиотеки
            LibraryManager manager = new LibraryManager();

            // Запускаем меню
            manager.ShowMenu();
        }
    }
}
