using Doke.Pokedex;
using Doke.Pokedex.Enum;

public interface IPokemon
{
    string Name { get; set; }
    float Hp { get; set; }
    PokemonType PokemonType { get; set; }
    List<Attack> Attacks { get; set; }
    Attack? NextAttack { get; set; }
    Attack Atacar(IPokemon pokemon, Attack attack);

}