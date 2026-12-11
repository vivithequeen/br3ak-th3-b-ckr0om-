using Godot;
using System;

public partial class Gun : Node3D
{

    [Export] public float BulletDamage;//damage per bullet
    [Export] public float BulletAmount;

    virtual public void FireWeapon(){

    }
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
