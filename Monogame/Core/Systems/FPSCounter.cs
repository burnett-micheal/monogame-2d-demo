// Core/Systems/FPSCounter.cs
namespace Monogame.Core.Systems;

public class FPSCounter
{
  private double Timer;
  private int Counter;
  public int CurrentFPS { get; private set; }

  public void Update(double deltaTime)
  {
    Counter++;
    Timer += deltaTime;
    if (Timer >= 1.0)
    {
      CurrentFPS = Counter;
      Counter = 0;
      Timer = 0;
    }
  }
}
