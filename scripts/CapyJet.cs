using AO;

public partial class CapyJet : Component
{
    [Serialized] Spine_Animator Spine;
    public float YCoord;
    [Serialized] public float Speed;

    public override void Awake()
    {
        base.Awake();
        Spine.Awaken();
        var sm = StateMachine.Make();
        var layer = sm.CreateLayer("main");
        var idle = layer.CreateState("flying", 0, true);
        layer.InitialState = (idle);
        Spine.SpineInstance.SetStateMachine(sm, Spine.Entity);
    }

    public float timer = 0f;
    public bool start = false;
    public override void Update()
    {
        base.Update();

        if (Util.OneTime(start == false, ref start))
        {
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/jet.wav"), new() { Speed = 1.5f, Volume = 0.5f });
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/whoosh_slow.wav"), new() { Positional = true, Position = Entity.Position, Speed = 0.5f , EntityToFollow = Entity});
        }

        timer += Time.DeltaTime;
        Spine.Entity.Position = new Vector2(Spine.Entity.Position.X + (Speed * Time.DeltaTime), YCoord + 3f);

        if (timer >= 10)
        {
            Entity.Destroy();
        }
    }
}

public partial class AirStrikeMissle : Component
{
    [Serialized] Spine_Animator SpineAnimator;
    public Vector2 StrikeCoord;

    public Vector2 OGCoord;

    public override void Awake()
    {
        SpineAnimator.Awaken();
        var sm = StateMachine.Make();
        var layer = sm.CreateLayer("main");
        var idle = layer.CreateState("TOY98/missile_idle", 0, true);
        layer.InitialState = (idle);
        SpineAnimator.SpineInstance.SetStateMachine(sm, SpineAnimator.Entity);

        SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/Whoosh.wav"), new() { Positional = true, Position = Entity.Position, Speed = 0.5f, EntityToFollow = Entity });
    }

    public float timer = 0f;
    bool explode = false;
    bool shake = false;

    bool start = false;
    public override void Update()
    {
        base.Update();

        if (Util.OneTime(start == false, ref start))
        {
            OGCoord = Entity.Position;
        }

        timer += Time.DeltaTime;
        if (timer <= 1f)
        {
            SpineAnimator.Entity.Position = Vector2.Lerp(OGCoord, StrikeCoord, timer / 1f);
        }

        if (timer >= 0.9f && !shake)
        {
            if (Network.LocalPlayer.Alive()) ((MyPlayer)Network.LocalPlayer).ShakeScreen(0.2f, 1.5f);
            shake = true;
        }

        if (timer >= 1f && !explode)
        {
            // spawn crater and shake screen
            var crater = References.Instance.MushBatCrater.Instantiate();
            crater.Position = StrikeCoord;
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/explosion_missle.wav"), new() { Positional = true, Position = Entity.Position });
            //if (Network.LocalPlayer.Alive()) ((MyPlayer)Network.LocalPlayer).ShakeScreen(0.2f, 1.5f);
            // spawn target
            var target = References.Instance.SmallExplosion.Instantiate();
            target.Position = StrikeCoord;
            explode = true;
            Entity.Destroy();
        }
    }
}