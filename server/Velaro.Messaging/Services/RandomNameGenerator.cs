using System;

namespace Velaro.Messaging.Services
{
    public static class RandomNameGenerator
    {
        private static readonly Random Random = new Random();

        private static readonly string[] Adjectives = {
            "Agreeable",
            "Amiable",
            "Bright",
            "Charming",
            "Creative",
            "Determined",
            "Energetic",
            "Friendly",
            "Generous",
            "Imaginative",
            "Polite",
            "Likable",
            "Sincere",
            "Helpful",
            "Kind",
            "Diligent",
            "Patient",
            "Dynamic",
            "Sincere",
            "Thoughtful",
            "Nice",
            "Optimistic",
            "Considerate",
            "Brave",
            "Tame",
            "Cool",
            "Good"
        };

        private static readonly string[] Nouns = {
            "Leaf",
            "Plant",
            "Quilt",
            "Guitar",
            "Engine",
            "Celery",
            "Carrot",
            "Apple",
            "Fire",
            "Clover",
            "Bike",
            "Basket",
            "Tiger",
            "Book",
            "Straw",
            "Pizza",
            "Ghost",
            "Hammer",
            "Button",
            "Suit",
            "Stamp",
            "Coat",
            "Moon",
            "Plane",
            "Book",
            "Wing",
            "Circle",
            "Ocean",
            "Harbor",
            "Spark",
            "Knot",
            "Soda",
            "Paper",
            "Pail",
            "Crate",
            "Bike"
        };

        public static string Generate()
        {
            return $"{GetFirstPart()}-{GetSecondPart()}-{GetThirdPart()}";
        }

        private static string GetFirstPart()
        {
            var index = Random.Next(0, Adjectives.Length - 1);
            return Adjectives[index];
        }
        
        private static string GetSecondPart()
        {
            var index = Random.Next(0, Nouns.Length - 1);
            return Nouns[index];
        }
        
        private static int GetThirdPart()
        {
            return Random.Next(100, 999);
        }
    }
}
