using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Monogame.Utils.Math;
using Monogame.Utils.Transform2D;

namespace Monogame.Core.Systems;

public partial class ShapeRenderer
{
  public void Square(Transform2D transform, Color color)
  {
    Vector2 origin = new Vector2(transform.Position.X, transform.Position.Y);
    float halfWidth = transform.Scale.Width / 2;
    float halfHeight = transform.Scale.Height / 2;

    // Define corners relative to origin
    Vector2 topLeft = new Vector2(origin.X - halfWidth, origin.Y - halfHeight);
    Vector2 topRight = new Vector2(origin.X + halfWidth, origin.Y - halfHeight);
    Vector2 bottomLeft = new Vector2(origin.X - halfWidth, origin.Y + halfHeight);
    Vector2 bottomRight = new Vector2(origin.X + halfWidth, origin.Y + halfHeight);

    // Apply rotation if needed
    if (transform.Rotation.Radians != 0)
    {
      topLeft = Vector2Utils.Rotate(topLeft, origin, transform.Rotation.Radians);
      topRight = Vector2Utils.Rotate(topRight, origin, transform.Rotation.Radians);
      bottomLeft = Vector2Utils.Rotate(bottomLeft, origin, transform.Rotation.Radians);
      bottomRight = Vector2Utils.Rotate(bottomRight, origin, transform.Rotation.Radians);
    }

    int startIndex = Vertices.Count;

    Vertices.Add(new VertexPositionColor(new Vector3(topLeft, 0), color));
    Vertices.Add(new VertexPositionColor(new Vector3(topRight, 0), color));
    Vertices.Add(new VertexPositionColor(new Vector3(bottomLeft, 0), color));
    Vertices.Add(new VertexPositionColor(new Vector3(bottomRight, 0), color));

    Indices.Add(startIndex);
    Indices.Add(startIndex + 1);
    Indices.Add(startIndex + 2);
    Indices.Add(startIndex + 1);
    Indices.Add(startIndex + 3);
    Indices.Add(startIndex + 2);
  }
}
