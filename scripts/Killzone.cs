using System;
using Godot;

namespace MetroidGodot.scripts;

public partial class Killzone : Area2D
{
    [Export]
    public Timer Timer { get; set; }

    private bool ativo = true;

    public override void _Ready()
    {
        BodyEntered += OnPlayerEntered;
        Timer.Timeout += OnTimerTimeout;
    }

    public void OnPlayerEntered(Node2D body)
    {
        var paiEnemy = GetParentOrNull<Enemy>();
        var player = body as Player;
        GD.Print(
            $"collision player: {player.CollisionShape2D.VisibilityLayer} | pai enemy: {paiEnemy}"
        );
        if (player != null && player.CollisionShape2D.VisibilityLayer != 0 && paiEnemy == null)
        {
            Engine.TimeScale = 0.5f;
            player.CollisionShape2D.SetDeferred("disabled", true);
            Timer.Start();
        }
        else if (player != null && player.CollisionShape2D.VisibilityLayer != 0 && paiEnemy != null)
        {
            player.SofrerDano(100f);
        }
    }

    private void OnTimerTimeout()
    {
        Engine.TimeScale = 1f;
        GetTree().ReloadCurrentScene();
    }
}
