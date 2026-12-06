using Godot;
using System;

public partial class Main : Node3D
{
    // Called when the node enters the scene tree for the first time.
    //
    [Export] Map map;
    [Export] BackroomsDoor door;
    public override void _Ready()
    {
        GlobalScenes.Instance.mainScene = this;
        //CreateLevel();

    }


    public bool CreateLevel(){
        map.CreateMap(3);
        door.OpenDoor();

        return true;
    }
}
