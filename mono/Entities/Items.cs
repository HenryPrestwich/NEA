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

        public Item()
        {
            
        }

        public void Draw(SpriteBatch spriteBatch)
        {

        }
    }

    public class Chest
    {
        public Vector2 Position { get; set; }
        public List<Item> Contents;

        public Chest() //Generic chest with generic item
        {
            
            
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            
        }

    }

    public class StatModifier
    {
        public Stats Stat {  get; set; }
        public char ModifyType { get; set; }
        public int Modification { get; set; }

        public StatModifier()
        {

        }
    }


    public enum Stats
    {
        Speed = 0,
        MaxHP,
        Range,
        Damage,
        AttackSpeed,
        ProjectileSpeed,
        Vision,
        MaxIFrames
    }
}