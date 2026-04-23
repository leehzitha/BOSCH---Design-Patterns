using System.Dynamic;
using Doke.Pokedex;
using Doke.Pokedex.Enum;

public class Pokemon : IPokemon
{
    public string Name { get; set; }
    public float Hp { get; set; }
    public PokemonType PokemonType { get; set; }
    public List<Attack> Attacks { get; set; }
    public Attack? NextAttack { get; set; }
    public Pokemon(string name, int hp, PokemonType pokemonType, List<Attack> attacks)
    {
        Name = name;
        Hp = hp;
        PokemonType = pokemonType;
        Attacks = attacks;
    }

    public Attack Atacar(IPokemon pokemon, Attack attack)
    {
        float multiplier = Multiplier.GetMultiplier(this.PokemonType, pokemon.PokemonType);
        var dano = attack.Damage * multiplier;

        pokemon.Hp -= dano;
        return attack;
    }
}

public class Battle (IPokemon pokemon1, IPokemon pokemon2)
{
    public IPokemon Pokemon1 { get; set; } = pokemon1;
    public IPokemon Pokemon2 { get; set; } = pokemon2;

    public void Start()
    {
        while (Pokemon1.Hp > 0 && Pokemon2.Hp > 0)
        {
            var attack1 = Pokemon1.Attacks[Random.Shared.Next(0,5)];
            Pokemon1.Atacar(Pokemon2, attack1); 
            var attack2 = Pokemon2.Attacks[Random.Shared.Next(0,5)];
            Pokemon2.Atacar(Pokemon1, attack2);    

            Console.WriteLine($"{Pokemon1.Name, -40}|      {Pokemon2.Name}");
            Console.WriteLine($"Used: {attack1.Name,-34}|      Used: {attack2.Name}");
            Console.WriteLine($"Hp: {Pokemon1.Hp,-36}|      Hp: {Pokemon2.Hp}");
            Console.WriteLine("--------------------------------------------------------------");
        }
    }
}


