using Game;
using Game.Infrastructure;
using Game.Interfaces;
using Game.Models;
using Game.Services;

IGameSettings settings = new GameSettings(min: 1, max: 50, attempts: 7);
INumberGenerator generator = new RandomNumberGenerator();

IOutputWriter consoleWriter = new ConsoleOutputWriter();
IOutputWriter logWriter = new FileOutputWriter("game.log");

IOutputWriter compositeWriter = new CompositeOutputWriter(consoleWriter, logWriter);

IInputReader inputReader = new ConsoleInputReader();
var gameRound = new GameRound(generator, settings);

var gameController = new GameController(gameRound, inputReader, compositeWriter);

gameController.Run();