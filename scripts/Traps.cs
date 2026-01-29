using AO;

public partial class Trap : Component
{
    [Serialized] public Sprite_Renderer Sprite;
    [Serialized] public Spine_Animator Rig;
    public Collider Collider;

    public bool Triggered = false;

    public override void Awake()
    {
        Collider = GetComponent<Collider>();
        if (Collider != null && Network.IsServer)
        {
            Collider.OnCollisionEnter += other =>
            {
                var player = other.GetComponent<MyPlayer>();
                if (player.Alive() && !Triggered &&
                !player.IsDead)
                {
                    TriggerTrap(player);
                    Triggered = true;
                }
            };
        }
    }

    public virtual void TriggerTrap(MyPlayer player)
    {
        // For overrides. Maybe something here later for default traps idk.
    }

    public void DestroyTrap()
    {
        if (Network.IsServer)
        {
            Network.Despawn(Entity);
            Entity.Destroy();
        }
    }
}

public partial class BearTrap : Trap
{
    private SyncVar<int> _playerRole = new((int)PlayerRole.Spectator);
    public PlayerRole PlayerRole
    {
        get => (PlayerRole)_playerRole.Value;
        set => _playerRole.Set((int)value);
    }
    float destroyTimer;

    public MyPlayer Owner;

    public override void Awake()
    {
        // setup spine stuff etc
        Rig.Awaken();
        var sm = StateMachine.Make();
        var layer = sm.CreateLayer("main");
        var appear = layer.CreateState("RAMB132/beartrap_spawn", 0, false);
        var idle = layer.CreateState("RAMB132/beartrap_idle", 0, true);
        var triggered = layer.CreateState("RAMB132/beartrap_cm_activate", 0, false);
        var trigger = sm.CreateVariable("myTrigger", StateMachineVariableKind.TRIGGER);
        layer.CreateTransition(appear, idle, true);
        layer.CreateGlobalTransition(triggered).CreateTriggerCondition(trigger);
        layer.InitialState = (appear);
        Rig.SpineInstance.SetStateMachine(sm, Rig.Entity);

        SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/beartrap_spawn.wav"), new() { Positional = true, Position = Entity.Position });
    }

    bool initLazy = false;
    public override void Update()
    {
        base.Update();

        if (Util.OneTime(initLazy == false, ref initLazy))
        {
            Collider = GetComponent<Collider>();
            if (Collider != null && Network.IsServer)
            {
                Collider.OnCollisionEnter += other =>
                {
                    var player = other.GetComponent<MyPlayer>();
                    if (player.Alive() && !Triggered &&
                    !player.IsDead &&
                    player.PlayerRole != PlayerRole)
                    {
                        TriggerTrap(player);
                        Triggered = true;
                    }
                };
            }

            _playerRole.OnSync += (old, value) =>
            {
                if (Network.LocalPlayer != null)
                {
                    if ((int)((MyPlayer)Network.LocalPlayer).PlayerRole != _playerRole)
                    {
                        Rig.LocalEnabled = false;
                    }
                }
            };
            
        }

        if (Network.IsServer)
        {
            if (destroyTimer > 0)
            {
                destroyTimer -= Time.DeltaTime;
                if (destroyTimer <= 0)
                {
                    Network.Despawn(Entity);
                    Entity.Destroy();
                }
            }
        }
    }

    public override void TriggerTrap(MyPlayer player)
    {
        // add effect
        CallClient_AddBearTrap(player);
        destroyTimer = 8f;
    }

    [ClientRpc]
    public void AddBearTrap(MyPlayer player)
    {
        if (player.Alive())
        {
            Rig.LocalEnabled = true;
            Rig.SpineInstance.StateMachine.SetTrigger("myTrigger");
            player.AddEffect<EffectBearTrapped>();
            Entity.Position = player.Position;

            if (Network.IsServer && player.Alive() && Owner.Alive())
            {
                player.CallClient_CAddHitEffect(player, 25, Owner);
            }

            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/beartrap_cm_activate.wav"), new() { Positional = true, Position = Entity.Position });
        }
    }
}

public partial class MrCloud : Trap
{
    private SyncVar<int> _playerRole = new((int)PlayerRole.Spectator);
    public PlayerRole PlayerRole
    {
        get => (PlayerRole)_playerRole.Value;
        set => _playerRole.Set((int)value);
    }
    float destroyTimer;

    public MyPlayer Owner;

    SyncVar<Entity> target = new();

    List<MyPlayer> playersHit = new List<MyPlayer>();  

    Random rnd = new Random();

    public override void Awake()
    {
        
        if (Network.LocalPlayer.Alive())
        {
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/sprunki/evil_cloud_appear.wav"), new SFX.PlaySoundDesc() { Positional = true, Position = Entity.Position, Volume = 0.5f , EntityToFollow = this.Entity});
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/sprunki/evil_cloud_ambient_loop.wav"), new SFX.PlaySoundDesc() { Positional = true, Position = Entity.Position, Volume = 0.5f, EntityToFollow = this.Entity });
        }
    }

    float timer = 0;
    float lightningTimer = 0;

    public override void Update()
    {
        base.Update();
        timer += Time.DeltaTime;
        lightningTimer += Time.DeltaTime;

        if (Network.IsServer)
        {
            // target acquisition
            if (!target.Value.Alive() ||
                target.Value.GetComponent<MyPlayer>().IsDead)
            {
                foreach (MyPlayer p in Scene.Components<MyPlayer>())
                {
                    if (p.PlayerRole != PlayerRole.Spectator &&
                        p.PlayerRole != PlayerRole &&
                        !p.IsDead &&
                        Vector2.Distance(p.Entity.Position, this.Entity.Position) <= 12)
                    {
                        target.Set(p.Entity);
                    }
                }
            }

            if (target.Value.Alive() &&
                !target.Value.GetComponent<MyPlayer>().IsDead)
            {
                Entity.Position = BBUtil.MoveTowards(Entity.Position, target.Value.Position, 0.095f);
            }
          
        }

        if (lightningTimer >= 2f)
        {
            Entity VFX = Entity.Instantiate(Assets.GetAsset<Prefab>("LightningStrikePrefab.prefab"));
            VFX.Position = Entity.Position + new Vector2(rnd.Next(-10, 10) * 0.1f, rnd.Next(-10, 10) * 0.1f);
            lightningTimer = 0;
            if (Network.IsServer)
            {
                playersHit.Clear();

                // Hit reg
                foreach (MyPlayer player in Scene.Components<MyPlayer>())
                {
                    if (Vector2.Distance(Entity.Position, player.Position) <= 1.8f)
                    {
                        if (player.Alive() && !Triggered &&
                        !player.IsDead &&
                        player.PlayerRole != PlayerRole &&
                        !playersHit.Contains(player))
                        {
                            TriggerTrap(player);
                            playersHit.Add(player);
                        }
                    }
                }
            }
        }

        if (timer >= 35 && Network.IsServer)
        {
            Network.Despawn(Entity);
            Entity.Destroy();
        }
    }

    public override void TriggerTrap(MyPlayer player)
    {
        // add effect, delete trap
        if (player.Alive() && Owner.Alive())
        {
            player.CallClient_CAddHitEffect(player, 40, Owner);
        }
    }
}

public partial class BeeCloud : Trap
{
    private SyncVar<int> _playerRole = new((int)PlayerRole.Spectator);
    public PlayerRole PlayerRole
    {
        get => (PlayerRole)_playerRole.Value;
        set => _playerRole.Set((int)value);
    }
    float destroyTimer;

    public MyPlayer Owner;

    SyncVar<Entity> target = new();

    List<MyPlayer> playersHit = new List<MyPlayer>();

    Random rnd = new Random();

    public override void Awake()
    {

        if (Network.LocalPlayer.Alive())
        {
           // SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/sprunki/evil_cloud_appear.wav"), new SFX.PlaySoundDesc() { Positional = true, Position = Entity.Position, Volume = 0.5f, EntityToFollow = this.Entity });
           // SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/sprunki/evil_cloud_ambient_loop.wav"), new SFX.PlaySoundDesc() { Positional = true, Position = Entity.Position, Volume = 0.5f, EntityToFollow = this.Entity });
        }

        Rig = GetComponent<Spine_Animator>();

        Rig.Awaken();
        var sm = StateMachine.Make();
        var layer = sm.CreateLayer("main");
        var idle = layer.CreateState("Bee_Cloud", 0, true);
        layer.InitialState = (idle);
        Rig.SpineInstance.SetStateMachine(sm, Rig.Entity);
    }

    float timer = 0;
    float lightningTimer = 0;

    public override void Update()
    {
        base.Update();
        timer += Time.DeltaTime;
        lightningTimer += Time.DeltaTime;

        if (Network.IsServer)
        {
            // target acquisition
            if (!target.Value.Alive() ||
                target.Value.GetComponent<MyPlayer>().IsDead)
            {
                foreach (MyPlayer p in Scene.Components<MyPlayer>())
                {
                    if (p.PlayerRole != PlayerRole.Spectator &&
                        p.PlayerRole != PlayerRole &&
                        !p.IsDead &&
                        Vector2.Distance(p.Entity.Position, this.Entity.Position) <= 6)
                    {
                        target.Set(p.Entity);
                    }
                }
            }

            if (target.Value.Alive() &&
                !target.Value.GetComponent<MyPlayer>().IsDead)
            {
                Entity.Position = BBUtil.MoveTowards(Entity.Position, target.Value.Position, 0.125f);
            }

            // Hit reg
            foreach (MyPlayer player in Scene.Components<MyPlayer>())
            {
                if (Vector2.Distance(Entity.Position, player.Position) <= 1.8f)
                {
                    if (player.Alive() && !Triggered &&
                    !player.IsDead &&
                    player.PlayerRole != PlayerRole &&
                    !playersHit.Contains(player))
                    {
                        TriggerTrap(player);
                        playersHit.Add(player);
                    }
                }
            }

        }

        if (lightningTimer >= 2f)
        {          
            lightningTimer = 0;
            if (Network.IsServer)
            {
                playersHit.Clear();
            }
        }

        if (timer >= 10 && Network.IsServer)
        {
            Network.Despawn(Entity);
            Entity.Destroy();
        }
    }

    public override void TriggerTrap(MyPlayer player)
    {
        if (player.Alive() && Owner.Alive())
        {
            // add effect, delete trap
            player.CallClient_CAddHitEffect(player, 15, Owner);
        }
    }
}