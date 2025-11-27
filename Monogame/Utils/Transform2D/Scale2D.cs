using Microsoft.Xna.Framework;

namespace Monogame.Utils.Transform2D;

public class Scale2D
{
  public float Width { get; set; }
  public float Height { get; set; }

  public Scale2D(float width = 1, float height = 1)
  {
    Width = width;
    Height = height;
  }

  public Scale2D(float uniform)
  {
    Width = uniform;
    Height = uniform;
  }

  public Vector2 ToVector2() => new Vector2(Width, Height);

  public void Set(float width, float height)
  {
    Width = width;
    Height = height;
  }

  public void SetUniform(float scale)
  {
    Width = scale;
    Height = scale;
  }

  public void Multiply(float factor)
  {
    Width *= factor;
    Height *= factor;
  }
}
