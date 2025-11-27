using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Monogame.Entities;
using Monogame.Helpers.Graphics;

namespace Monogame.Core;

public partial class Game1 : Game
{
  /*
  the base keyword is referencing the Game class which is the built-in class that Game1 extends.
  This does a lot of behind the scenes setup, so we need to keep it.
  
  One Time Setup in order: Constructor -> Initialize -> Load Content
  Repeat each frame in order: Update -> Draw
  
  UnloadContent is another function I could overwrite, but havent yet, it would execute after everything else.
  */

  // - - - - - - - - - - - - - - - - - - - - - - - - //
  // - - - - - - - - - INITIALIZE - - - - - - - - - //
  // One Time Initialization
  protected override void Initialize()
  {
    base.Initialize();
  }

  // - - - - - - - - - - - - - - - - - - - - - - - - //
  // - - - - - - - - - LOAD CONTENT - - - - - - - - -//
  // One Time Initialization
  protected override void LoadContent()
  {
    // Load Debug Font
    DebugFont = Content.Load<SpriteFont>("DebugFont");

    // Setup Blend State So Opacity Works Properly
    Graphics.GraphicsDevice.BlendState = BlendState.AlphaBlend;
    GraphicsDevice.BlendState = BlendState.AlphaBlend;

    // Create render target at virtual resolution
    RenderTarget = new RenderTarget2D(GraphicsDevice, VirtualWidth, VirtualHeight);
    SpriteBatch = new SpriteBatch(GraphicsDevice);

    // Create the effect for rendering
    BasicEffect = new BasicEffect(GraphicsDevice);
    BasicEffect.VertexColorEnabled = true;

    // Set up 2D coordinate system for virtual resolution
    BasicEffect.Projection = Matrix.CreateOrthographicOffCenter(
      0,
      VirtualWidth,
      VirtualHeight,
      0,
      0,
      1
    );
  }
}
