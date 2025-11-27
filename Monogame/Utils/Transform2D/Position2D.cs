using Microsoft.Xna.Framework;

namespace Monogame.Utils.Transform2D;

public class Position2D
{
  public float X { get; set; }
  public float Y { get; set; }

  public Position2D(float x = 0, float y = 0)
  {
    X = x;
    Y = y;
  }

  public void Set(float x, float y)
  {
    X = x;
    Y = y;
  }

  public void Add(float x, float y)
  {
    X += x;
    Y += y;
  }

  public float DistanceTo(Position2D other)
  {
    float dx = other.X - X;
    float dy = other.Y - Y;
    return (float)System.Math.Sqrt(dx * dx + dy * dy);
  }
}
