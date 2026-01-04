internal static class ConsoleUI
{
    public static void Run()
    {
        List<IDataStructureDemo> demos = new()
        {
            new ArrayDemo(),
            new LinkedListDemo(),
            new StackDemo(),
            new QueueDemo()
        };

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Data Structures Practice");
            Console.WriteLine("------------------------");
            for (int i = 0; i < demos.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {demos[i].Name}");
            }
            Console.WriteLine("0) Exit");

            int choice = UserInput.ReadInt("Select an option: ", 0, demos.Count);
            if (choice == 0)
            {
                return;
            }

            demos[choice - 1].Run();
        }
    }
}
