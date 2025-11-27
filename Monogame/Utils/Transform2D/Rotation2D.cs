using System;

namespace Monogame.Utils.Transform2D;

public class Rotation2D
{
  private float PrivateRadians;

  public float Radians
  {
    get => PrivateRadians;
    set => PrivateRadians = value;
  }

  public float Degrees
  {
    get => Radians * (180f / MathF.PI);
    set => Radians = value * (MathF.PI / 180f);
  }

  public Rotation2D(float radians = 0)
  {
    Radians = radians;
  }

  public void SetRadians(float radians) => Radians = radians;

  public void SetDegrees(float degrees) => Radians = degrees * (MathF.PI / 180f);

  public void AddRadians(float radians) => Radians += radians;

  public void AddDegrees(float degrees) => Radians += degrees * (MathF.PI / 180f);

  public void Normalize()
  {
    // Keep rotation between -π and π
    while (Radians > MathF.PI)
      Radians -= MathF.PI * 2;
    while (Radians < -MathF.PI)
      Radians += MathF.PI * 2;
  }
}
