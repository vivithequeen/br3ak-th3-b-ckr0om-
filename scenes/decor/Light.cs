using Godot;
using System;

public partial class Light : CsgBox3D
{


    public override async void _Ready(){
        await ToSignal(GetTree().CreateTimer(0.01), SceneTreeTimer.SignalName.Timeout);

        GlobalScenes.Instance.mainScene.StabilityTimerDepleated += TurnRed;
    }
    public void TurnRed(){
        GetNode<AreaLight3D>("AreaLight3D").LightColor = new Color(1.0f, 0, 0, 0);


        var mat = (StandardMaterial3D)GetNode<MeshInstance3D>("MeshInstance3D").MaterialOverride;
        GD.Print(mat);
        mat.Emission = new Color(1, 0, 0);
    }
}
