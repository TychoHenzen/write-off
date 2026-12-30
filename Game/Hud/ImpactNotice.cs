using Godot;

namespace WriteOff.Game.Hud;

public partial class ImpactNotice : Label
{
    private double _secondsRemaining;

    public void ShowDamage(double damage)
    {
        Text = damage > 0 ? $"Impact: -{damage:0} health" : "Light impact: no injury";
        Show();
        _secondsRemaining = 4;
        SetProcess(true);
    }

    public override void _Process(double delta)
    {
        _secondsRemaining -= delta;
        if (_secondsRemaining <= 0)
        {
            Hide();
            SetProcess(false);
        }
    }
}
