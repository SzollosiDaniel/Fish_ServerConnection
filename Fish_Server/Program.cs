namespace Fish_Server
{
    public class Program
    {
        static List<Fish> fishes;
        static async Task Main(string[] args)
        {
            ServerConnection connection = new ServerConnection("http://127.1.1.1:3000");
            //await connection.PostFish("Bohóc hal", 1.1);
            fishes = await connection.GetFishes();
            fishes.ForEach(f => Console.WriteLine(f.ToString()));
            Console.WriteLine($"Összesen {fishes.Count} hal van");
            Console.WriteLine($"A halak összsúlya: " + fishes.Sum(x => x.weight));
        }
    }
}
