using Doke.Pokedex;
using Doke.Pokedex.Enum;

Console.WriteLine(new string('=',40) + "Poke Battle!" + new string('=',40));
Console.WriteLine("");


List<Attack> NecrozmaAttacks = [
    new Attack("Photon Geyser", 10, PokemonType.Psychic),
    new Attack("Prismatic Laser", 16, PokemonType.Psychic),
    new Attack("Night Slash", 7, PokemonType.Dark),
    new Attack("Iron Defense", 0, PokemonType.Steel),
    new Attack("Light That Burns the Sky", 20, PokemonType.Psychic)
];

List<Attack> SquirtleAttacks = [
    new Attack("Water Gun", 4, PokemonType.Water),
    new Attack("Withdraw", 0, PokemonType.Water),
    new Attack("Bubble Beam", 6, PokemonType.Water),
    new Attack("Rapid Spin", 5, PokemonType.Normal),
    new Attack("Hydro Pump", 11, PokemonType.Water)
];

List<Attack> DittoAttacks = [
    new Attack("Transform", 0, PokemonType.Psychic)
];

Pokemon Necrozma = new Pokemon("Necrozma", 100, PokemonType.Psychic, NecrozmaAttacks);
Pokemon Squirtle = new Pokemon("Squirtle", 100, PokemonType.Water, SquirtleAttacks);
Pokemon Ditto = new Pokemon("Ditto", 100, PokemonType.Normal, DittoAttacks);
Battle batalha = new Battle(Necrozma, Squirtle);
batalha.Start();
