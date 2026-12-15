using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace mono.Entities
{
    public static class CM
    {
        public static List<Enemy> EnemyList { get; private set; } = new List<Enemy>();
        public static Player Player { get; private set; }


        public static void CreatePlayer(Vector2 position, CharacterType playerType, Map map)
        {
            if (Player == null)
            {
                Player = new Player(position, DM.GetData(playerType), map);
            }
        }

        public static void CreateEnemy(Vector2 position, CharacterType enemyType, Map map)
        {
            EnemyList.Add(new Enemy(position, DM.GetData(enemyType), map));
        }

        public static void DrawCharacters(SpriteBatch spritebatch)
        {
            Player.Draw(spritebatch);
            foreach (Enemy enemy in EnemyList)
            {
                enemy.Draw(spritebatch);
            }
        }

        public static void UpdateCharacters(int gameClock, Map map)
        {
            

            for (int i = 0; i < EnemyList.Count; i++)
            {
                Enemy e = EnemyList[i];
                e.Move(map);
                e.SetState(map);
                if (e.state == EnemyState.DEAD)
                {
                    EnemyList.Remove(e);
                }
            }

            Player.SetIFrames();
            Player.Move(map);
            Player.Attack();
        }
    }


    public abstract class Character
    {
        public Vector2 Position { get; set; }
        public Texture2D Texture { get; set; }
        public Vector2 Size { get; set; }
        public Vector2 Centre { get; set; }
        public Rectangle Rectangle { get; set; }
        public List<Node> SurroundingNodes { get; set; }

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
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public int Range { get; set; }
        public int Damage { get; set; }
        public int AttackSpeed { get; set; }
        public int AttackCooldown { get; set; }
        public int ProjectileSpeed { get; set; }

        protected int MaxIFrames;
        public int IFrames { get; protected set; }

        public void SetIFrames()
        {
            if (IFrames > 0)
            {
                IFrames -= 1;
            }
        }

        public Dictionary<CharacterEffect, bool> Effects { get; set; }


        public Character(Vector2 position, CharacterData data, Map map)
        {
            this.Position = position;
            this.Speed = data.Speed;
            this.MaxHP = data.MaxHP;
            this.HP = MaxHP;
            this.Range = data.Range;
            this.Damage = data.Damage;
            this.AttackSpeed = data.AttackSpeed;
            this.ProjectileSpeed = data.ProjectileSpeed;
            this.MaxIFrames = data.MaxIFrames;
            this.IFrames = 0; 

            AttackCooldown = data.AttackSpeed;

            this.SurroundingNodes = new List<Node>();

            this.Texture = TM.GetTexture(data.Texture);
            this.Centre = new Vector2(Texture.Width / 2, Texture.Height / 2);
            this.Size = new Vector2(Texture.Width, Texture.Height);

            Effects = new Dictionary<CharacterEffect, bool>();
            for (int i = 0; i < (int)CharacterEffect.count; i++)
            {
                Effects.Add((CharacterEffect)i, false);
            }

            updateRect(map);
        }
        public  void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture, Position, null, Color.White, 0f, Centre, 1f, SpriteEffects.None, Layers.Entity);
        }
        public void updateRect(Map map)
        {
            Rectangle rect = RectCalc(this.Position, this.Size);
            this.Rectangle = rect;
            this.SurroundingNodes.Clear();
            Node n = map.Grid[(int)Position.X / 32, (int)Position.Y / 32];
            this.SurroundingNodes.Add(n);
            SurroundingNodes.AddRange(n.Neigbour);
        }

        public static Rectangle RectCalc(Vector2 position, Vector2 size)
        {
            Rectangle rect = new Rectangle((int)Math.Ceiling(position.X - size.X / 2), (int)Math.Ceiling(position.Y - size.Y / 2), (int)Math.Ceiling(size.X), (int)Math.Ceiling(size.Y));
            return rect;

           
        }
        public Vector2 CalcMove(Vector2 nextPosition)
        {
            Vector2 transformation = new Vector2(0, 0);

            if (nextPosition.X < this.Position.X)
            {
                transformation.X -= 1;
            }
            if (nextPosition.X > this.Position.X)
            {
                transformation.X += 1;
            }
            if (nextPosition.Y < this.Position.Y)
            {
                transformation.Y -= 1;
            }
            if (nextPosition.Y > this.Position.Y)
            {
                transformation.Y += 1;
            }
            if (transformation != Vector2.Zero)
            {
                transformation.Normalize();
            }
            transformation = transformation * Speed;

            return transformation;


        }

        public abstract void Move(Map map);
        public abstract bool Collides(Vector2 translation, Map map);

        public abstract void Attack();
        public abstract void DamageEntity(int damage, Vector2 position, Map map);

        public void DrawRect(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(TM.GetTexture("pixel"), this.Position, Color.Red);

            spriteBatch.Draw(TM.GetTexture("pixel"), new Rectangle(Rectangle.X, Rectangle.Y, Rectangle.Width, 1), Color.Red);

            spriteBatch.Draw(TM.GetTexture("pixel"), new Rectangle(Rectangle.X, Rectangle.Y + Rectangle.Height - 1, Rectangle.Width, 1), Color.Red);

            spriteBatch.Draw(TM.GetTexture("pixel"), new Rectangle(Rectangle.X, Rectangle.Y, 1, Rectangle.Height), Color.Red);

            spriteBatch.Draw(TM.GetTexture("pixel"), new Rectangle(Rectangle.X + Rectangle.Width - 1, Rectangle.Y, 1, Rectangle.Height), Color.Red);
        }
    }


    public enum CharacterEffect
    {
        Slow,
        Fire,
        Trap,

        
        
        count
    }

    public enum CharacterType
    {
        Evil = 0,
        Bat,
        Cheese,
        Boss,

        Marvin
    }
}
