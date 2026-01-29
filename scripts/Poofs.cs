using AO;
using System.Buffers;

public partial class SmokePoof : Component
{
    float timer = 0;
    public Spine_Animator Animator;

    public override void Awake()
    {
        base.Awake();

        Animator = GetComponent<Spine_Animator>();

        Animator.Awaken();
        var sm = StateMachine.Make();
        var layer = sm.CreateLayer("main");
        var idle = layer.CreateState("poof", 0, false);      
        layer.InitialState = (idle);       
        Animator.SpineInstance.SetStateMachine(sm, Animator.Entity);
    }

    public override void Update()
    {
        base.Update();
        timer += Time.DeltaTime;
        if (timer > 2f)
        {
            Entity.Destroy();
        }
    }
}

public partial class MissleExplosion : Component
{
    float timer = 0;
    public Spine_Animator Animator;

    public override void Awake()
    {
        base.Awake();

        Animator = GetComponent<Spine_Animator>();

        Animator.Awaken();
        var sm = StateMachine.Make();
        var layer = sm.CreateLayer("main");
        var idle = layer.CreateState("TOY98/hit_effect", 0, false);
        layer.InitialState = (idle);
        Animator.SpineInstance.SetStateMachine(sm, Animator.Entity);        
    }

    public override void Update()
    {
        base.Update();
        timer += Time.DeltaTime;
        if (timer > 0.23f)
        {
            Entity.Destroy();
        }
    }
}

public partial class SlowSmokePoof : Component
{
    float timer = 0;
    public Spine_Animator Animator;

    public override void Awake()
    {
        base.Awake();

        Animator = GetComponent<Spine_Animator>();

        Animator.Awaken();
        var sm = StateMachine.Make();
        var layer = sm.CreateLayer("main");
        var idle = layer.CreateState("poof2", 0, false);
        layer.InitialState = (idle);
        Animator.SpineInstance.SetStateMachine(sm, Animator.Entity);
    }
    public override void Update()
    {
        base.Update();
        timer += Time.DeltaTime;
        if (timer > 2f)
        {
            Entity.Destroy();
        }
    }
}

public class MushroomCrater : Component
{
    float timer = 0;
    [Serialized] public Sprite_Renderer Sprite;

    public override void Update()
    {
        timer += Time.DeltaTime;
        if (timer <= 0.2f)
        {
            Sprite.Entity.Scale = new Vector2(0.15f * (timer / 0.2f), 0.15f * (timer / 0.2f));
        }
        else
        {
            Sprite.Entity.Scale = new Vector2(0.15f, 0.15f);
        }

        if (timer >= 5f)
        {
            Sprite.Tint = new Vector4(1, 1, 0, 1 - ((timer - 5f) / 2f));
        }

        if (timer >= 7f)
        {
            Entity.Destroy();
        }
    }
}

public class MushroomBatCrater : Component
{
    float timer = 0;
    [Serialized] public Sprite_Renderer Sprite;

    public override void Update()
    {
        timer += Time.DeltaTime;
        if (timer <= 0.2f)
        {
            Sprite.Entity.Scale = new Vector2(1f * (timer / 0.2f), 1f * (timer / 0.2f));
        }
        else
        {
            Sprite.Entity.Scale = new Vector2(1f, 1f);
        }

        if (timer >= 5f)
        {
            Sprite.Tint = new Vector4(1, 1, 0, 1 - ((timer - 5f) / 2f));
        }

        if (timer >= 7f)
        {
            Entity.Destroy();
        }
    }
}

public partial class TargetIndiciator : Component
{
    float timer = 0;
    public Spine_Animator Animator;

    public override void Awake()
    {
        base.Awake();

        Animator = GetComponent<Spine_Animator>();

        Animator.Awaken();
        var sm = StateMachine.Make();
        var layer = sm.CreateLayer("main");
        var idle = layer.CreateState("Idle", 0, true);
        layer.InitialState = (idle);
        Animator.SpineInstance.SetStateMachine(sm, Animator.Entity);
    }

    public override void Update()
    {
        base.Update();
        timer += Time.DeltaTime;
        if (timer >= 3f)
        {
            Entity.Destroy();
        }
    }
}

public partial class BulletHit : Component
{
    float timer = 0;
    public Spine_Animator Animator;

    public override void Awake()
    {
        base.Awake();

        Animator = GetComponent<Spine_Animator>();

        Animator.Awaken();
        var sm = StateMachine.Make();
        var layer = sm.CreateLayer("main");
        var idle = layer.CreateState("hit", 0, false);
        layer.InitialState = (idle);
        Animator.SpineInstance.SetStateMachine(sm, Animator.Entity);
    }
    public override void Update()
    {
        base.Update();
        timer += Time.DeltaTime;
        if (timer > 0.35f)
        {
            Entity.Destroy();
        }
    }
}

public partial class HealingPoof : Component
{
    float timer = 0;
    public Spine_Animator Animator;

    public MyPlayer Owner;

    public bool isSpeed = false;
    public bool isFoam = false;

    float endTime = 5f;

    public override void Awake()
    {
        base.Awake();

        Animator = GetComponent<Spine_Animator>();

        Animator.Awaken();
        var sm = StateMachine.Make();
        var layer = sm.CreateLayer("main");
        var idle = layer.CreateState("heal", 0, true);
        layer.InitialState = (idle);
        Animator.SpineInstance.SetStateMachine(sm, Animator.Entity);
    }

    public override void Update()
    {
        base.Update();

        if (isSpeed)
        {
            Animator.SpineInstance.ColorMultiplier = new Vector4(0, 1, 0.25f, 1f);
            endTime = 10f;
        }
        else if (isFoam)
        {
            Animator.SpineInstance.ColorMultiplier = new Vector4(1, 1, 1f, 1f);
            endTime = 30f;
        }
        else
        {
            Animator.SpineInstance.ColorMultiplier = new Vector4(1, 0, 0.25f, 1f);
        }

        timer += Time.DeltaTime;
        if (timer > (endTime))
        {
            Entity.Destroy();
        }
        if (Owner.Alive())
        {
            Entity.Position = Owner.Position + new Vector2(-0.055f, 0.15f);
        }
    }
}

public partial class NukeExplosion : Component
{
    float timer = 0;
    public Spine_Animator Animator;
    [Serialized] public Sprite_Renderer NukeSprite;

    Vector2 startPos;

    public override void Awake()
    {
        base.Awake();

        Animator = GetComponent<Spine_Animator>();

        NukeSprite.Awaken();
        startPos = NukeSprite.Entity.Position;
       
    }

    bool Nuked = false;
    public override void Update()
    {
        base.Update();
        timer += Time.DeltaTime;

        if (!Nuked)
        {
            NukeSprite.Entity.Position = Vector2.Lerp(startPos, Entity.Position, timer / 3f);
        }

        if (timer >= 3f && !Nuked)
        {
            NukeSprite.LocalEnabled = false;

            Animator = GetComponent<Spine_Animator>();

            Animator.Awaken();
            Animator.SpineInstance.Speed = 1f;
            Animator.SpineInstance.SetAnimation("Nuke_explosion", false);
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/nuke_explode.wav"), new SFX.PlaySoundDesc() { Volume = 0.5f });

            var crater = References.Instance.NukeCrater.Instantiate();
            crater.Position = Entity.Position;
            if (Network.LocalPlayer != null)
            {
                ((MyPlayer)Network.LocalPlayer).ShakeScreen(0.35f, 3f);
                ((MyPlayer)Network.LocalPlayer).SetFlash(References.Instance.loseRed);
            }

            Nuked = true;
        }

        if (timer >= 5f)
        {
            Animator.SpineInstance.ColorMultiplier = new Vector4(1, 1, 1, 1 - ((timer - 5f) / 35f));
        }

        if (timer >= 50)
        {
            Entity.Destroy();
        }
    }
}

public class NukeCraterPoof : Component
{
    float timer = 0;
    [Serialized] public Sprite_Renderer Sprite;

    public override void Update()
    {
        timer += Time.DeltaTime;
        if (timer <= 0.3f)
        {
            Sprite.Entity.Scale = new Vector2(10f * (timer / 0.3f), 10f * (timer / 0.3f));
        }
        else
        {
            Sprite.Entity.Scale = new Vector2(10f, 10f);
        }

        if (timer >= 5f)
        {
            Sprite.Tint = new Vector4(1, 1, 0, 1 - ((timer - 5f) / 2f));
        }

        if (timer >= 7f)
        {
            Entity.Destroy();
        }
    }
}

public partial class LightningStrike : Component
{
    float timer = 0;
    public Spine_Animator Animator;

    public override void Awake()
    {
        base.Awake();

        Animator = GetComponent<Spine_Animator>();

        Animator.Awaken();
        var sm = StateMachine.Make();
        var layer = sm.CreateLayer("main");
        var start = layer.CreateState("start", 0, false);
        var end = layer.CreateState("end", 0, false);
        layer.InitialState = (start);

        layer.CreateTransition(start, end, true);

        Animator.SpineInstance.SetStateMachine(sm, Animator.Entity);
        Animator.SpineInstance.Speed = 1f;
    }

    bool start = false;
    public override void Update()
    {
        base.Update();
        if (!start)
        {
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/sprunki/lightning_bolt.wav"), new SFX.PlaySoundDesc() { Positional = true, Position = Entity.Position, Volume = 0.5f });
            start = true;
        }
        timer += Time.DeltaTime;
        if (timer > 2f)
        {
            Entity.Destroy();
        }
    }
}

public partial class Meteor : Component
{
    float timer = 0;
    [Serialized] public Spine_Animator Animator;

    public override void Awake()
    {
        base.Awake();

        Animator.Awaken();
        var sm = StateMachine.Make();
        var layer = sm.CreateLayer("main");
        var start = layer.CreateState("meteor_fall_lava_explode", 0, false);
        layer.InitialState = (start);

        Animator.SpineInstance.SetStateMachine(sm, Animator.Entity);
        Animator.SpineInstance.Speed = 1f;

    }

    bool start = false;
    public override void Update()
    {
        base.Update();
        if (!start)
        {          
            Animator.Entity.LocalPosition = new Vector2(0, 0);
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/whoosh_object_pass_large_to_left_01.wav"), new SFX.PlaySoundDesc() { Positional = true, Position = Entity.Position, Volume = 0.5f });
            start = true;
        }
        timer += Time.DeltaTime;
        if (timer > 2f)
        {
            Entity.Destroy();
        }
    }
}

public partial class GravityPortal : Component
{
    float timer = 0;
    [Serialized] public Spine_Animator Animator;

    public override void Awake()
    {
        base.Awake();

        Animator.Awaken();
        var sm = StateMachine.Make();
        var layer = sm.CreateLayer("main");
        var start = layer.CreateState("AGB_gravity_field_loop", 0, true);
        var end = layer.CreateState("AGB_gravity_field_despawn", 0, false);
        
        layer.InitialState = (start);

        Animator.SpineInstance.SetStateMachine(sm, Animator.Entity);
        Animator.SpineInstance.Speed = 1f;

        var trigger = Animator.SpineInstance.StateMachine.CreateVariable("end", StateMachineVariableKind.TRIGGER);
        layer.CreateTransition(start, end, false).CreateTriggerCondition(trigger);

        Animator.SpineInstance.ColorMultiplier = new Vector4(1, 1, 1, 0.45f);
    }

    bool start = false;
    bool ending = false;
    public override void Update()
    {
        base.Update();
        if (!start)
        {
            //SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/sprunki/lightning_bolt.wav"), new SFX.PlaySoundDesc() { Positional = true, Position = Entity.Position, Volume = 0.5f });
            start = true;
        }
        timer += Time.DeltaTime;

        if (timer >= 21.5f && !ending)
        {
            Animator.SpineInstance.StateMachine.SetTrigger("end");
            ending = true;
        }

        if (timer > 25f)
        {
            Entity.Destroy();
        }
    }
}