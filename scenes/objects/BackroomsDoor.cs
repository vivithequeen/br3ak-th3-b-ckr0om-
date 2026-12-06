using Godot;
using System;

public partial class BackroomsDoor : Node3D
{
    [Export] AnimationPlayer anim;
    public void OpenDoor()
    {
        anim.Play("toggle_door");
    }
    public void CloseDoor(){

        anim.PlayBackwards("toggle_door");
    }
}
