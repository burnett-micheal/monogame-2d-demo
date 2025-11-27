using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Monogame.Core.Systems;

public partial class ShapeRenderer
{
  private List<VertexPositionColor> Vertices;
  private List<int> Indices;

  public ShapeRenderer()
  {
    Vertices = new List<VertexPositionColor>();
    Indices = new List<int>();
  }
}
