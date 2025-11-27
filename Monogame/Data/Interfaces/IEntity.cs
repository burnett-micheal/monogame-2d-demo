using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Monogame.Data.Interfaces;

public interface IEntity
{
  void Update(GameTime gameTime);
  void Draw(GameTime gameTime);
  bool IsAlive { get; }
}
