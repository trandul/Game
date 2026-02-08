namespace Game.Interfaces
{
    public interface IInputReader
    {
        int ReadNumber();
        bool ReadContinue();
        void WaitForExit();
    }
}
