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
    [Export] NavigationRegion3D navReg;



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
    public async void CreateLevel()
    {
        float start_time = (float)Time.GetTicksMsec();
        map.CreateMap(5);
        await ToSignal(GetTree().CreateTimer(0.01), SceneTreeTimer.SignalName.Timeout);
        navReg.BakeNavigationMesh();

        float end_time = (float)Time.GetTicksMsec();

        GD.Print($"Building Map Elapse Time: {(end_time - start_time) / 1000}");

        door.OpenDoor();
        levelActive = true;
        levelTimer = 90;

    }

    public async void EndLevel()
    {
        door.CloseDoor();

        await ToSignal(GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
        levelActive = false;

        map.Clear();

    }


}
