using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Monogame.Core.Systems;
using Monogame.Data.Interfaces;

namespace Monogame.Core;

public partial class Game1 : Game
{
  private bool DebugModeEnabled = true;

  // Creates / Configures display window.
  public GraphicsDeviceManager Graphics { get; private set; }

  // Shader Program that defines how to render vertices
  public BasicEffect BasicEffect { get; private set; }

  // 2D Texture that serves as a virtual canvas you can later draw to screen
  private RenderTarget2D RenderTarget;

  // 2D rendering helper that draws sprites / textures efficiently
  private SpriteBatch SpriteBatch;

  // Virtual Canvas Width / Height
  public readonly int VirtualWidth = 1920;
  public readonly int VirtualHeight = 1080;

  // FPS Stuff
  private FPSCounter DrawFPS;
  private FPSCounter UpdateFPS;

  // Debug Font
  private SpriteFont DebugFont;

  // Entities
  private List<IEntity> Entities;

  // Systems
  private GameController GameController;
  public ShapeRenderer Shapes { get; private set; }
}
