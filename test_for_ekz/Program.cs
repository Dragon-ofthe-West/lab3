using System;

public sealed class GameLogger
{
    private static GameLogger _instance;
    private static readonly object _lock = new object();

    private GameLogger() { }

    public static GameLogger Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new GameLogger();
                    }
                }
            }
            return _instance;
        }
    }

    public void Log(string message)
    {
        Console.WriteLine($"[GAME LOG]: {message}");
    }
}


public class PlayableCharacter
{
    public string Name { get; private set; }
    public CharacterClass CharacterClass { get; private set; }
    public IWeapon Weapon { get; private set; }
    public IArmor Armor { get; private set; }
    public int Health { get; private set; }

    private GameLogger _logger;

    private PlayableCharacter(Builder builder)
    {
        _logger = GameLogger.Instance;
        Name = builder.Name;
        CharacterClass = builder.CharacterClass;
        Weapon = builder.Weapon;
        Armor = builder.Armor;
        Health = CharacterClass.StartingHealth;
    }

    public class Builder
    {
        public string Name { get; private set; }
        public CharacterClass CharacterClass { get; private set; }
        public IWeapon Weapon { get; private set; }
        public IArmor Armor { get; private set; }

        public Builder SetName(string name)
        {
            Name = name;
            return this;
        }

        public Builder SetCharacterClass(CharacterClass characterClass)
        {
            CharacterClass = characterClass;
            return this;
        }

        public Builder SetWeapon(IWeapon weapon)
        {
            Weapon = weapon;
            return this;
        }

        public Builder SetArmor(IArmor armor)
        {
            Armor = armor;
            return this;
        }

        public PlayableCharacter Build()
        {
            return new PlayableCharacter(this);
        }
    }

    public void TakeDamage(int damage)
    {
        int reducedDamage = (int)Math.Round(damage * (1 - Armor.Defense));
        reducedDamage = Math.Max(0, reducedDamage);

        Health -= reducedDamage;
        Armor.Use();
        _logger.Log($"{Name} получил урон: {reducedDamage}");

        if (Health > 0)
        {
            _logger.Log($"У {Name} осталось {Health} здоровья");
        }
    }

    public void Attack(Enemy enemy)
    {
        _logger.Log($"{Name} атакует врага {enemy.Name}");
        Weapon.Use();
        enemy.TakeDamage(Weapon.Damage);
    }

    public bool IsAlive => Health > 0;
}




// Абстрактный класс врага
public abstract class Enemy
{
    public string Name { get; protected set; }
    public int Health { get; protected set; }
    public int Damage { get; protected set; }

    public abstract void TakeDamage(int damage);
    public abstract void Attack(PlayableCharacter player);

    public bool IsAlive => Health > 0;
}

// Интерфейс локации
public interface ILocation
{
    Enemy SpawnEnemy();
}

// Конкретные локации
public class Forest : ILocation
{
    public Enemy SpawnEnemy()
    {
        return new Goblin();
    }
}

public class DragonBarrow : ILocation
{
    public Enemy SpawnEnemy()
    {
        return new Dragon();
    }
}

// Конкретные враги
public class Goblin : Enemy
{
    private GameLogger _logger;

    public Goblin()
    {
        _logger = GameLogger.Instance;
        Name = "Гоблин";
        Health = 50;
        Damage = 10;
    }

    public override void TakeDamage(int damage)
    {
        _logger.Log($"{Name} получает {damage} урона!");
        Health -= damage;
        if (Health > 0)
            _logger.Log($"У {Name} осталось {Health} здоровья");
    }

    public override void Attack(PlayableCharacter player)
    {
        _logger.Log($"{Name} атакует {player.Name}!");
        player.TakeDamage(Damage);
    }
}

public class Dragon : Enemy
{
    private GameLogger _logger;
    private float _resistance;

    public Dragon()
    {
        _logger = GameLogger.Instance;
        Name = "Дракон";
        _resistance = 0.2f;
        Health = 100;
        Damage = 30;
    }

    public override void TakeDamage(int damage)
    {
        damage = (int)Math.Round(damage * (1 - _resistance));
        _logger.Log($"{Name} получает {damage} урона!");
        Health -= damage;
        if (Health > 0)
            _logger.Log($"У {Name} осталось {Health} здоровья");
    }

    public override void Attack(PlayableCharacter player)
    {
        _logger.Log("Дракон дышит огнем!");
        player.TakeDamage(Damage);
    }
}



// Интерфейсы снаряжения
public interface IWeapon
{
    int Damage { get; }
    void Use();
}

public interface IArmor
{
    float Defense { get; }
    void Use();
}

// Абстрактная фабрика
public interface IEquipmentChest
{
    IWeapon GetWeapon();
    IArmor GetArmor();
}

// Конкретные фабрики
public class WarriorEquipmentChest : IEquipmentChest
{
    public IWeapon GetWeapon() => new Sword();
    public IArmor GetArmor() => new HeavyArmor();
}

public class MagicalEquipmentChest : IEquipmentChest
{
    public IWeapon GetWeapon() => new Staff();
    public IArmor GetArmor() => new Robe();
}

public class ThiefEquipmentChest : IEquipmentChest
{
    public IWeapon GetWeapon() => new Bow();
    public IArmor GetArmor() => new LightArmor();
}

// Конкретное снаряжение
public class Sword : IWeapon
{
    public int Damage => 20;
    private GameLogger _logger;

    public Sword()
    {
        _logger = GameLogger.Instance;
    }

    public void Use()
    {
        _logger.Log("Удар мечом!");
    }
}

public class Bow : IWeapon
{
    public int Damage
    {
        get
        {
            double roll = new Random().NextDouble();
            if (roll <= 0.3)
            {
                _logger.Log("Критический урон!");
                return 15 * 2;
            }
            return 15;
        }
    }

    private GameLogger _logger;

    public Bow()
    {
        _logger = GameLogger.Instance;
    }

    public void Use()
    {
        _logger.Log("Выстрел из лука!");
    }
}

public class Staff : IWeapon
{
    public int Damage
    {
        get
        {
            double roll = new Random().NextDouble();
            double factor = 1 + (roll * 2 * 0.2 - 0.2);
            return (int)Math.Round(25 * factor);
        }
    }

    private GameLogger _logger;

    public Staff()
    {
        _logger = GameLogger.Instance;
    }

    public void Use()
    {
        _logger.Log("Воздух накаляется, из посоха вылетает огненный шар!");
    }
}

public class HeavyArmor : IArmor
{
    public float Defense => 0.3f;
    private GameLogger _logger;

    public HeavyArmor()
    {
        _logger = GameLogger.Instance;
    }

    public void Use()
    {
        _logger.Log("Тяжелая броня блокирует значительную часть урона");
    }
}

public class LightArmor : IArmor
{
    public float Defense => 0.2f;
    private GameLogger _logger;

    public LightArmor()
    {
        _logger = GameLogger.Instance;
    }

    public void Use()
    {
        _logger.Log("Легкая броня блокирует урон");
    }
}

public class Robe : IArmor
{
    public float Defense => 0.1f;
    private GameLogger _logger;

    public Robe()
    {
        _logger = GameLogger.Instance;
    }

    public void Use()
    {
        _logger.Log("Роба блокирует немного урона");
    }
}

