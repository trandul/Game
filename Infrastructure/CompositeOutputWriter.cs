using Game.Interfaces;

namespace Game.Infrastructure
{
    public class CompositeOutputWriter : IOutputWriter
    {
        private readonly List<IOutputWriter> _writers;

        public CompositeOutputWriter(params IOutputWriter[] writers)
        {
            _writers = new List<IOutputWriter>(writers);
        }

        public void AddWriter(IOutputWriter writer) => _writers.Add(writer);

        public void Write(string message)
        {
            foreach (var writer in _writers)
                writer.Write(message);
        }

        public void WriteLine(string message)
        {
            foreach (var writer in _writers)
                writer.WriteLine(message);
        }
    }
}