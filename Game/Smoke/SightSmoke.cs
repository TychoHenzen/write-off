using Godot;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the capture tool's aim check, tools/godot-capture/sight.gd: a few shapes stand before a camera,
/// and it must print a miss line for what the middle of the frame does not reach, and nothing for what it does.
/// </summary>
public partial class SightSmoke : Node3D
{
    private readonly PrintedLines _printed = new();
    private GDScript _sight = null!;

    public override async void _Ready()
    {
        _sight = GD.Load<GDScript>("res://tools/godot-capture/sight.gd");
        var camera = new Camera3D { Current = true };
        var sign = new Label3D { Name = "sign", Text = "SIGN", DoubleSided = false, Position = new(0, 0, -4) };
        var glass = new StandardMaterial3D { Transparency = BaseMaterial3D.TransparencyEnum.Alpha };
        AddChild(camera);
        AddChild(sign);
        AddChild(Box("zone", new(0, 0, -3), glass));
        AddChild(Box("panel-mesh", new(0, 0, -6)));
        AddChild(Box("wall", new(5, 0, -6)));
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        OS.AddLogger(_printed);
        CheckSignTurnedAway(sign);
        CheckSignFacing(sign);
        camera.RotateY(Mathf.Pi);
        Expect("panel", "but reaches nothing");
        OS.RemoveLogger(_printed);
        SmokeChecks.Pass(this);
    }

    private static MeshInstance3D Box(string name, Vector3 at, Material? material = null) => new()
    {
        Name = name,
        Position = at,
        Mesh = new BoxMesh { Material = material },
    };

    // The back of a single sided sign is not drawn, so the line passes it.
    private void CheckSignTurnedAway(Label3D sign)
    {
        sign.RotateY(Mathf.Pi);
        Expect("panel", "");
        Expect("zone", "");
        Expect("wall", "but reaches panel-mesh");
        Expect("crate", "but the bay holds nothing of that name");
    }

    private void CheckSignFacing(Label3D sign)
    {
        sign.DoubleSided = true;
        Expect("panel", "but reaches sign");
        sign.DoubleSided = false;
        sign.RotateY(Mathf.Pi);
        Expect("panel", "but reaches sign");
    }

    private void Expect(string wanted, string miss)
    {
        _printed.Lines.Clear();
        _sight.Call("check", this, "shot", wanted);
        var line = miss.Length == 0 ? "" : $"CAPTURE miss shot: should show {wanted} {miss}\n";
        SmokeChecks.ExpectEqual(string.Concat(_printed.Lines), line, $"what the aim check printed for {wanted}");
    }
}
