using System;
using Microsoft.Xna.Framework;

namespace Monogame.Utils.Math;

public static class Vector2Utils
{
  public static Vector2 Rotate(Vector2 point, Vector2 origin, float radians)
  {
    float cos = MathF.Cos(radians);
    float sin = MathF.Sin(radians);

    Vector2 translated = point - origin;

    return new Vector2(
      translated.X * cos - translated.Y * sin + origin.X,
      translated.X * sin + translated.Y * cos + origin.Y
    );
  }

  public static Vector2 Scale(Vector2 point, Vector2 origin, Vector2 scale)
  {
    Vector2 translated = point - origin;
    return new Vector2(translated.X * scale.X + origin.X, translated.Y * scale.Y + origin.Y);
  }

  public static Vector2 Transform(Vector2 point, Vector2 origin, float radians, Vector2 scale)
  {
    Vector2 scaled = Scale(point, origin, scale);
    return Rotate(scaled, origin, radians);
  }
}
