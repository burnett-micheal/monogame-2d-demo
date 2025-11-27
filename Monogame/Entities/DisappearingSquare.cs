using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Monogame.Core;
using Monogame.Data.Interfaces;
using Monogame.Helpers.Graphics;
using Monogame.Utils.Time;
using Monogame.Utils.Transform2D;

namespace Monogame.Entities;

public class DisappearingSquare : IEntity
{
  private Transform2D Transform;
  private Color Color;
  private Timer EntityTimer = new Timer();
  public bool IsAlive { get; private set; } = true;

  public DisappearingSquare(
    float xPosition,
    float yPosition,
    float rotationInRadians,
    float width,
    float height,
    Color color
  )
  {
    Transform = new Transform2D(xPosition, yPosition, rotationInRadians, width, height);
    Color = color;
  }

  public void Update(GameTime gameTime)
  {
    float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
    EntityTimer.Update(deltaTime);

    float size = Transform.Scale.Width - deltaTime * 250;
    Transform.Scale.SetUniform(size);

    if (size < 10)
    {
      IsAlive = false;
    }

    Transform.Rotation.AddDegrees(360 * deltaTime);
  }

  public void Draw(GameTime gameTime)
  {
    float progress = EntityTimer.GetProgress(0.75f);
    float opacity = 1 - progress;
    Color color = Color * opacity;
    color = ColorHelper.Blend(color, new Color(0, 0, 255), progress * 0.2f);
    Globals.Game.Shapes.Square(Transform, color);
  }
}
