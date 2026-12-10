using Godot;
using System;
using ImGuiGodot;
using ImGuiNET;


public partial class DevTools : Node
{
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        ImGui.BeginMainMenuBar();
        ImGui.Text($"FPS: {Engine.GetFramesPerSecond()}");
        if (ImGui.Button($"Start Level"))
        {
            GlobalScenes.Instance.mainScene.CreateLevel();
        }
        if (ImGui.Button($"End Level"))
        {
            GlobalScenes.Instance.mainScene.EndLevel();
        }
        if(ImGui.Button("ScreenMessageTest")){
            GlobalScenes.Instance.mainScene.ShowMessage("hello", 0.5f, 0.001f);
        }

        ImGui.Text($"LevelActive: {GlobalScenes.Instance.mainScene.levelActive} LevelTimer: {GlobalScenes.Instance.mainScene.levelTimer}");
        ImGui.EndMainMenuBar();

    }
}
