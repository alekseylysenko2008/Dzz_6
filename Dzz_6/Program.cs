//1
using System.Collections.Concurrent;

//var queue = new ConcurrentQueue<int>();
//int count = 0;
//bool working = true;

//for (int i = 0; i < 5; i++)
//{
//    _ = Task.Run(() =>
//    {
//        var random = new Random();
//        while (working)
//        {
//            var value = random.Next(0, 100);
//            queue.Enqueue(value);
//        }
//    });
//}
//_ = Task.Run(() =>
//{
//    while (working)
//    {
//        if (queue.TryDequeue(out var value))
//        {
//            count++;
//            Console.WriteLine($"Dequeue: {value}");
//        }
//    }
//});
//Thread.Sleep(10000);
//working = false;

//Console.WriteLine($"Processed: {count}");


//2
//var words = new string[]
//{ "IT", "STEP", "Programm", "visual", "studio" };

//var dict = new ConcurrentDictionary<string, int>();
//var cts = new CancellationTokenSource();

//for (int i = 0; i < 5; i++)
//{
//    _ = Task.Run(() =>
//    {
//        var random = new Random();
//        while (!cts.Token.IsCancellationRequested)
//        {
//            var word = words[random.Next(words.Length)];
//            dict.AddOrUpdate(word, 1, (key, oldValue) => oldValue + 1);
//        }
//    });
//}
//Thread.Sleep(10000);
//cts.Cancel();

//Console.WriteLine("Statistics:");
//foreach (var item in dict)
//{
//    Console.WriteLine($"{item.Key}: {item.Value}");
//}


//3
//var dishes = new string[]
//{ "Borsh", "Pizza", "Salad", "Sushi" };

//var collection = new BlockingCollection<string>(10);

//_ = Task.Run(() =>
//{
//    var random = new Random();
//    for (int i = 0; i < 20; i++)
//    {
//        var dish = dishes[random.Next(dishes.Length)];
//        collection.Add(dish);
//        //Console.WriteLine($"Cook cooked: {dish}");

//        Thread.Sleep(500);
//    }
//});

//for (int i = 0; i < 20; i++)
//{
//    string dish = collection.Take();
//    Console.WriteLine($"Waiter served: {dish}");
//}

//Console.WriteLine("Finished...");


//4
//var bag = new ConcurrentBag<int>();

//int start = 1;
//int end = 100000;
//int range = (end - start + 1) / 4;

//var tasks = new List<Task>();

//for (int i = 0; i < 4; i++)
//{
//    int from = start + i * range;
//    int to = 0;
//    if (i == 3)
//    {
//        to = end;
//    }
//    else
//    {
//        to = from + range - 1;
//    }
//    tasks.Add(Task.Run(() =>
//    {
//        for (int number = from; number <= to; number++)
//        {
//            bool isPrime = true;
//            if (number < 2)
//            {
//                isPrime = false;
//            }
//            else
//            {
//                for (int j = 2; j * j <= number; j++)
//                {
//                    if (number % j == 0)
//                    {
//                        isPrime = false;
//                        break;
//                    }
//                }
//            }
//            if (isPrime)
//            {
//                bag.Add(number);
//            }
//        }
//    }));
//}
//await Task.WhenAll(tasks);

//Console.WriteLine($"Prime count: {bag.Count}");
//Console.WriteLine($"Max prime: {bag.Max()}");


//5
//string[] ips = new string[1000000];
//var random = new Random();
//for (int i = 0; i < ips.Length; i++)
//{
//    ips[i] = $"192.168.{random.Next(1, 6)}.{random.Next(1, 255)}";
//}
//var dict = new ConcurrentDictionary<string, int>();

//Parallel.For(0, ips.Length, i =>
//{
//    dict.AddOrUpdate(ips[i], 1, (key, oldValue) => oldValue + 1);
//});
//var maxIp = "";
//var maxCount = 0;

//foreach (var item in dict)
//{
//    if (item.Value > maxCount)
//    {
//        maxCount = item.Value;
//        maxIp = item.Key;
//    }
//}
//Console.WriteLine($"Top IP: {maxIp}");
//Console.WriteLine($"Requests: {maxCount}");


//6
var warehouse = new ConcurrentDictionary<string, int>();

warehouse.TryAdd("Apple", 100);
warehouse.TryAdd("Banana", 100);
warehouse.TryAdd("Milk", 100);
warehouse.TryAdd("Bread", 100);
var cts = new CancellationTokenSource();
var random = new Random();
int time = random.Next(10000, 15001);

for (int i = 0; i < 3; i++)
{
    _ = Task.Run(() =>
    {
        var rnd = new Random();
        string[] products = { "Apple", "Banana", "Milk", "Bread" };
        while (!cts.Token.IsCancellationRequested)
        {
            string product = products[rnd.Next(products.Length)];
            int count = rnd.Next(1, 6);
            warehouse.AddOrUpdate(product, count, (key, oldValue) => oldValue + count);
            Thread.Sleep(100);
        }
    });
}
for (int i = 0; i < 3; i++)
{
    _ = Task.Run(() =>
    {
        var rnd = new Random();
        string[] products = { "Apple", "Banana", "Milk", "Bread" };
        while (!cts.Token.IsCancellationRequested)
        {
            string product = products[rnd.Next(products.Length)];
            int count = rnd.Next(1, 6);
            warehouse.AddOrUpdate(product, 0, (key, oldValue) =>
            {
                if (oldValue >= count)
                {
                    return oldValue - count;
                }
                return oldValue;
            });
            Thread.Sleep(100);
        }
    });
}

Thread.Sleep(time);
cts.Cancel();
foreach (var item in warehouse)
{
    Console.WriteLine($"{item.Key}: {item.Value}");
}