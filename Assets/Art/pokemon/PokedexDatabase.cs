using UnityEngine;

[CreateAssetMenu(fileName = "NewPokedex", menuName = "Pokedex/PokedexDatabase")]
public class PokedexDatabase : ScriptableObject
{
    public PokemonData[] pokemons;
}
