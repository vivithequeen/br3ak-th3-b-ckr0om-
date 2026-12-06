using Godot;
using System;

public partial class GameUi : CanvasLayer
{
    Label timer;
    public override void _Ready(){
        timer = GetNode<Label>("timer");
    }
	public override void _Process(double delta)
    {
        timer.Visible = GlobalScenes.Instance.mainScene.levelActive;
        timer.Text = $"{Math.Round(GlobalScenes.Instance.mainScene.levelTimer,1)}";
	}
}
