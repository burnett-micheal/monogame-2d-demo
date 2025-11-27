using System;
using Microsoft.Xna.Framework;
using Monogame.Core;

namespace Monogame.Helpers.Graphics;

public static class ColorHelper
{
  public static Color Random()
  {
    return new Color(Globals.Random.Next(256), Globals.Random.Next(256), Globals.Random.Next(256));
  }

  public static Color RandomBright()
  {
    return new Color(
      Globals.Random.Next(128, 256),
      Globals.Random.Next(128, 256),
      Globals.Random.Next(128, 256)
    );
  }

  public static Color Darken(Color color, float amount)
  {
    amount = Math.Clamp(amount, 0f, 1f);
    float factor = 1f - amount;

    return new Color(
      (int)(color.R * factor),
      (int)(color.G * factor),
      (int)(color.B * factor),
      color.A
    );
  }

  public static Color Lighten(Color color, float amount)
  {
    amount = Math.Clamp(amount, 0f, 1f);

    return new Color(
      (int)(color.R + (255 - color.R) * amount),
      (int)(color.G + (255 - color.G) * amount),
      (int)(color.B + (255 - color.B) * amount),
      color.A
    );
  }

  public static Color Blend(Color color1, Color color2, float factor)
  {
    factor = Math.Clamp(factor, 0f, 1f);

    return new Color(
      (int)(color1.R + (color2.R - color1.R) * factor),
      (int)(color1.G + (color2.G - color1.G) * factor),
      (int)(color1.B + (color2.B - color1.B) * factor),
      (int)(color1.A + (color2.A - color1.A) * factor)
    );
  }
}
