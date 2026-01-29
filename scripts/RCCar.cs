using AO;

public partial class RCCar : Component
{
    [Serialized] public MyPlayer ControllingPlayer;
    [Serialized] public Spine_Animator Spine;
    [Serialized] public Rigidbody RB;
    [Serialized] public Movement_Agent Agent;

    public float DestroyAfterTime;
    public ulong CarSFX;

    public override void Awake()
    {
        // Set up Movement_Agent velocity callback
        if (Agent.Alive())
        {
            var maxSpeed = 24.5f;
            var accel = 20f;
            var friction = 10f;

            Agent.CustomVelocityCallback = (agent, currentVelocity, input, dt) =>
            {
                var targetVelocity = input * maxSpeed;
                var lerpRate = input.LengthSquared > 0.0001f ? accel : friction;
                var t = 1f - MathF.Exp(-lerpRate * dt);
                var nextVelocity = Vector2.Lerp(currentVelocity, targetVelocity, t);
                return nextVelocity;
            };
        }

        Spine.Awaken();
        var sm = StateMachine.Make();
        var layer = sm.CreateLayer("main");
        var movingVar = sm.CreateVariable("moving", StateMachineVariableKind.BOOLEAN);
        var explodeVar = sm.CreateVariable("explode", StateMachineVariableKind.TRIGGER);
        var idleState = layer.CreateState("idle", 0, true);
        var movingState = layer.CreateState("moving", 0, true);
        var explodeState = layer.CreateState("explodes", 0, false);

        layer.CreateTransition(idleState, movingState, false).CreateBoolCondition(movingVar, true);
        layer.CreateTransition(movingState, idleState, false).CreateBoolCondition(movingVar, false);
        layer.CreateGlobalTransition(explodeState).CreateTriggerCondition(explodeVar);

        layer.InitialState = (idleState);

        Spine.SpineInstance.SetStateMachine(sm, Entity);

        CarSFX = SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/rc_car_move_loop.wav"), new SFX.PlaySoundDesc() { Positional = true, EntityToFollow = Entity, Loop = true, LoopTimeout = 60, Volume = 0.5f });
    }

    public override void Update()
    {
        SFX.SetLoopTimeout(CarSFX, 1);

        // Feed input on server
        if (Network.IsServer && Agent.Alive())
        {
            Agent.InputThisFrame = ControllingPlayer.Alive() ? ControllingPlayer.InputThisFrame : Vector2.Zero;
        }

        if (Network.IsServer)
        {
            if (DestroyAfterTime > 0)
            {
                DestroyAfterTime -= Time.DeltaTime;
                if (DestroyAfterTime <= 0)
                {
                    Network.Despawn(Entity);
                    Entity.Destroy();
                }
            }
        }

        if (RB.Velocity.X > 0.01f)
        {
            Spine.SpineInstance.Scale = new Vector2(1, 1);
        }
        else if (RB.Velocity.X < -0.01f)
        {
            Spine.SpineInstance.Scale = new Vector2(-1, 1);
        }

        Spine.SpineInstance.StateMachine.SetBool("moving", RB.Velocity.LengthSquared > 1f);
    }

    public void Explode()
    {
        SFX.Stop(CarSFX);
        SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/rc_car_explode.wav"), new SFX.PlaySoundDesc() { Positional = true, Position = Position, Volume = 0.6f });
        Spine.SpineInstance.StateMachine.SetTrigger("explode");
        DestroyAfterTime = 2;

        if (Network.IsServer)
        {
            foreach (var player in Scene.Components<MyPlayer>())
            {
                if (player.IsDead || player.PlayerRole == ControllingPlayer.PlayerRole) continue;
                var distance = Vector2.Distance(player.Position, Position);
                if (distance <= 2)
                {
                    player.CallClient_CAddHitEffect((Player)player, 100, ControllingPlayer);
                }
            }
        }
    }

    public override void OnDestroy()
    {
        SFX.Stop(CarSFX);
    }
}