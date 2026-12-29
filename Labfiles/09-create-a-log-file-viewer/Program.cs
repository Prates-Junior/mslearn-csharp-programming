// Log a new event
string logfile = "logFile.txt";
string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

File.AppendAllText(logfile, $"{timestamp} , $[{timestamp}] , Application started\n");
Console.WriteLine("Event Logged\n");

// Read back every logged event

// Count the logged events
