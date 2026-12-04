using System;
using Raylib_cs;

class Program
{
    static void Main(string[] args)
    {
        const int screenWidth = 1280;
        const int screenHeight = 800;

        Raylib.InitWindow(screenWidth, screenHeight, "Dungeon Crawler");
        Raylib.SetTargetFPS(60);

        GameEngine engine = new GameEngine(screenWidth, screenHeight);
        Renderer renderer = new Renderer(screenWidth, screenHeight);

        while (!Raylib.WindowShouldClose())
        {
            float deltaTime = Raylib.GetFrameTime();
            engine.Update(deltaTime);
            renderer.Draw(engine);
        }

        Raylib.CloseWindow();
    }
}