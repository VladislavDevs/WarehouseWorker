using WarehouseWorker.Logic;
using WarehouseWorker.Menu;

namespace WarehouseWorker
{
    internal class Program
    {

        private static ExcelDataParser? _excelData;
        private static ApplicationsService? _applicationsService;
        private static ClientsService? _clientsService;

        static void Main(string[] args)
        {

            _excelData = new ExcelDataParser();
            _applicationsService = new ApplicationsService(_excelData);
            _clientsService = new ClientsService(_excelData);

            var mainMenu = MenuBuilder.CreateMenu("Управление заявками")
            .AddButton("1", "Загрузить Excel-файл", () =>
            {
                LoadFile();
            })
            .AddButton("2", "Найти клиентов по наименованию товара", () =>
            {
                FindClientsByProductName();
            })
            .AddButton("3", "Изменить контактное лицо клиента", () =>
            {
                UpdateContactPerson();
            })
            .AddButton("4", "Золотой клиент за месяц", () =>
            {
                FindGoldClients();
            })
            .AddExitButton("0")
            .Build();

            mainMenu.RunMenu();
        }

        private static void LoadFile()
        {
            Console.WriteLine("Введите полный путь к Excel-файлу: ");

            var path = Console.ReadLine();

            if (string.IsNullOrEmpty(path))
            {
                Console.WriteLine("Путь не может быть пустым.");

                Console.ReadKey();

                return;
            }

            if (_excelData.LoadFile(path))
                Console.WriteLine($"Файл успешно загружен: {path}");
            else
                Console.WriteLine("Ошибка при загрузке Excel");

            Console.ReadKey();
        }

        private static void FindClientsByProductName()
        {
            if (!IsFileLoaded()) return;

            Console.WriteLine("Введите наименование товара: ");

            var productName = Console.ReadLine();

            if (string.IsNullOrEmpty(productName))
            {
                Console.WriteLine("Наименование не может быть пустым.");

                Console.ReadKey();
                return;
            }

            var result = _applicationsService.GetClientsByProductName(productName);

            if (result == null)
            {
                Console.WriteLine($"Товар '{productName}' не найден.");
            }
            else if (result.Count == 0)
            {
                Console.WriteLine($"Нет заказов на товар '{productName}'.");
            }
            else
            {
                Console.WriteLine($"\nКлиенты, заказавшие '{productName}':");
                Console.WriteLine("-------------------------------------------------------");

                foreach (var elem in result)
                {
                    Console.WriteLine($"{elem.Client.OrgName}");
                    Console.WriteLine($" — количество: {elem.Quantity}, цена за ед.: см. товар, дата: {elem.Date.ToString("dd.MM.yyyy")}\n");
                }
            }

            Console.ReadKey();
        }

        private static void UpdateContactPerson()
        {
            if (!IsFileLoaded()) return;

            Console.WriteLine("Введите точное наименование организации: ");
            var orgName = Console.ReadLine();


            if (string.IsNullOrEmpty(orgName))
            {
                Console.WriteLine("Наименование не может быть пустым.");
                Console.ReadKey();

                return;
            }

            Console.WriteLine("Введите новое ФИО контактного лица: ");
            var newContact = Console.ReadLine();


            if (string.IsNullOrEmpty(newContact))
            {
                Console.WriteLine("ФИО не может быть пустым.");
                Console.ReadKey();

                return;
            }

            if (_clientsService.UpdateContact(orgName, newContact))
            {
                _excelData.SaveChanges();
                Console.WriteLine($"Контактное лицо для '{orgName}' обновлено на '{newContact}'.");
            }
            else
                Console.WriteLine($"Организация '{orgName}' не найдена.");

            Console.ReadKey();
        }

        private static void FindGoldClients()
        {
            if (!IsFileLoaded()) return;

            Console.WriteLine("Введите год: ");
            var yearInput = Console.ReadLine();


            if (!int.TryParse(yearInput, out int year))
            {
                Console.WriteLine("Некорректный год.");
                Console.ReadKey();

                return;
            }

            Console.WriteLine("Введите месяц (1-12): ");
            var monthInput = Console.ReadLine();

            if (!int.TryParse(monthInput, out int month) || month < 1 || month > 12)
            {
                Console.WriteLine("Некорректный месяц.");
                Console.ReadKey();

                return;
            }

            var gold = _applicationsService.GetGoldClients(year, month);
            if (gold == null)
            {
                Console.WriteLine($"За {year}-{month:00} нет ни одной заявки.");
            }
            else
            {
                Console.WriteLine($"\nЗолотой(ые) клиент(ы) за {year}-{month:00}:");

                foreach (var elem in gold)
                {
                    Console.WriteLine($"{elem.Client.OrgName}");
                    Console.Write($" — {elem.Count} заказ(ов)\n");
                }
            }

            Console.ReadKey();
        }

        private static bool IsFileLoaded()
        {
            try
            {
                if (_excelData == null || _excelData.GetProducts() == null)
                {
                    Console.WriteLine("Файл не загружен. Выберите пункт 1.");
                    Console.ReadKey();

                    return false;
                }
                return true;
            }
            catch
            {
                Console.WriteLine("Файл не загружен или произошла ошибка. Выберите пункт 1.");
                Console.ReadKey();

                return false;
            }
        }
    }
}
