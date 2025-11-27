namespace Monogame.Utils.Time;

public class Timer
{
  private float ElapsedTime = 0f;

  public float ElapsedSeconds => ElapsedTime;
  public float ElapsedMilliseconds => ElapsedSeconds * 1000f;

  public Timer()
  {
    ElapsedTime = 0f;
  }

  public void Update(float deltaTime)
  {
    ElapsedTime += deltaTime;
  }

  public float GetProgress(float duration)
  {
    return System.Math.Min(ElapsedTime / duration, 1f);
  }

  public bool HasElapsed(float duration)
  {
    return ElapsedTime >= duration;
  }
}
