using UnityEngine;

[CreateAssetMenu(fileName = "NewPokemon", menuName = "Pokedex/Pokemon")]
public class PokemonData : ScriptableObject
{
    public int id;                       // Numéro Pokédex
    public string nom;                   // Nom
    public string categorie;
    public string description;           // Description
    public string hauteur;
    public string poids;
    public string[] types;               // Exemple: ["Feu"], ["Eau", "Vol"]
    public string[] zones;               // Endroits où le trouver
    public Sprite image;                 // Sprite ou illustration
    public Sprite empreinte;             // Sprite d’empreinte
}
