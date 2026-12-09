using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;


namespace mono.Entities
{
    public class Enemy : Character
    {
        public EnemyState state { get; set; }
        public int Vision { get; set; }



        public Queue<Node> path = new Queue<Node>();
        public Node NextNode { get; private set; }

        public Enemy(Vector2 position, CharacterData data, Map map) :
                base(position, data, map)
        {
            this.state = EnemyState.IDLE;
            this.Vision = data.Vision;
        }

        public void SetState(Map map)
        {
            switch (state)
            {
                case EnemyState.IDLE:
                    if (path != null && DistToPlayer(SurroundingNodes[0], CM.Player.SurroundingNodes[0]) < Vision)
                    {
                        this.state = EnemyState.CHASE;
                    }
                    break;
                case EnemyState.CHASE:
                    if (path != null && DistToPlayer(SurroundingNodes[0], CM.Player.SurroundingNodes[0]) < Range)
                    {
                        SetPath(map);
                        //this.state = EnemyState.ATTACK;
                    }
                    break;
                case EnemyState.ATTACK:

                    break;

            }


        }


        public void SetPath(Map map)
        {
            path = AStar.ASTAR(this.Position, map);
        }
        public override void Move(Map map)
        {
            if (path != null && path.Count > 0 && state == EnemyState.CHASE)
            {

                Node next = path.Peek();
                Vector2 translation = CalcMove(next.Position);


                if (Collides(translation, map) == false)
                {
                    this.Position += translation;
                }
                else
                {

                    if (Collides(new Vector2(translation.X, 0), map) == false)
                    {
                        this.Position += new Vector2(translation.X, 0);
                    }
                    else if (Collides(new Vector2(0, translation.Y), map) == false)
                    {
                        this.Position += new Vector2(0, translation.Y);
                    }

                }



                updateRect(map);
            }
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
        public bool Collides(Vector2 translation, Map map)
        {
            Vector2 newPosition = this.Position + translation;
            Rectangle R = RectCalc(newPosition, Size);

            if (!map.RectanglePixel.Contains(R))
            {
                return true;
            }

            if (R.Intersects(CM.Player.Rectangle))
            {
                return true;
            }

            foreach (Enemy E in CM.EnemyList)
            {
                if (E.Rectangle.Intersects(R) && this != E)
                {
                    return true;
                }
            }

            for (int i = Convert.ToInt32((Position.X / 32) - 3); i <= Position.X / 32 + 3; i++)
            {
                for (int j = Convert.ToInt32((Position.Y / 32) - 3); j <= Position.Y / 32 + 3; j++)
                {
                    Node a = map.Grid[i, j];
                    if (R.Intersects(a.Rectangle) && a.TileType == TileType.wall)
                    {
                        return true;
                    }
                }
            }



            return false;
        }

        public static double DistToPlayer(Node Start, Node Target)
        {
            int a = Convert.ToInt32(Target.GridLocation.X - Start.GridLocation.X);
            int b = Convert.ToInt32(Target.GridLocation.Y - Start.GridLocation.Y);
            double C = Math.Pow(a, 2) + Math.Pow(b, 2);
            double D = Math.Sqrt(C);
            return D;
        }

        public void DrawPath(SpriteBatch spriteBatch)
        {
            if (path != null)
            {
                foreach (Node n in path)
                {
                    spriteBatch.Draw(TM.GetTexture("pixel"), new Rectangle(Convert.ToInt32(n.Rectangle.X), Convert.ToInt32(n.Rectangle.Y), 32, 1), Color.Red);

                    spriteBatch.Draw(TM.GetTexture("pixel"), new Rectangle(Convert.ToInt32(n.Rectangle.X), Convert.ToInt32(n.Rectangle.Y) + 31, 32, 1), Color.Red);

                    spriteBatch.Draw(TM.GetTexture("pixel"), new Rectangle(Convert.ToInt32(n.Rectangle.X), Convert.ToInt32(n.Rectangle.Y), 1, 32), Color.Red);

                    spriteBatch.Draw(TM.GetTexture("pixel"), new Rectangle(Convert.ToInt32(n.Rectangle.X) + 31, Convert.ToInt32(n.Rectangle.Y), 1, 32), Color.Red);
                }
            }
        }

        public override void Attack()
        {

        }

        public override void DamageEntity(int damage, Vector2 p)
        {
            HP -= damage;

            Vector2 knockback = CalcMove(p);
            knockback.Rotate((float)Math.PI);

            this.Position += knockback;

            if (HP <= 0)
            {
                state = EnemyState.DEAD;
            }
        }
    }

    public enum EnemyState
    {
        IDLE = 0,
        CHASE,
        ATTACK,
        DEAD
    }
}