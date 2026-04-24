namespace WarehouseWorker.Menu
{
    class MenuElem
    {
        public string Key { get; set; } //Клавиша
        public string Subject { get; set; } //Наименование клавиши.
        public Action KeyAction { get; set; } //Действие выполняемое при нажатии на клавишу.

        public bool isExit => Subject == "Выход";
    }

    class MenuBuilder
    {
        private string _title;
        private readonly List<MenuElem> _items = new List<MenuElem>();

        public MenuBuilder(string title) => this._title = title;

        public static MenuBuilder CreateMenu(string title)
        {
            return new MenuBuilder(title);
        }

        public MenuBuilder AddButton(string key, string subject, Action action)
        {
            _items.Add(new MenuElem { Key = key, Subject = subject, KeyAction = action });

            return this;
        }

        public MenuBuilder AddExitButton(string key)
        {
            _items.Add(new MenuElem { Key = key, Subject = "Выход", KeyAction = null });

            return this;
        }

        public Menu Build()
        {
            return new Menu(_title, _items);
        }
    }

    class Menu
    {
        public string Title { get; }
        private List<MenuElem> MenuElements { get; }

        public Menu(string title, List<MenuElem> elements)
        {
            Title = title;
            MenuElements = elements;
        }

        public void RunMenu()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine(Title);

                foreach (var elem in MenuElements)
                {
                    Console.WriteLine($"{elem.Key}) {elem.Subject}");
                }

                Console.WriteLine("Выберите действие: ");

                var input = Console.ReadLine();
                var selected = MenuElements.FirstOrDefault(x => x.Key.ToLower().Trim() == input.ToLower().Trim());

                if (selected == null)
                {

                    Console.WriteLine("Нажата неверная клавиша. Повторите попытку. \n\n\n Нажмите любую клавишу чтобы продолжить...");
                    Console.ReadKey();
                    continue;
                }

                //Выполняем действие.
                selected.KeyAction?.Invoke();

                //Если нажата кнопка "Выход".
                if (selected.isExit)
                    Environment.Exit(0);
            }
        }
    }
}