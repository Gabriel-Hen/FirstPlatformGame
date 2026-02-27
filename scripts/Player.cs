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
    public float Velocidade = 100.0f;

    [Export]
    public float ForcaPulo = -200.0f;

    [Export]
    public float Aceleracao = 1500.0f;

    [Export]
    public float Friccao = 1000.0f;

    [Export]
    public float EscalaAgachado = 0.5f; // 50% do tamanho original

    [Export]
    public float MultiplicadorVelocidadeAgachado = 0.7f; // mais lento agachado

    [Export]
    public float VelocidadeCorrendo = 200.0f;

    [Export]
    public float TempoDash = 0.2f;

    [Export]
    public float Vida = 400.0f;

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
    private bool _estaNoDash = false;
    private Vector2 _direcaoDash = Vector2.Zero;

    public override void _Ready()
    {
        escalaOriginal = AnimatedSprite2D.Scale;
        var shape = CollisionShape2D.Shape as CapsuleShape2D;
        tamanhoOriginal = shape.Height;
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocidade = Velocity;

        if (!estaAtacando && !_estaNoDash)
        {
            SetInvencivel(false);
        }

        // Add the gravity.
        if (!IsOnFloor())
        {
            velocidade += GetGravity() * (float)delta;
        }

        if (IsOnFloor())
        {
            totalPulo = 0;
        }

        // Handle Jump.
        if (Input.IsActionJustPressed("pular") && totalPulo < 2)
        {
            totalPulo++;
            velocidade.Y = ForcaPulo;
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

        if (Input.IsActionJustPressed("correr") && !_estaNoDash)
        {
            ComecarDash();
        }

        // Get the input direction and handle the movement/deceleration.
        // As good practice, you should replace UI actions with custom gameplay actions.
        Vector2 direcao = Input.GetVector("mover_esquerda", "mover_direita", "ui_up", "ui_down");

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

        if (_estaNoDash)
        {
            ExecutarDash(delta);
            return;
        }

        float velocidadeAtual = correndo ? VelocidadeCorrendo : Velocidade;
        if (estaAbaixado)
        {
            velocidadeAtual *= MultiplicadorVelocidadeAgachado;
        }

        Vector2 movimento = new Vector2(direcao.X, 0);

        if (direcao.X != 0)
        {
            AnimatedSprite2D.FlipH = direcao.X > 0;
        }

        if (direcao != Vector2.Zero)
        {
            velocidade.X = Mathf.MoveToward(
                Velocity.X,
                movimento.X * velocidadeAtual,
                Aceleracao * (float)delta
            );
        }
        else
        {
            velocidade.X = Mathf.MoveToward(Velocity.X, 0, Friccao * (float)delta);
        }

        MostrarAnimacao();

        Velocity = velocidade;
        MoveAndSlide();
    }

    public void SofrerDano(float dano)
    {
        Vida -= dano;
        if (Vida <= 0)
        {
            CollisionShape2D.SetDeferred("disabled", true);
            GetTree().ReloadCurrentScene();
        }
    }

    private void ComecarDash()
    {
        // 🔥 DIREÇÃO QUE ESTÁ VIRADO (baseado no sprite flip!)
        _direcaoDash = !GetNode<AnimatedSprite2D>("AnimatedSprite2D").FlipH
            ? Vector2.Left
            : Vector2.Right;

        _estaNoDash = true;
        SetInvencivel(true); // sua invencibilidade
        // Para em 1s
        GetTree().CreateTimer(TempoDash).Timeout += () =>
        {
            GD.Print("dash acabou");
            _estaNoDash = false;
            SetInvencivel(false);
        };
    }

    private void ExecutarDash(double delta)
    {
        Velocity = _direcaoDash * VelocidadeCorrendo;
        MoveAndSlide();
    }

    private void MostrarAnimacao()
    {
        if (estaAtacando)
        {
            AnimatedSprite2D.Play("rolando_alta_velocidade");
            return;
        }

        Vector2 direcao = Input.GetVector("mover_esquerda", "mover_direita", "ui_up", "ui_down");

        if (direcao.X != 0)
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
        AnimatedSprite2D.Scale = escalaOriginal * EscalaAgachado;
        var shape = CollisionShape2D.Shape as CapsuleShape2D;
        shape.Height = tamanhoOriginal * EscalaAgachado;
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
