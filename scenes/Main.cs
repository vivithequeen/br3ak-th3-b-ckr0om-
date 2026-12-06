using Godot;
using System;

public partial class Main : Node3D
{
    public float levelTimer = 0;
    public bool levelActive = false;
    // Called when the node enters the scene tree for the first time.
    //
    [Export] Map map;
    [Export] BackroomsDoor door;



    public override void _Ready()
    {
        GlobalScenes.Instance.mainScene = this;
        //CreateLevel();

    }

    public override void _Process(double delta){

        if(levelActive){
            levelTimer -= (float)delta;
        }
    }
    public bool CreateLevel()
    {
        map.CreateMap(3);
        door.OpenDoor();
        levelActive = true;
        levelTimer = 90;
        return true;
    }

    public async void EndLevel()
    {
        door.CloseDoor();

        await ToSignal(GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
        levelActive = false;
        map.Clear();

    }


}
