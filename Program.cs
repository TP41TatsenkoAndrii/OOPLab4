using System;
using System.Collections.Generic;
using System.Linq;

namespace StarWarsLab4
{
    // ===================== ENTITIES =====================

    public enum AccountType
    {
        JediOrder,
        GalacticEmpire,
        RebelAlliance
    }

    public class Player
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public AccountType AccountType { get; set; }
        public int Rating { get; set; }
    }

    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Planet { get; set; }
    }

    // ===================== DB CONTEXT =====================

    public class StarWarsDbContext
    {
        public List<Player> Players { get; set; } = new();
        public List<Game> Games { get; set; } = new();

        public StarWarsDbContext()
        {
            Seed();
        }

        private void Seed()
        {
            Players.Add(new Player { Id = 1, Name = "Люк Скайвокер", AccountType = AccountType.JediOrder, Rating = 1200 });
            Players.Add(new Player { Id = 2, Name = "Дарт Вейдер", AccountType = AccountType.GalacticEmpire, Rating = 1500 });

            Games.Add(new Game { Id = 1, Title = "Битва при Явiнi", Planet = "Явiн IV" });
            Games.Add(new Game { Id = 2, Title = "Тренування на Дагобi", Planet = "Дагобi" });
        }
    }

    // ===================== REPOSITORY =====================

    public interface IPlayerRepository
    {
        List<Player> GetAll();
        void Add(Player player);
        Player GetById(int id);
    }

    public class PlayerRepository : IPlayerRepository
    {
        private readonly StarWarsDbContext _db;

        public PlayerRepository(StarWarsDbContext db)
        {
            _db = db;
        }

        public List<Player> GetAll() => _db.Players;

        public Player GetById(int id) => _db.Players.FirstOrDefault(p => p.Id == id);

        public void Add(Player player)
        {
            player.Id = _db.Players.Count + 1;
            _db.Players.Add(player);
        }
    }

    // ===================== SERVICE =====================

    public interface IPlayerService
    {
        void ShowPlayers();
        void AddPlayer(string name, AccountType type);
        void SimulateBattle(int id1, int id2);
    }

    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository _repo;

        public PlayerService(IPlayerRepository repo)
        {
            _repo = repo;
        }

        public void ShowPlayers()
        {
            foreach (var p in _repo.GetAll())
                Console.WriteLine($"{p.Id}. {p.Name} | {p.AccountType} | Rating: {p.Rating}");
        }

        public void AddPlayer(string name, AccountType type)
        {
            _repo.Add(new Player { Name = name, AccountType = type, Rating = 1000 });
            Console.WriteLine("Гравця додано.");
        }

        public void SimulateBattle(int id1, int id2)
        {
            var p1 = _repo.GetById(id1);
            var p2 = _repo.GetById(id2);

            if (p1 == null || p2 == null)
            {
                Console.WriteLine("Гравця не знайдено.");
                return;
            }

            var winner = new Random().Next(2) == 0 ? p1 : p2;
            winner.Rating += 100;

            Console.WriteLine($"Переможець: {winner.Name}");
        }
    }

    // ===================== COMMAND INTERFACE =====================

    public interface ICommand
    {
        string Name { get; }
        string Description { get; }
        void Execute();
    }

    // ===================== COMMANDS =====================

    public class ShowPlayersCommand : ICommand
    {
        private readonly IPlayerService _service;

        public ShowPlayersCommand(IPlayerService service)
        {
            _service = service;
        }

        public string Name => "players";
        public string Description => "Показати всiх гравцiв";

        public void Execute()
        {
            _service.ShowPlayers();
        }
    }

    public class AddPlayerCommand : ICommand
    {
        private readonly IPlayerService _service;

        public AddPlayerCommand(IPlayerService service)
        {
            _service = service;
        }

        public string Name => "add";
        public string Description => "Додати нового гравця";

        public void Execute()
        {
            Console.Write("Iм'я: ");
            string name = Console.ReadLine();

            Console.Write("Тип (0-Jedi,1-Empire,2-Rebel): ");
            int type = int.Parse(Console.ReadLine());

            _service.AddPlayer(name, (AccountType)type);
        }
    }

    public class BattleCommand : ICommand
    {
        private readonly IPlayerService _service;

        public BattleCommand(IPlayerService service)
        {
            _service = service;
        }

        public string Name => "battle";
        public string Description => "Запустити битву між двома гравцями";

        public void Execute()
        {
            Console.Write("ID першого: ");
            int id1 = int.Parse(Console.ReadLine());

            Console.Write("ID другого: ");
            int id2 = int.Parse(Console.ReadLine());

            _service.SimulateBattle(id1, id2);
        }
    }

    // ===================== PROGRAM =====================

    class Program
    {
        static void Main()
        {
            var db = new StarWarsDbContext();
            var repo = new PlayerRepository(db);
            var service = new PlayerService(repo);

            List<ICommand> commands = new List<ICommand>
    {
        new ShowPlayersCommand(service),
        new AddPlayerCommand(service),
        new BattleCommand(service)
    };

            Console.WriteLine("Star Wars Console System");
            Console.WriteLine("Введiть команду (help для списку, exit для виходу)");

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine();

                if (input == "exit")
                {
                    break;
                }

                if (input == "help")
                {
                    foreach (var cmd in commands)
                    {
                        Console.WriteLine($"{cmd.Name} - {cmd.Description}");
                    }
                    continue;
                }

                ICommand command = null;

                foreach (var cmd in commands)
                {
                    if (cmd.Name == input)
                    {
                        command = cmd;
                        break;
                    }
                }

                if (command != null)
                {
                    command.Execute();
                }
                else
                {
                    Console.WriteLine("Невiдома команда");
                }
            }
        }

    }
}

