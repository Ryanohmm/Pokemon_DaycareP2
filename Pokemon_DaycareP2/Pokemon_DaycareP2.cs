using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PokemonDaycare
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Welcome to the Pokémon Daycare! ===");
            Console.Write("Which Pokémon would you like to leave with us? ");

            string pokemonName = Console.ReadLine()?.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(pokemonName))
            {
                Console.WriteLine("You must enter a Pokémon name.");
                return;
            }

            try
            {
                var pokemon = await GetPokemonData(pokemonName);

                if (pokemon == null || pokemon.Species == null)
                {
                    Console.WriteLine("We couldn't find that Pokémon in our Daycare records.");
                    return;
                }

                var species = await GetPokemonSpeciesData(pokemon.Species.Url);

                if (species == null)
                {
                    Console.WriteLine("We found the Pokémon, but could not retrieve species data.");
                    return;
                }

                // NEW: DateTime check-in timestamp
                DateTime checkInTime = DateTime.Now;

                Console.WriteLine($"\nGreat! {pokemonName.ToUpper()} has been checked in.");
                Console.WriteLine($"Check-In Time: {checkInTime}");

                Console.WriteLine("\n--- Daycare Worker Report ---");

                // Egg groups (now List<T>)
                string eggGroups = species.EggGroups != null && species.EggGroups.Count > 0
                    ? string.Join(", ", species.EggGroups.Select(g => g.Name))
                    : "Unknown";

                Console.WriteLine($"Egg Groups: {eggGroups}");

                // Hatch counter
                Console.WriteLine($"Hatch Counter: {species.HatchCounter} cycles");

                // Steps until hatch
                int stepsPerCycle = 257;
                int totalSteps = species.HatchCounter * stepsPerCycle;
                Console.WriteLine($"Estimated Steps Until Egg Hatches: {totalSteps}");

                // Time until egg can be produced
                int minutesUntilEgg = species.HatchCounter * 3;
                Console.WriteLine($"Estimated Time Until Daycare Can Produce an Egg: {minutesUntilEgg} minutes");

                // NEW: Habitat enum
                Console.WriteLine($"Habitat: {species.Habitat?.ToEnum() ?? Habitat.Unknown}");

                Console.WriteLine("\nYour Pokémon is in good hands!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        // ---------------------------
        // API CALLS WITH ERROR HANDLING
        // ---------------------------

        static async Task<Pokemon?> GetPokemonData(string name)
        {
            try
            {
                using HttpClient client = new HttpClient();
                string url = $"https://pokeapi.co/api/v2/pokemon/{name}";

                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return null;

                string json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Pokemon>(json);
            }
            catch
            {
                return null;
            }
        }

        static async Task<PokemonSpecies?> GetPokemonSpeciesData(string url)
        {
            try
            {
                using HttpClient client = new HttpClient();
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return null;

                string json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<PokemonSpecies>(json);
            }
            catch
            {
                return null;
            }
        }
    }

    // ---------------------------
    // MODELS (UPDATED)
    // ---------------------------

    public class Pokemon
    {
        [JsonPropertyName("species")]
        public SpeciesInfo Species { get; set; }
    }

    public class SpeciesInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; }
    }

    public class PokemonSpecies
    {
        [JsonPropertyName("egg_groups")]
        public List<EggGroup> EggGroups { get; set; }

        [JsonPropertyName("hatch_counter")]
        public int HatchCounter { get; set; }

        // NEW: Habitat (string from API → enum in app)
        [JsonPropertyName("habitat")]
        public HabitatInfo Habitat { get; set; }
    }

    public class EggGroup
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    // ---------------------------
    // ENUM + HABITAT MODEL
    // ---------------------------

    public class HabitatInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        public Habitat ToEnum()
        {
            return Name?.ToLower() switch
            {
                "forest" => Habitat.Forest,
                "grassland" => Habitat.Grassland,
                "mountain" => Habitat.Mountain,
                "rare" => Habitat.Rare,
                "rough-terrain" => Habitat.RoughTerrain,
                "sea" => Habitat.Sea,
                "urban" => Habitat.Urban,
                "cave" => Habitat.Cave,
                _ => Habitat.Unknown
            };
        }
    }

    public enum Habitat
    {
        Unknown,
        Forest,
        Grassland,
        Mountain,
        Rare,
        RoughTerrain,
        Sea,
        Urban,
        Cave
    }
}

