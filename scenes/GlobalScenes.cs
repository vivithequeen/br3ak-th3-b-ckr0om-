using Godot;
using System;
public partial class GlobalScenes : Node
{

    public static GlobalScenes Instance { get; private set; }
    public Main mainScene;
    public CharacterBody3D player;
    public GameUi gameUi;

    public override void _Ready()
    {
        Instance = this;
    }
}
