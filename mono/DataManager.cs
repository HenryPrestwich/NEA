using mono.Entities;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace mono
{
    public static class DM
    {
        private static Dictionary<CharacterType, CharacterData> CharacterData;


        public static void ReadJSON()
        {
            string json = File.ReadAllText("..\\..\\..\\Data\\Characters.json");

            JsonSerializerOptions options = new JsonSerializerOptions();
            options.Converters.Add(new JsonStringEnumConverter());


            List<CharacterData> characterdata = JsonSerializer.Deserialize<List<CharacterData>>(json, options);

            CharacterData = characterdata.ToDictionary(e => e.Name);
        }

        public static CharacterData GetData(CharacterType name)
        {
            return CharacterData[name];
        }
    }

    public class CharacterData
    {
        public CharacterType Name { get; set; }
        public string Texture { get; set; }
        private int speed;
        public int Speed
        {
            get
            {
                if (this.Effects[CharacterEffect.Slow] == true)
                {
                    return ((int)(this.speed * 0.8));
                }
                return this.speed;
            }
            set => speed = value;
        }
        public int MaxHP { get; set; }
        public int Range { get; set; }
        public int Damage { get; set; }
        public int AttackSpeed { get; set; }
        public int ProjectileSpeed { get; set; }
        public int Vision { get; set; }
        public int MaxIFrames { get; set; }
        public Dictionary<CharacterEffect, bool> Effects { get; set; } = new Dictionary<CharacterEffect, bool>();
    }
}