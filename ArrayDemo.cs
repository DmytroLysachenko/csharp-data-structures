internal sealed class ArrayDemo : IDataStructureDemo
{
    private string[] _items;

    public ArrayDemo()
    {
        _items = new[] { "5+3", "10-2", "7*4", "20/5", "3^2" };
    }

    public string Name => "Array (fixed-size)";

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Array Demo");
            Console.WriteLine("----------");
            Console.WriteLine("1) View items (O(n))");
            Console.WriteLine("2) Add item (O(n) because of resize/copy)");
            Console.WriteLine("3) Update item by index (O(1))");
            Console.WriteLine("4) Remove item by index (O(n) because of copy)");
            Console.WriteLine("5) Clear (O(1))");
            Console.WriteLine("0) Back");

            int choice = UserInput.ReadInt("Select an option: ", 0, 5);
            if (choice == 0)
            {
                return;
            }

            switch (choice)
            {
                case 1:
                    PrintItems();
                    break;
                case 2:
                    AddItem();
                    break;
                case 3:
                    UpdateItem();
                    break;
                case 4:
                    RemoveItem();
                    break;
                case 5:
                    _items = Array.Empty<string>();
                    Console.WriteLine("Cleared. Big O: O(1)");
                    break;
            }

            UserInput.Pause();
        }
    }

    private void PrintItems()
    {
        Console.WriteLine("Items:");
        if (_items.Length == 0)
        {
            Console.WriteLine("(empty)");
        }
        else
        {
            for (int i = 0; i < _items.Length; i++)
            {
                Console.WriteLine($"{i}: {_items[i]}");
            }
        }
        Console.WriteLine("Big O: O(n)");
    }

    private void AddItem()
    {
        string value = UserInput.ReadNonEmpty("Enter value to append: ");
        string[] resized = new string[_items.Length + 1];
        Array.Copy(_items, resized, _items.Length);
        resized[^1] = value;
        _items = resized;
        Console.WriteLine("Appended item. Big O: O(n)");
    }

    private void UpdateItem()
    {
        if (_items.Length == 0)
        {
            Console.WriteLine("Array is empty.");
            return;
        }

        int index = UserInput.ReadIndex($"Enter index (0 to {_items.Length - 1}): ", _items.Length);
        string value = UserInput.ReadNonEmpty("Enter new value: ");
        _items[index] = value;
        Console.WriteLine("Updated item. Big O: O(1)");
    }

    private void RemoveItem()
    {
        if (_items.Length == 0)
        {
            Console.WriteLine("Array is empty.");
            return;
        }

        int index = UserInput.ReadIndex($"Enter index (0 to {_items.Length - 1}): ", _items.Length);
        string[] resized = new string[_items.Length - 1];
        if (index > 0)
        {
            Array.Copy(_items, 0, resized, 0, index);
        }
        if (index < _items.Length - 1)
        {
            Array.Copy(_items, index + 1, resized, index, _items.Length - index - 1);
        }
        _items = resized;
        Console.WriteLine("Removed item. Big O: O(n)");
    }
}
