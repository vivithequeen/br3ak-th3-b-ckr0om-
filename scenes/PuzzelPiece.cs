using Godot;
using System;

public partial class PuzzelPiece : Node3D
{
	public void Initialize(Vector3 p, Vector3 rot){

        Position = p;
        Rotation = rot;
	}

}
