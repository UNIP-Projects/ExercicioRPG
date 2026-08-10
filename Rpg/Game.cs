using RpgGame.Core.Items;
using RpgGame.Systems;

namespace RpgGame;

/// <summary>
/// Loop principal do jogo e menus em PT-BR.
/// </summary>
public class Game
{
    private Player? _player;
    private readonly World _world = new();
    private readonly BattleSystem _battleSystem = new();
    private Quest? _activeQuest;

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n=== RPG de Terminal (.NET 8) ===");
            Console.WriteLine("1) Novo Jogo  2) Carregar  3) Sair");
            Console.Write("Seleção: ");
            var choice = Console.ReadLine();
            if (choice == "1") NewGame();
            else if (choice == "2") LoadGame();
            else if (choice == "3") return;
            else Console.WriteLine("Opção inválida.");
        }
    }

    private void NewGame()
    {
        Console.Write("Informe seu nome: ");
        string name = Console.ReadLine() ?? "Herói";
        Console.WriteLine("Escolha classe: 1) Guerreiro  2) Mago  3) Arqueiro");
        Console.Write("> ");
        var c = Console.ReadLine();
        PlayerClass cls = c switch
        {
            "1" => PlayerClass.Guerreiro,
            "2" => PlayerClass.Mago,
            "3" => PlayerClass.Arqueiro,
            _ => PlayerClass.Guerreiro
        };
        _player = new Player(name, cls);
        Console.WriteLine($"Bem-vindo, {_player.Name} {_player.Class}! Vamos começar.");
        MainLoop();
    }

    private void LoadGame()
    {
        var state = SaveSystem.Load();
        if (state == null) return;
        _player = new Player(state.PlayerName, state.PlayerClass)
        {
            // Sobrescreve Stats
        };
        // Copia stats
        _player.Stats.Level = state.Stats.Level;
        _player.Stats.XP = state.Stats.XP;
        _player.Stats.XPToNext = state.Stats.XPToNext;
        _player.Stats.MaxHP = state.Stats.MaxHP;
        _player.Stats.HP = state.Stats.HP;
        _player.Stats.MaxMP = state.Stats.MaxMP;
        _player.Stats.MP = state.Stats.MP;
        _player.Stats.Attack = state.Stats.Attack;
        _player.Stats.Defense = state.Stats.Defense;
        _player.Stats.Speed = state.Stats.Speed;

        foreach (var itemName in state.InventoryItems)
        {
            // Reconstrói itens simples por nome
            if (itemName == "Poção de HP") _player.Inventory.Add(new Consumable { Name = itemName, Description = "Recupera 25 HP.", HpRestore = 25 });
            else if (itemName == "Poção de MP") _player.Inventory.Add(new Consumable { Name = itemName, Description = "Recupera 15 MP.", MpRestore = 15 });
            else if (itemName == "Espada Simples") _player.Inventory.Add(new Equipment { Name = itemName, Description = "+2 ATK.", AttackBonus = 2, Slot = EquipmentSlot.Weapon });
            else if (itemName == "Armadura de Couro") _player.Inventory.Add(new Equipment { Name = itemName, Description = "+1 DEF.", DefenseBonus = 1, Slot = EquipmentSlot.Armor });
        }

        _activeQuest = state.Quest;
        if (Enum.TryParse<World.Area>(state.CurrentArea, out var area))
        {
            _world.MoveTo(area);
        }
        Console.WriteLine($"Bem-vindo de volta, {_player.Name}! Jogo carregado.");
        MainLoop();
    }

    private void MainLoop()
    {
        if (_player == null) return;
        _world.ShowArea();
        EnsureIntroQuest();

        while (_player!.Stats.IsAlive)
        {
            Console.WriteLine("\nAções: 1) Explorar  2) Inventário  3) Status  4) Falar com NPC  5) Mover  6) Salvar  7) Sair ao Menu");
            Console.Write("Seleção: ");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Explore();
                    break;
                case "2":
                    InventoryMenu();
                    break;
                case "3":
                    ShowStatus();
                    break;
                case "4":
                    TalkToNpc();
                    break;
                case "5":
                    MoveMenu();
                    break;
                case "6":
                    SaveGame();
                    break;
                case "7":
                    return;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }

        Console.WriteLine("Seu HP chegou a 0. Retornando ao menu inicial.");
    }

    private void Explore()
    {
        var enemy = _world.RandomEncounter();
        if (enemy == null)
        {
            Console.WriteLine("Nenhum encontro desta vez.");
            return;
        }

        // Habilidade de cura para alguns inimigos
        enemy.Skills.Add(new Skill { Name = "Grito de Guerra", Description = "Ataque forte.", MpCost = 3, Power = 3, Cooldown = 2, DamageType = DamageType.Fisico });
        enemy.Skills.Add(new Skill { Name = "Auto-Cura", Description = "Recupera HP.", MpCost = 4, Power = 12, Cooldown = 3, DamageType = DamageType.Magico, IsHealing = true });

        bool victory = _battleSystem.StartBattle(_player!, enemy);
        if (victory)
        {
            _activeQuest?.RegisterKill();
            Console.WriteLine(_activeQuest?.Completed == true ? "Missão completa! Vá falar com o NPC." : "Progresso na missão atualizado.");
        }
    }

    private void InventoryMenu()
    {
        var items = _player!.Inventory.Items.ToList();
        if (items.Count == 0)
        {
            Console.WriteLine("Inventário vazio.");
            return;
        }
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}) {items[i].Name} - {items[i].Description}");
        }
        Console.WriteLine("a) Equipar  |  b) Voltar");
        Console.Write("Seleção: ");
        var sel = Console.ReadLine();
        if (sel == "a")
        {
            var eqs = items.OfType<Equipment>().ToList();
            if (eqs.Count == 0)
            {
                Console.WriteLine("Nenhum equipamento disponível.");
                return;
            }
            for (int i = 0; i < eqs.Count; i++) Console.WriteLine($"{i + 1}) {eqs[i].Name}");
            Console.Write("Escolha para equipar: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx >= 1 && idx <= eqs.Count)
            {
                _player!.Equip(eqs[idx - 1]);
                Console.WriteLine("Equipado.");
            }
        }
    }

    private void ShowStatus()
    {
        var s = _player!.Stats;
        Console.WriteLine($"\n{_player!.Name} ({_player!.Class}) - Nível {s.Level} XP {s.XP}/{s.XPToNext}");
        Console.WriteLine($"HP {s.HP}/{s.MaxHP} | MP {s.MP}/{s.MaxMP}");
        Console.WriteLine($"ATK {s.Attack} DEF {s.Defense} SPD {s.Speed}");
    }

    private void TalkToNpc()
    {
        if (_world.CurrentArea != World.Area.Cidade)
        {
            Console.WriteLine("Não há NPC aqui.");
            return;
        }
        Console.WriteLine("Você fala com o Ancião da Vila: \"Derrote 2 inimigos para proteger a cidade!\".");
        _activeQuest?.TalkToNpc();
        Console.WriteLine(_activeQuest?.Completed == true ? "Missão concluída! Receba sua recompensa." : "Continue a lutar para completar a missão.");
        if (_activeQuest?.Completed == true)
        {
            Console.WriteLine($"Recompensa: {_activeQuest!.RewardXp} XP e item '{_activeQuest.RewardItem}'.");
            _player!.Stats.AddXP(_activeQuest.RewardXp);
            if (_activeQuest.RewardItem == "Poção de HP") _player.Inventory.Add(new Consumable { Name = "Poção de HP", Description = "Recupera 25 HP.", HpRestore = 25 });
            _activeQuest = null; // limpa missão
        }
    }

    private void MoveMenu()
    {
        Console.WriteLine("Mover para: 1) Cidade  2) Floresta  3) Caverna");
        Console.Write("Seleção: ");
        var sel = Console.ReadLine();
        if (sel == "1") _world.MoveTo(World.Area.Cidade);
        else if (sel == "2") _world.MoveTo(World.Area.Floresta);
        else if (sel == "3") _world.MoveTo(World.Area.Caverna);
    }

    private void SaveGame()
    {
        if (_player == null) return;
        var state = new GameState
        {
            PlayerName = _player.Name,
            PlayerClass = _player.Class,
            Stats = _player.Stats,
            InventoryItems = _player.Inventory.Items.Select(i => i.Name).ToList(),
            CurrentArea = _world.CurrentArea.ToString(),
            Quest = _activeQuest
        };
        SaveSystem.Save(state);
    }

    private void EnsureIntroQuest()
    {
        if (_activeQuest == null)
        {
            _activeQuest = new Quest
            {
                Title = "Defenda a Cidade",
                Description = "Fale com o Ancião e derrote 2 inimigos.",
                TargetKills = 2,
                RewardXp = 40,
                RewardItem = "Poção de HP"
            };
        }
    }
}