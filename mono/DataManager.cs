using mono.Entities;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime;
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
        public Dictionary<CharacterEffect, bool> Effects { get; set; } = new Dictionary<CharacterEffect, bool>()
        public CharacterData()
        {

        }

        public CharacterData DeepCopy()
        {
            CharacterData newCharacterData = (CharacterData)MemberwiseClone();
            newCharacterData.Name = Name;
            newCharacterData.Texture = Texture;
            newCharacterData.Speed = speed;
            newCharacterData.MaxHP = MaxHP;
            newCharacterData.Range = Range;
            newCharacterData.Damage = Damage;
            newCharacterData.AttackSpeed = AttackSpeed;
            newCharacterData.ProjectileSpeed = ProjectileSpeed;
            newCharacterData.Vision = Vision;
            newCharacterData.MaxIFrames = MaxIFrames;
            newCharacterData.Effects = Effects; // issues with passing dict

            return newCharacterData;
        }

        /*   public CharacterData DeepCopy()
           {
               return new Character()
           }*/
    }
}