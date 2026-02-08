using Game.Interfaces;
using Game.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{
    public class GameController
    {
        private readonly GameRound _gameRound;
        private readonly IInputReader _inputReader;
        private readonly IOutputWriter _outputWriter;

        public GameController(GameRound gameRound, IInputReader inputReader, IOutputWriter outputWriter)
        {
            _gameRound = gameRound;
            _inputReader = inputReader;
            _outputWriter = outputWriter;
        }

        public void Run()
        {
            bool gameIsOn = true;

            while (gameIsOn)
            {
                var result = _gameRound.Play(
                    number: _inputReader.ReadNumber,
                    output: _outputWriter.WriteLine
                );

                _outputWriter.Write("Хотите сыграть еще? (д/н): ");
                gameIsOn = _inputReader.ReadContinue();
                _outputWriter.WriteLine("");
            }

            _inputReader.WaitForExit();
        }
    }
}
