using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Monogame.Core.Systems;
using Monogame.Data.Interfaces;

namespace Monogame.Core;

public partial class Game1 : Game
{
  public Game1()
  {
    Shapes = new ShapeRenderer();
    Entities = new List<IEntity>();
    GameController = new GameController();

    UpdateFPS = new FPSCounter();
    DrawFPS = new FPSCounter();

    Graphics = new GraphicsDeviceManager(this);
    Content.RootDirectory = "Content";
    IsMouseVisible = true;

    int targetFrameRate = 60;
    IsFixedTimeStep = true;
    TargetElapsedTime = TimeSpan.FromSeconds(1.0 / targetFrameRate);
    Graphics.SynchronizeWithVerticalRetrace = true;

    Graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
    Graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
    Graphics.IsFullScreen = true;
  }
}
