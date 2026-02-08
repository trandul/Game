using Game.Interfaces;
using Game.Models;

namespace Game.Services
{
    //SRP
    public class GameRound
    {
        private readonly INumberGenerator _generator;
        private readonly IGameSettings _settings;

        public GameRound(INumberGenerator generator, IGameSettings settings)
        {
            _generator = generator;
            _settings = settings;
        }

        public GameResult Play(Func<int> number, Action<string> output)
        {
            int targetNumber = _generator.Generate(_settings.MinNumber, _settings.MaxNumber);
            output($"Угадайте число от {_settings.MinNumber} до {_settings.MaxNumber}");
            output($"У Вас {_settings.MaxAttempts} попыток\n");

            for (int attempt = 1; attempt <= _settings.MaxAttempts; attempt++)
            {
                output($"Попытка {attempt}/{_settings.MaxAttempts}: ");
                int guess = number();

                if (guess == targetNumber)
                {
                    output($"Поздравляем! Вы угадали число {targetNumber} за {attempt} попыток!\n");
                    return new GameResult(true, attempt, targetNumber);
                }

                output(guess < targetNumber ? "Больше\n" : "Меньше\n");
            }

            output($"Вы проиграли! Загаданное число было: {targetNumber}\n");
            return new GameResult(false, _settings.MaxAttempts, targetNumber);
        }
    }
}
