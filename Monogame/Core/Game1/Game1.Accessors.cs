using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Monogame.Data.Interfaces;

namespace Monogame.Core;

public partial class Game1 : Game
{
  public void AddEntity(IEntity entity)
  {
    Entities.Add(entity);
  }

  public void AddEntities(IEntity[] entities)
  {
    Entities.AddRange(entities);
  }
}
