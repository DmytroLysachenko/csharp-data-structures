internal sealed class QueueDemo : IDataStructureDemo
{
    private readonly Queue<string> _items;

    public QueueDemo()
    {
        _items = new Queue<string>();
        _items.Enqueue("Calculate 15 + 5");
        _items.Enqueue("Calculate 12 - 3");
        _items.Enqueue("Calculate 9 * 2");
        _items.Enqueue("Calculate 16 / 4");
        _items.Enqueue("Calculate 2 ^ 3");
    }

    public string Name => "Queue (FIFO)";

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Queue Demo");
            Console.WriteLine("----------");
            Console.WriteLine("1) View items (O(n))");
            Console.WriteLine("2) Enqueue item (O(1))");
            Console.WriteLine("3) Dequeue item (O(1))");
            Console.WriteLine("4) Peek front (O(1))");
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
                    EnqueueItem();
                    break;
                case 3:
                    DequeueItem();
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
        Console.WriteLine("Items (front to back):");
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

    private void EnqueueItem()
    {
        string value = UserInput.ReadNonEmpty("Enter value to enqueue: ");
        _items.Enqueue(value);
        Console.WriteLine("Enqueued item. Big O: O(1)");
    }

    private void DequeueItem()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("Queue is empty.");
            return;
        }

        string value = _items.Dequeue();
        Console.WriteLine($"Dequeued: {value}. Big O: O(1)");
    }

    private void PeekItem()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("Queue is empty.");
            return;
        }

        Console.WriteLine($"Front: {_items.Peek()}. Big O: O(1)");
    }
}
