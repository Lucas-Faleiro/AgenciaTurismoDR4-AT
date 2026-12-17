namespace AgenciaDeTurismo.Services
{
    public class LogService
    {
        private const string CaminhoArquivo = "logs.txt";
        private static readonly List<string> Memoria = new();

        public static void LogToConsole(string msg) => Console.WriteLine(msg);

        public static void LogToFile(string msg) => File.AppendAllText(CaminhoArquivo, msg + Environment.NewLine);

        public static void LogToMemory(string msg) => Memoria.Add(msg);

        public static Action<string> LogsHandler()
        {
            Action<string> handler = LogToConsole;
            handler += LogToFile;
            handler += LogToMemory;
            return handler;
        }
    }
}
