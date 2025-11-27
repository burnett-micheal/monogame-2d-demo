using System;
using Microsoft.Xna.Framework;
using Monogame.Entities;
using Monogame.Helpers.Graphics;

namespace Monogame.Core.Systems;

public class GameController
{
  private bool IsInitialized = false;

  public void Update(GameTime gameTime)
  {
    if (IsInitialized == false)
    {
      SpawnGameOfLife();
      IsInitialized = true;
    }

    // SpawnDisappearingSquares(gameTime);
  }

  private void SpawnGameOfLife()
  {
    Globals.Game.AddEntity(
      new GameOfLife(
        x: 0,
        y: 0,
        gridWidth: Globals.Game.VirtualWidth / 4,
        gridHeight: Globals.Game.VirtualHeight / 4,
        totalSize: Globals.Game.VirtualWidth
      )
    );
  }

  private void SpawnDisappearingSquares(GameTime gameTime)
  {
    Game1 game = Globals.Game;
    Random random = Globals.Random;

    int squaresPerSecond = 100;
    for (int i = 0; i < squaresPerSecond * gameTime.ElapsedGameTime.TotalSeconds; i++)
    {
      Globals.Game.AddEntity(
        new DisappearingSquare(
          xPosition: random.Next(0, game.VirtualWidth),
          yPosition: random.Next(0, game.VirtualHeight),
          rotationInRadians: 0,
          width: 200,
          height: 200,
          color: ColorHelper.Random()
        )
      );
    }
  }
}
