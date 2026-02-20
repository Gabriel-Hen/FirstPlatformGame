using System;
using Godot;

namespace MetroidGodot.scripts;

public partial class Player : CharacterBody2D
{
    [Export]
    public AnimatedSprite2D AnimatedSprite2D { get; set; }

    [Export]
    public CollisionShape2D CollisionShape2D { get; set; }

    [Export]
    public float Speed = 100.0f;

    [Export]
    public float JumpVelocity = -200.0f;

    [Export]
    public float Acceleration = 1500.0f;

    [Export]
    public float Friction = 1000.0f;

    [Export]
    public float CrouchScale = 0.5f; // 50% do tamanho original

    [Export]
    public float CrouchSpeedMultiplier = 0.7f; // mais lento agachado

    [Export]
    public float VelocidadeCorrendo = 200.0f;

    public bool estaAtacando = false;
    private byte totalPulo = 0;
    private bool estaAbaixado = false;
    private Vector2 escalaOriginal = Vector2.One;
    private float tamanhoOriginal;
    private bool inputAbaixadoPressionado = false;
    private bool correndo = false;
    private ulong ultimaTeclaDireitaPressionada = 0;
    private ulong ultimaTeclaEsquerdaPressionada = 0;
    private float TempoIntervaloDuploClick = 300.0f;

    public override void _Ready()
    {
        escalaOriginal = AnimatedSprite2D.Scale;
        var shape = CollisionShape2D.Shape as CapsuleShape2D;
        tamanhoOriginal = shape.Height;
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        SetInvencivel(false);
        // Add the gravity.
        if (!IsOnFloor())
        {
            velocity += GetGravity() * (float)delta;
        }

        if (IsOnFloor())
        {
            totalPulo = 0;
        }

        // Handle Jump.
        if (Input.IsActionJustPressed("pular") && totalPulo < 2)
        {
            totalPulo++;
            velocity.Y = JumpVelocity;
        }

        if (totalPulo == 2 && Input.IsActionPressed("agachar"))
        {
            estaAtacando = true;
            SetInvencivel(true);
        }
        else
        {
            estaAtacando = false;
        }

        // Get the input direction and handle the movement/deceleration.
        // As good practice, you should replace UI actions with custom gameplay actions.
        Vector2 direction = Input.GetVector("mover_esquerda", "mover_direita", "ui_up", "ui_down");

        bool querAbaixar = Input.IsActionPressed("agachar");

        if (querAbaixar != inputAbaixadoPressionado)
        {
            inputAbaixadoPressionado = querAbaixar;
            if (querAbaixar && IsOnFloor())
            {
                Agachar();
            }
            else
            {
                Levantar();
            }
        }

        if (Input.IsActionJustPressed("mover_esquerda"))
        {
            VerificarDuploClick(ref ultimaTeclaEsquerdaPressionada, "mover_esquerda");
        }

        if (Input.IsActionJustPressed("mover_direita"))
        {
            VerificarDuploClick(ref ultimaTeclaDireitaPressionada, "mover_direita");
        }

        float currentSpeed = correndo ? VelocidadeCorrendo : Speed;
        if (estaAbaixado)
        {
            currentSpeed *= CrouchSpeedMultiplier;
        }

        Vector2 movimento = new Vector2(direction.X, 0);

        if (direction.X != 0)
        {
            AnimatedSprite2D.FlipH = direction.X > 0;
        }

        if (direction != Vector2.Zero)
        {
            velocity.X = Mathf.MoveToward(
                Velocity.X,
                movimento.X * currentSpeed,
                Acceleration * (float)delta
            );
        }
        else
        {
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Friction * (float)delta);
        }

        MostrarAnimacao();

        Velocity = velocity;
        MoveAndSlide();
    }

    private void MostrarAnimacao()
    {
        if (estaAtacando)
        {
            AnimatedSprite2D.Play("rolando_alta_velocidade");
            return;
        }

        Vector2 direction = Input.GetVector("mover_esquerda", "mover_direita", "ui_up", "ui_down");

        if (direction.X != 0)
        {
            string animacao = correndo ? "correndo" : "andando";
            AnimatedSprite2D.Play(animacao);
        }
        else
        {
            AnimatedSprite2D.Stop();
        }
    }

    private void Agachar()
    {
        if (estaAbaixado)
        {
            return;
        }

        estaAbaixado = true;
        AnimatedSprite2D.Scale = escalaOriginal * CrouchScale;
        var shape = CollisionShape2D.Shape as CapsuleShape2D;
        shape.Height = tamanhoOriginal * CrouchScale;
    }

    private void Levantar()
    {
        if (!estaAbaixado)
        {
            return;
        }

        estaAbaixado = false;
        AnimatedSprite2D.Scale = escalaOriginal;
        var shape = CollisionShape2D.Shape as CapsuleShape2D;
        shape.Height = tamanhoOriginal;
    }

    private void VerificarDuploClick(ref ulong tempoUltimaTeclaPressionada, string tecla)
    {
        ulong tempoAtual = Time.GetTicksMsec();

        correndo = ((tempoAtual - tempoUltimaTeclaPressionada) < TempoIntervaloDuploClick);

        tempoUltimaTeclaPressionada = tempoAtual;
    }

    public void SetInvencivel(bool invencivel)
    {
        if (invencivel)
            CollisionShape2D.VisibilityLayer = 0; // some da física
        else
            CollisionShape2D.VisibilityLayer = 1; // volta ao normal
    }
}
