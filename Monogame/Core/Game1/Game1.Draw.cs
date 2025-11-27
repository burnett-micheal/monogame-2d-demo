using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Monogame.Entities;
using Monogame.Helpers.Graphics;

namespace Monogame.Core;

public partial class Game1 : Game
{
  // - - - - - - - - - - - - - - - - - - - - - - - - //
  // - - - - - - - - - - - DRAW - - - - - - - - - - -//
  // Called Every Frame
  protected override void Draw(GameTime gameTime)
  {
    // FPS tracking
    DrawFPS.Update(gameTime.ElapsedGameTime.TotalSeconds);

    // Clear previous frame's geometry
    Shapes.Clear();

    // Load all Entities Vertices to be drawn
    foreach (var entity in Entities)
    {
      entity.Draw(gameTime);
    }

    // Draw to the render target
    GraphicsDevice.SetRenderTarget(RenderTarget);
    GraphicsDevice.Clear(Color.Black);
    Shapes.Render();

    // Draw the render target scaled to the actual screen
    GraphicsDevice.SetRenderTarget(null);
    GraphicsDevice.Clear(Color.Black);

    SpriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp);
    SpriteBatch.Draw(
      RenderTarget,
      new Rectangle(0, 0, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height),
      Color.White
    );
    SpriteBatch.End();

    // Draw Debug Info On Top
    if (DebugModeEnabled)
    {
      SpriteBatch.Begin();
      SpriteBatch.DrawString(
        DebugFont,
        $"Update FPS: {UpdateFPS.CurrentFPS}\nDraw FPS: {DrawFPS.CurrentFPS}\nEntities: {Entities.Count}\nVertices: {Shapes.VertexCount}",
        new Vector2(10, 10),
        Color.White
      );
      SpriteBatch.End();
    }

    base.Draw(gameTime);
  }
}
