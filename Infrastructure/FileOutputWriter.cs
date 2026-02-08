using Game.Interfaces;

namespace Game.Infrastructure
{
    //SRP
    public class FileOutputWriter : IOutputWriter
    {
        private readonly string _filePath;

        public FileOutputWriter(string filePath)
        {
            _filePath = filePath;
        }
        public void Write(string message) => File.AppendAllText(_filePath, message);
        public void WriteLine(string message) => File.AppendAllText(_filePath, message + Environment.NewLine);
    }
}