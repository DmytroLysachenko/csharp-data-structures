internal sealed class StackDemo : IDataStructureDemo
{
    private readonly Stack<string> _items;

    public StackDemo()
    {
        _items = new Stack<string>();
        _items.Push("Entered 5 + 3");
        _items.Push("Entered 10 - 2");
        _items.Push("Entered 7 * 4");
        _items.Push("Entered 20 / 5");
        _items.Push("Entered 3 ^ 2");
    }

    public string Name => "Stack (LIFO)";

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Stack Demo");
            Console.WriteLine("----------");
            Console.WriteLine("1) View items (O(n))");
            Console.WriteLine("2) Push item (O(1))");
            Console.WriteLine("3) Pop item (O(1))");
            Console.WriteLine("4) Peek top (O(1))");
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
                    PushItem();
                    break;
                case 3:
                    PopItem();
                    break;
                case 4:
                    PeekItem();
                    break;
                case 5:
                    _items.Clear();
                    Console.WriteLine("Cleared. Big O: O(1)");
                    break;
            }

            UserInput.Pause();
        }
    }

    private void PrintItems()
    {
        Console.WriteLine("Items (top to bottom):");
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

    private void PushItem()
    {
        string value = UserInput.ReadNonEmpty("Enter value to push: ");
        _items.Push(value);
        Console.WriteLine("Pushed item. Big O: O(1)");
    }

    private void PopItem()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("Stack is empty.");
            return;
        }

        string value = _items.Pop();
        Console.WriteLine($"Popped: {value}. Big O: O(1)");
    }

    private void PeekItem()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("Stack is empty.");
            return;
        }

        Console.WriteLine($"Top: {_items.Peek()}. Big O: O(1)");
    }
}
