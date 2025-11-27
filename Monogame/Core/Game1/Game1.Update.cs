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
  // - - - - - - - - - - UPDATE - - - - - - - - - - //
  // Called Every Frame
  protected override void Update(GameTime gameTime)
  {
    Globals.Input.Update();

    // Exit on ESC
    if (Keyboard.GetState().IsKeyDown(Keys.Escape))
      Exit();

    // FPS tracking
    UpdateFPS.Update(gameTime.ElapsedGameTime.TotalSeconds);

    // Runtime logic
    GameController.Update(gameTime);

    // Update all Entities
    foreach (var entity in Entities)
    {
      entity.Update(gameTime);
    }
    Entities.RemoveAll(e => !e.IsAlive);

    // Update Game Class.
    base.Update(gameTime);
  }
}
