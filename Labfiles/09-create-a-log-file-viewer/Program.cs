// Log a new event
string logfile = "logFile.txt";
string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

File.AppendAllText(logfile, $"[{timestamp}] , Application started\n");

Console.WriteLine("Event Logged\n");

// Read back every logged event
Console.WriteLine("Event History:");
using StreamReader reader = new StreamReader(logfile);
{
    string line;
    while ((line = reader.ReadLine()) != null)
    {
        Console.WriteLine(line);
    }
}

// Count the logged events
