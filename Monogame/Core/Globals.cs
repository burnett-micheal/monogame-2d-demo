using System;
using Monogame.Core.Systems;

namespace Monogame.Core;

public static class Globals
{
  public static Game1 Game { get; set; }
  public static readonly Random Random = new Random();
  public static readonly InputManager Input = new InputManager();
}
