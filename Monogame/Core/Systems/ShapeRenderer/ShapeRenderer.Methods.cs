using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Monogame.Core.Systems;

public partial class ShapeRenderer
{
  public void Clear()
  {
    Vertices.Clear();
    Indices.Clear();
  }

  public void Render()
  {
    if (Vertices.Count == 0 || Indices.Count == 0)
      return;

    foreach (EffectPass pass in Globals.Game.BasicEffect.CurrentTechnique.Passes)
    {
      pass.Apply();
      Globals.Game.Graphics.GraphicsDevice.DrawUserIndexedPrimitives(
        PrimitiveType.TriangleList,
        Vertices.ToArray(),
        0,
        Vertices.Count,
        Indices.ToArray(),
        0,
        Indices.Count / 3
      );
    }
  }
}
