using Godot;
using System;

public partial class Revolver : Gun
{
    [Export]
    AnimatedSprite3D MuzzelFlash;

    [Export]

    Godot.Collections.Array<AnimatedSprite3D> MuzzelFlashParticles;

    public override async void FireWeapon(){
        foreach (AnimatedSprite3D n in MuzzelFlashParticles){
            n.Play("flash");
        }
    }
}
