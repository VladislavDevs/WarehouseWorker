using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;

namespace WarehouseWorker.Logic
{
    public class ExcelDataParser
    {
        private XLWorkbook _excelBook;
        private string _filePath;

        public bool LoadFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Excel файл не найден, по пути: {filePath}");
                return false;
            }

            try
            {
                _filePath = filePath;
                _excelBook = new XLWorkbook(_filePath);

                var requiredSheets = new[] { "Товары", "Клиенты", "Заявки" };
                foreach (var sheet in requiredSheets)
                {
                    if (_excelBook.Worksheet(sheet) == null)
                    {
                        Console.WriteLine($"Ошибка: в файле отсутствует лист '{sheet}'.");
                        _excelBook.Dispose();
                        _excelBook = null;
                        return false;
                    }
                }
                Console.WriteLine($"Файл успешно загружен: {filePath}");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.StackTrace} - {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Загрузить данные по товарам из Excel.
        /// </summary>
        /// <returns>Список с товарами.</returns>
        public List<Models.Products>? GetProducts()
        {
            try
            {
                var sheet = _excelBook.Worksheet("Товары");
                var productsList = new List<Models.Products>();

                //Получаем данные с страницы "Товары" и пропускаем заголовок.
                foreach (var row in sheet.RowsUsed().Skip(1))
                {

                    var price = 0d;
                    var priceCell = row.Cell(4);

                    if (priceCell.TryGetValue(out double d))
                        price = d;


                    productsList.Add(new Models.Products()
                    {
                        Code = row.Cell(1).GetString().Trim(),
                        Name = row.Cell(2).GetString().Trim(),
                        Unit = row.Cell(3).GetString().Trim(),
                        Price = price
                    });
                }

                return productsList;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении товаров: {ex.Message}");

                return null;
            }

        }

        /// <summary>
        /// Загрузить данные по клиентам из Excel.
        /// </summary>
        /// <returns>Список с клиентами.</returns>
        public List<Models.Clients>? GetClients()
        {
            try
            {
                var sheet = _excelBook.Worksheet("Клиенты");
                var clientsList = new List<Models.Clients>();

                //Получаем данные с страницы "Клиенты" и пропускаем заголовок.
                foreach (var row in sheet.RowsUsed().Skip(1))
                {
                    clientsList.Add(new Models.Clients()
                    {
                        Code = row.Cell(1).GetString().Trim(),
                        OrgName = row.Cell(2).GetString().Trim(),
                        Address = row.Cell(3).GetString().Trim(),
                        Contact = row.Cell(4).GetString().Trim()
                    });
                }

                return clientsList;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении клиентов: {ex.Message}");

                return null;
            }
        }


        /// <summary>
        /// Загрузить данные по заявки из Excel.
        /// </summary>
        /// <returns>Список с заявками.</returns>
        public List<Models.Applications>? GetApplications()
        {
            try
            {
                var sheet = _excelBook.Worksheet("Заявки");
                var applicationsList = new List<Models.Applications>();

                //Получаем данные с страницы "Клиенты" и пропускаем заголовок.
                foreach (var row in sheet.RowsUsed().Skip(1))
                {
                    var quantity = 0d;
                    var qtyCell = row.Cell(5);
                    if (qtyCell.TryGetValue(out double qty))
                        quantity = qty;
                    else
                    {
                        string qtyText = qtyCell.GetString().Trim().Replace(',', '.');
                        double.TryParse(qtyText, System.Globalization.NumberStyles.Any,
                                        System.Globalization.CultureInfo.InvariantCulture, out quantity);
                    }

                    DateTime placementDate = DateTime.MinValue;
                    var dateCell = row.Cell(6);
                    if (dateCell.TryGetValue(out DateTime date))
                        placementDate = date;
                    else
                    {
                        string dateText = dateCell.GetString().Trim();
                        DateTime.TryParse(dateText, System.Globalization.CultureInfo.GetCultureInfo("ru-RU"),
                                          System.Globalization.DateTimeStyles.None, out placementDate);
                    }

                    applicationsList.Add(new Models.Applications()
                    {
                        RequestCode = row.Cell(1).GetString().Trim(),
                        ProductCode = row.Cell(2).GetString().Trim(),
                        ClientCode = row.Cell(3).GetString().Trim(),
                        ApplicationNumber = row.Cell(4).GetString().Trim(),
                        Quantity = quantity,
                        PlacementDate = placementDate
                    });
                }

                return applicationsList;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении заявок: {ex.Message}");

                return null;
            }
        }

        /// <summary>
        /// Запрос на изменение контактного лица клиента.
        /// </summary>
        /// <returns>Bool значение.</returns>
        public bool UpdateContact(string orgName, string newContact)
        {
            try
            {
                if (string.IsNullOrEmpty(orgName) || string.IsNullOrEmpty(newContact))
                {
                    Console.WriteLine("Наименование организации или ФИО контакта не должно быть пустым.");
                    return false;
                }

                var sheet = _excelBook.Worksheet("Клиенты");

                foreach (var row in sheet.RowsUsed().Skip(1))
                {
                    var org = row.Cell(2).GetString().Trim();

                    if (org.ToLower() == orgName.ToLower().Trim())
                    {
                        row.Cell(4).SetValue(newContact);

                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении контактного лица: {ex.Message}");

                return false;
            }
        }

        public void SaveChanges()
        {
            if (_excelBook != null && !string.IsNullOrEmpty(_filePath))
                _excelBook.Save();
        }
    }
}
