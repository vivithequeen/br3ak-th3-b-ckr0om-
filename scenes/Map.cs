using Godot;
using System;
using System.Transactions;

public partial class Map : Node3D
{
    // 32
    public int CreateMap(int size)
    {
        string[] pieces = DirAccess.GetFilesAt("res://scenes//PuzzelPieces");


        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                string piece = pieces[(int)GD.RandRange(0, pieces.Length - 1)];
                GD.Print(piece);
                var p = GD.Load<PackedScene>($"res://scenes//PuzzelPieces//{piece}");

                var a = p.Instantiate<PuzzelPiece>();
                AddChild(a);

                var rng = new RandomNumberGenerator();

                a.Initialize(new Vector3(i * 32, 0,j * 32), new Vector3(0,rng.RandiRange(0,4)*(float)Math.PI/2, 0));
            }
        }
        return 1;
    }

    public override void _Ready(){
        CreateMap(3);
    }

}
