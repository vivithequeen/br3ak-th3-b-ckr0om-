using Godot;
using System;

public partial class PuzzelPiece : CsgCombiner3D
{
	public void Initialize(Vector3 p, Vector3 rot, StandardMaterial3D mat){

        Position = p;
        Rotation = rot;
        MaterialOverride = mat;
	}

}
