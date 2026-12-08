using Godot;
using System;
using System.Transactions;

public partial class Map : Node3D
{
    // 32
    public bool CreateMap(int size)
    {

        string[] pieces = DirAccess.GetFilesAt("res://scenes//PuzzelPieces");
        StandardMaterial3D offhite = GD.Load<StandardMaterial3D>("res://scenes/objects/OffWhiteYellow.tres");

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                GD.Print(j, i, size / 2);
                if(j == size/2 && i == size/2 ){
                    continue;
                }
                string piece = pieces[(int)GD.RandRange(0, pieces.Length - 1)];
                GD.Print(piece);
                var p = GD.Load<PackedScene>($"res://scenes//PuzzelPieces//{piece}");

                var a = p.Instantiate<PuzzelPiece>();
                AddChild(a);

                var rng = new RandomNumberGenerator();

                a.Initialize(new Vector3(i * 32, 0, j * 32), new Vector3(0, rng.RandiRange(0, 4) * (float)Math.PI / 2, 0));
            }
        }


        return true;
    }


    public void Clear(){
        foreach (Node child in GetChildren())
            child.QueueFree();
    }


}
