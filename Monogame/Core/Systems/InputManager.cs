// InputManager.cs in Core/Systems
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Monogame.Core.Systems;

public class InputManager
{
  private MouseState CurrentMouseState;
  private MouseState PreviousMouseState;
  private KeyboardState CurrentKeyboardState;
  private KeyboardState PreviousKeyboardState;

  public void Update()
  {
    PreviousMouseState = CurrentMouseState;
    PreviousKeyboardState = CurrentKeyboardState;

    CurrentMouseState = Mouse.GetState();
    CurrentKeyboardState = Keyboard.GetState();
  }

  // Mouse Position
  public int MouseX => CurrentMouseState.X;
  public int MouseY => CurrentMouseState.Y;
  public Vector2 MousePosition => new Vector2(MouseX, MouseY);

  // Mouse Buttons - Held
  public bool IsLeftMouseDown => CurrentMouseState.LeftButton == ButtonState.Pressed;
  public bool IsRightMouseDown => CurrentMouseState.RightButton == ButtonState.Pressed;
  public bool IsMiddleMouseDown => CurrentMouseState.MiddleButton == ButtonState.Pressed;

  // Mouse Buttons - Just Pressed
  public bool IsLeftMousePressed =>
    CurrentMouseState.LeftButton == ButtonState.Pressed
    && PreviousMouseState.LeftButton == ButtonState.Released;

  public bool IsRightMousePressed =>
    CurrentMouseState.RightButton == ButtonState.Pressed
    && PreviousMouseState.RightButton == ButtonState.Released;

  // Mouse Buttons - Just Released
  public bool IsLeftMouseReleased =>
    CurrentMouseState.LeftButton == ButtonState.Released
    && PreviousMouseState.LeftButton == ButtonState.Pressed;

  public bool IsRightMouseReleased =>
    CurrentMouseState.RightButton == ButtonState.Released
    && PreviousMouseState.RightButton == ButtonState.Pressed;

  // Keyboard - Held
  public bool IsKeyDown(Keys key) => CurrentKeyboardState.IsKeyDown(key);

  // Keyboard - Just Pressed
  public bool IsKeyPressed(Keys key) =>
    CurrentKeyboardState.IsKeyDown(key) && PreviousKeyboardState.IsKeyUp(key);

  // Keyboard - Just Released
  public bool IsKeyReleased(Keys key) =>
    CurrentKeyboardState.IsKeyUp(key) && PreviousKeyboardState.IsKeyDown(key);
}
