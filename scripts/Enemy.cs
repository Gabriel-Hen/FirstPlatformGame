using System;
using Godot;

namespace MetroidGodot.scripts;

public partial class Enemy : Node2D
{
    [Export]
    public AnimatedSprite2D AnimatedSprite2D { get; set; }

    [Export]
    public CollisionShape2D CollisionShape2D { get; set; }

    [Export]
    public Killzone Killzone { get; set; }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        Killzone.BodyEntered += OnEnemyKillzoneEntered;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) { }

    private void OnEnemyKillzoneEntered(Node2D body)
    {
        if (!body.IsInGroup("player"))
        {
            return;
        }

        if (body is Player player && player.estaAtacando)
        {
            // some da física ANTES do próximo frame
            CollisionShape2D.LightMask = 0;

            QueueFree();

            // reativa depois
            player.CallDeferred(nameof(Player.SetInvencivel), false);
        }
    }
}
