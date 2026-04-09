using DungeonTurnManager;
internal class Program
{
    private static void Main(string[] args)
    {
        Queue<Hero> heroes = new Queue<Hero>();
        Stack<string> actions = new Stack<string>();

        heroes.Enqueue(new Hero("Bob", "Warrior"));
        heroes.Enqueue(new Hero("Wanda", "Mage"));
        heroes.Enqueue(new Hero("Jim", "Rouge"));

        for (int i = 0; i < 10; i++)
        {
            var hero = heroes.Dequeue();
            Console.WriteLine($"{hero.Name} takes a turn!");
            string action = $"{hero.Name} attacks for 10 damage";
            Console.WriteLine(action);
            actions.Push(action);
            heroes.Enqueue(hero);
            Console.WriteLine("Press ENTER to continue, or type 'undo' to undo last action");
            string response = Console.ReadLine();
            if (response == "undo")
            {
                string undoneAction = actions.Pop();
                Console.WriteLine($"Undoing: {undoneAction}");
            }
        }
        Console.WriteLine("Battle Complete!");
    }
}