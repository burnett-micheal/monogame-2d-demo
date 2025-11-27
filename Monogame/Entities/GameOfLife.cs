// GameOfLife.cs
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Monogame.Core;
using Monogame.Data.Interfaces;
using Monogame.Utils.Transform2D;

namespace Monogame.Entities;

public class GameOfLife : IEntity
{
  private bool[,] CurrentGrid;
  private bool[,] NextGrid;
  private int GridWidth;
  private int GridHeight;
  private float CellSize;
  private Vector2 Position;
  private float UpdateInterval = 1 / 60;
  private float TimeSinceLastUpdate = 0f;
  private bool IsPaused = false;

  public bool IsAlive { get; private set; } = true;

  public GameOfLife(float x, float y, int gridWidth, int gridHeight, float totalSize)
  {
    GridWidth = gridWidth;
    GridHeight = gridHeight;
    CellSize = totalSize / gridWidth;
    Position = new Vector2(x, y);

    CurrentGrid = new bool[gridWidth, gridHeight];
    NextGrid = new bool[gridWidth, gridHeight];

    InitializeRandom();
  }

  private void InitializeRandom()
  {
    Random random = Globals.Random;
    for (int x = 0; x < GridWidth; x++)
    {
      for (int y = 0; y < GridHeight; y++)
      {
        CurrentGrid[x, y] = random.NextDouble() > 0.5; // 50% chance alive
      }
    }
  }

  // Add to GameOfLife.cs
  public void ToggleCell(int gridX, int gridY)
  {
    if (gridX >= 0 && gridX < GridWidth && gridY >= 0 && gridY < GridHeight)
    {
      CurrentGrid[gridX, gridY] = !CurrentGrid[gridX, gridY];
    }
  }

  public void SetCell(int gridX, int gridY, bool alive)
  {
    if (gridX >= 0 && gridX < GridWidth && gridY >= 0 && gridY < GridHeight)
    {
      CurrentGrid[gridX, gridY] = alive;
    }
  }

  // Convert screen coordinates to grid coordinates
  public bool TryGetGridPosition(float screenX, float screenY, out int gridX, out int gridY)
  {
    float relativeX = screenX - Position.X;
    float relativeY = screenY - Position.Y;

    gridX = (int)(relativeX / CellSize);
    gridY = (int)(relativeY / CellSize);

    return gridX >= 0 && gridX < GridWidth && gridY >= 0 && gridY < GridHeight;
  }

  public void Update(GameTime gameTime)
  {
    float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
    TimeSinceLastUpdate += deltaTime;

    // Toggle pause with spacebar
    if (Globals.Input.IsKeyPressed(Keys.Space))
    {
      IsPaused = !IsPaused;
    }

    // Handle mouse input (allow drawing even when paused)
    if (Globals.Input.IsLeftMouseDown)
    {
      if (
        TryGetGridPosition(Globals.Input.MouseX, Globals.Input.MouseY, out int gridX, out int gridY)
      )
      {
        SetCell(gridX, gridY, true);
      }
    }

    if (Globals.Input.IsRightMouseDown)
    {
      if (
        TryGetGridPosition(Globals.Input.MouseX, Globals.Input.MouseY, out int gridX, out int gridY)
      )
      {
        SetCell(gridX, gridY, false);
      }
    }

    // Only update generation if not paused
    if (!IsPaused && TimeSinceLastUpdate >= UpdateInterval)
    {
      TimeSinceLastUpdate = 0f;
      UpdateGeneration();
    }
  }

  private void UpdateGeneration()
  {
    // Calculate next generation
    for (int x = 0; x < GridWidth; x++)
    {
      for (int y = 0; y < GridHeight; y++)
      {
        int neighbors = CountNeighbors(x, y);
        bool isAlive = CurrentGrid[x, y];

        // Conway's rules:
        // 1. Any live cell with 2-3 neighbors survives
        // 2. Any dead cell with exactly 3 neighbors becomes alive
        // 3. All other cells die or stay dead
        if (isAlive)
        {
          NextGrid[x, y] = neighbors == 2 || neighbors == 3;
        }
        else
        {
          NextGrid[x, y] = neighbors == 3;
        }
      }
    }

    // Swap grids
    var temp = CurrentGrid;
    CurrentGrid = NextGrid;
    NextGrid = temp;
  }

  private int CountNeighbors(int x, int y)
  {
    int count = 0;

    for (int dx = -1; dx <= 1; dx++)
    {
      for (int dy = -1; dy <= 1; dy++)
      {
        if (dx == 0 && dy == 0)
          continue; // Skip self

        int nx = x + dx;
        int ny = y + dy;

        // Wrap around edges (toroidal grid)
        if (nx < 0)
          nx = GridWidth - 1;
        if (nx >= GridWidth)
          nx = 0;
        if (ny < 0)
          ny = GridHeight - 1;
        if (ny >= GridHeight)
          ny = 0;

        if (CurrentGrid[nx, ny])
          count++;
      }
    }

    return count;
  }

  public void Draw(GameTime gameTime)
  {
    float totalWidth = GridWidth * CellSize;
    float totalHeight = GridHeight * CellSize;

    // Draw black background
    var backgroundTransform = new Transform2D(
      Position.X + totalWidth / 2,
      Position.Y + totalHeight / 2,
      0,
      totalWidth,
      totalHeight
    );
    Globals.Game.Shapes.Square(backgroundTransform, Color.Black);

    // Draw the live cells
    for (int x = 0; x < GridWidth; x++)
    {
      for (int y = 0; y < GridHeight; y++)
      {
        if (CurrentGrid[x, y])
        {
          float cellX = Position.X + x * CellSize;
          float cellY = Position.Y + y * CellSize;

          var transform = new Transform2D(
            cellX + CellSize / 2,
            cellY + CellSize / 2,
            0,
            CellSize,
            CellSize
          );

          Globals.Game.Shapes.Square(transform, Color.White);
        }
      }
    }

    // Draw border (4 rectangles forming a frame)
    float borderThickness = 2f;

    // Top border
    var topBorder = new Transform2D(
      Position.X + totalWidth / 2,
      Position.Y - borderThickness / 2,
      0,
      totalWidth + borderThickness * 2,
      borderThickness
    );
    Globals.Game.Shapes.Square(topBorder, Color.Black);

    // Bottom border
    var bottomBorder = new Transform2D(
      Position.X + totalWidth / 2,
      Position.Y + totalHeight + borderThickness / 2,
      0,
      totalWidth + borderThickness * 2,
      borderThickness
    );
    Globals.Game.Shapes.Square(bottomBorder, Color.Black);

    // Left border
    var leftBorder = new Transform2D(
      Position.X - borderThickness / 2,
      Position.Y + totalHeight / 2,
      0,
      borderThickness,
      totalHeight
    );
    Globals.Game.Shapes.Square(leftBorder, Color.Black);

    // Right border
    var rightBorder = new Transform2D(
      Position.X + totalWidth + borderThickness / 2,
      Position.Y + totalHeight / 2,
      0,
      borderThickness,
      totalHeight
    );
    Globals.Game.Shapes.Square(rightBorder, Color.Black);
  }
}
