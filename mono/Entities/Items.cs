using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mono.Entities
{
    public class Item
    {
        public int Position { get; set; }
        public Dictionary<CharacterEffect, int> Effects { get; set; }
        public int LifeSpan = 30;

        public Item(Dictionary<CharacterEffect, int> effects)
        {
            Effects = effects;
        }

        public void Degrade()
        {
            LifeSpan--;
        }
    }

    public class Chest
    {
        public Vector2 Position { get; set; }
        public List<Item> Contents;

        public Chest() //Generic chest with generic item
        {
            
            Contents = new List<Item>();
            Dictionary<CharacterEffect, int> speedyEffect = new Dictionary<CharacterEffect, int>();
            speedyEffect.Add(CharacterEffect.Slow, 10);
            Item speedy = new Item(speedyEffect);
            Contents.Add(speedy);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(TM.GetTexture("wall"), Position, null, Color.White, 0f, new Vector2(16,16), 1f, SpriteEffects.None, Layers.Entity);
        }

    }
}