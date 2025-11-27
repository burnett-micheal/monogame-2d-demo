namespace Monogame.Utils.Transform2D;

public class Transform2D
{
  public Position2D Position { get; private set; }
  public Rotation2D Rotation { get; private set; }
  public Scale2D Scale { get; private set; }

  public Transform2D(
    float xPosition = 0,
    float yPosition = 0,
    float rotationInRadians = 0,
    float width = 1,
    float height = 1
  )
  {
    Position = new Position2D(xPosition, yPosition);
    Rotation = new Rotation2D(rotationInRadians);
    Scale = new Scale2D(width, height);
  }
}
