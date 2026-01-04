internal sealed class LinkedListDemo : IDataStructureDemo
{
    private readonly LinkedList<string> _items;

    public LinkedListDemo()
    {
        _items = new LinkedList<string>();
        _items.AddLast("Result:8");
        _items.AddLast("Result:5");
        _items.AddLast("Result:28");
        _items.AddLast("Result:4");
        _items.AddLast("Result:9");
    }

    public string Name => "LinkedList";

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("LinkedList Demo");
            Console.WriteLine("---------------");
            Console.WriteLine("1) View items (O(n))");
            Console.WriteLine("2) Add item to end (O(1))");
            Console.WriteLine("3) Remove by value (O(n))");
            Console.WriteLine("4) Clear (O(1))");
            Console.WriteLine("0) Back");

            int choice = UserInput.ReadInt("Select an option: ", 0, 4);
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
                    RemoveItem();
                    break;
                case 4:
                    _items.Clear();
                    Console.WriteLine("Cleared. Big O: O(1)");
                    break;
            }

            UserInput.Pause();
        }
    }

    private void PrintItems()
    {
        Console.WriteLine("Items:");
        if (_items.Count == 0)
        {
            Console.WriteLine("(empty)");
        }
        else
        {
            int index = 0;
            foreach (string item in _items)
            {
                Console.WriteLine($"{index}: {item}");
                index++;
            }
        }
        Console.WriteLine("Big O: O(n)");
    }

    private void AddItem()
    {
        string value = UserInput.ReadNonEmpty("Enter value to add: ");
        _items.AddLast(value);
        Console.WriteLine("Added item to end. Big O: O(1)");
    }

    private void RemoveItem()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("LinkedList is empty.");
            return;
        }

        string value = UserInput.ReadNonEmpty("Enter value to remove: ");
        bool removed = _items.Remove(value);
        Console.WriteLine(removed ? "Removed item. Big O: O(n)" : "Item not found. Big O: O(n)");
    }
}
