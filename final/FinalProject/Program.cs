using System;
using Raylib_cs;

class Program
{
    static void Main(string[] args)
    {
        const int screenWidth = 800;
        const int screenHeight = 600;

        Raylib.InitWindow(screenWidth, screenHeight, "Dungeon Crawler");
        Raylib.SetTargetFPS(60);

        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();
            Raylib.ClearBackground(new Color(24, 24, 30, 255));
            Raylib.DrawText("Window Works!", 210, 280, 24, Color.White);
            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}