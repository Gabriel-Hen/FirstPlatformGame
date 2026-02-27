using System;
using System.Collections;
using Godot;

namespace MetroidGodot.scripts;

public partial class EnemyPerseguicao : Node2D
{
    [Export]
    public Player Player;

    [Export]
    public RayCast2D RaioVisao;

    [Export]
    public float Velocidade = 90;

    private bool _vendoPlayer = false;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready() { }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        if (Player == null)
        {
            return;
        }

        Vector2 direcaoPlayer = (Player.GlobalPosition - GlobalPosition).Normalized();
        RaioVisao.TargetPosition = direcaoPlayer * 300;
        RaioVisao.GlobalPosition = GlobalPosition;

        _vendoPlayer = false;

        float distancia = GlobalPosition.DistanceTo(Player.GlobalPosition);
        if (distancia <= 300)
        {
            _vendoPlayer = true;
        }

        if (_vendoPlayer)
        {
            GlobalPosition = GlobalPosition.MoveToward(
                Player.GlobalPosition,
                Velocidade * (float)delta
            );
        }
    }
}
