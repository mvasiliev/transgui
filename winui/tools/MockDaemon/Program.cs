using MockDaemon;

// Usage: MockDaemon [port] [torrentCount] [user:password] [moveSeconds] [block]
var port = args.Length > 0 ? int.Parse(args[0]) : 9091;
var count = args.Length > 1 ? int.Parse(args[1]) : 25;
using var daemon = new Daemon(port, count, args.Length > 2 ? args[2] : null) 
{
    Log = Console.WriteLine,
    MoveTime = TimeSpan.FromSeconds(args.Length > 3 ? double.Parse(args[3], System.Globalization.CultureInfo.InvariantCulture) : 0),
    MoveBlocks = args.Contains("block")
};
Console.WriteLine($"Mock Transmission daemon: http://127.0.0.1:{port}/transmission/rpc");
await Task.Delay(Timeout.Infinite);
