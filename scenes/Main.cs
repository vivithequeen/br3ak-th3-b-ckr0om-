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

    [Signal]
    public delegate void StabilityTimerDepleatedEventHandler();


    public override void _Ready()
    {
        GD.Randomize();
        GlobalScenes.Instance.mainScene = this;
        //CreateLevel();

    }

    int countdownCounter = 30;
    public override void _Process(double delta){

        if (levelActive)
        {
            levelTimer -= (float)delta;
            if ((int)levelTimer == countdownCounter)
            {
                ShowMessage(countdownCounter.ToString(), 0.9f, countdownCounter == 30 ? 0.001f : 1f);

                if (countdownCounter == 30)
                {
                    countdownCounter = 10;
                }
                if (countdownCounter <= 0)
                {
                    countdownCounter = 999;
                }
                else
                {
                    countdownCounter -= 1;
                }
            }
            if (countdownCounter == 999)
            {
                EmitSignal(SignalName.StabilityTimerDepleated);
                ShowMessage("RUN", 2.0f, 1f);
                countdownCounter = 998;
            }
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
        levelTimer = 32;

    }

    public async void EndLevel()
    {
        door.CloseDoor();

        await ToSignal(GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
        levelActive = false;

        map.Clear();
    }

    public async void ShowMessage(string message, float time, float scale) {
        var label = GlobalScenes.Instance.gameUi.bigText;
        label.Text = message;
        Hit(time, scale);


        await ToSignal(
            GetTree().CreateTimer(time, processAlways: true, processInPhysics: false, ignoreTimeScale: true),
            SceneTreeTimer.SignalName.Timeout
        );
        label.Text = "";
    }



    private double _freezeUntil;

    public void Hit(double durationSeconds = 0.08, float freezeScale = 0.05f)
    {
        double now = Time.GetTicksUsec() / 1000000.0;
        _freezeUntil = Math.Max(_freezeUntil, now + durationSeconds);
        Engine.TimeScale = freezeScale;

        _ = EndFreezeAsync();
    }

    private async System.Threading.Tasks.Task EndFreezeAsync()
    {
        while (true)
        {
            await ToSignal(
                GetTree().CreateTimer(0.005, true, false, true),
                SceneTreeTimer.SignalName.Timeout
            );

            double now = Time.GetTicksUsec() / 1_000_000.0;
            if (now >= _freezeUntil)
                break;
        }

        Engine.TimeScale = 1.0;
    }


}
