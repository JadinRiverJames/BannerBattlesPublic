using AO;
using System.Buffers;

public partial class RevolverShot : Component
{
    public float Lifetime;
    public const float MaxLife = 1.5f;
    public bool AlreadyHitSomething;

    public override void Awake()
    {
        GetComponent<Projectile>().OnHit += OnHit;
    }

    public override void Update()
    {
        Lifetime += Time.DeltaTime;
        if (Lifetime > MaxLife)
        {
            this.Entity.Destroy();
        }
    }

    private void OnHit(Entity other, bool predicted)
    {
        if (AlreadyHitSomething) return;
        if (other.GetComponent<ProjectileIgnore>() != null) return;

        MyPlayer player = null;
        var projectile = Entity.GetComponent<Projectile>();

        var collisionChild = other.GetComponent<PlayerCollisionChild>();
        if (collisionChild != null)
        {
            player = collisionChild.Player;
        }

        var potentialPlayer = other.GetComponent<MyPlayer>();
        if (potentialPlayer != null && player == null && potentialPlayer.Entity != projectile.OwnerEntity)
        {
            player = potentialPlayer;
        }

        if (player != null)
        {
            if (player.Alive() == false) return;
            if (player.IsDead) return;
            if (player.HasEffect<SpectatorEffect>()) return;
            if (!player.IsValidTarget) return;
        }

        if (player != null && player.Entity == projectile.OwnerEntity) return;
        if (other.Name == projectile.OwnerEntity.Name) return;
        if (other.Name == Entity.Name) return;
        if (player != null && player.PlayerRole == projectile.OwnerEntity.GetComponent<MyPlayer>().PlayerRole) return;

        // HIT CONFIRMED
        AlreadyHitSomething = true;

        var fx = References.Instance.BulletHitPrefab.Instantiate();
        fx.Position = Position;
       
        SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/RifleHit.wav"), new() { Positional = true, Position = Entity.Position });

        if (predicted == false && player != null)
        {
            if (Network.IsServer)
            {
                player.CallClient_CAddHitEffect((Player)player, 35, projectile.OwnerEntity.GetComponent<MyPlayer>());
            }
        }

        Entity.Destroy();
    }
}

public partial class SniperShot : Component
{
    public float Lifetime;
    public const float MaxLife = 3f;
    public bool AlreadyHitSomething;

    public override void Awake()
    {
        GetComponent<Projectile>().OnHit += OnHit;
    }

    public override void Update()
    {
        Lifetime += Time.DeltaTime;
        if (Lifetime > MaxLife)
        {
            this.Entity.Destroy();
        }
    }

    private void OnHit(Entity other, bool predicted)
    {
        if (AlreadyHitSomething) return;
        if (other.GetComponent<ProjectileIgnore>() != null) return;

        MyPlayer player = null;
        var collisionChild = other.GetComponent<PlayerCollisionChild>();
        if (collisionChild != null)
        {
            player = collisionChild.Player;
        }

        var potentialPlayer = other.GetComponent<MyPlayer>();
        if (potentialPlayer != null && player == null)
        {
            player = potentialPlayer;
        }

        if (player != null)
        {
            if (player.Alive() == false) return;
            if (player.IsDead) return;
            if (player.HasEffect<SpectatorEffect>()) return;
            if (!player.IsValidTarget) return;
        }

        var projectile = Entity.GetComponent<Projectile>();
        if (player != null && player.Entity == projectile.OwnerEntity) return;
        if (other.Name == projectile.OwnerEntity.Name) return;
        if (other.Name == Entity.Name) return;
        if (player != null && player.PlayerRole == projectile.OwnerEntity.GetComponent<MyPlayer>().PlayerRole) return;

        // HIT CONFIRMED
        AlreadyHitSomething = true;

        var fx = References.Instance.BulletHitPrefab.Instantiate();
        fx.Position = Position;

        SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/RifleHit.wav"), new() { Positional = true, Position = Entity.Position });

        if (predicted == false && player != null)
        {
            if (Network.IsServer)
            {
                player.CallClient_CAddHitEffect((Player)player, 75, projectile.OwnerEntity.GetComponent<MyPlayer>());
            }
        }

        Entity.Destroy();
    }
}

public partial class RocketShot : Component
{
    public float Lifetime;
    public const float MaxLife = 3f;
    public bool AlreadyHitSomething;

    public override void Awake()
    {
        GetComponent<Projectile>().OnHit += OnHit;
    }

    public override void Update()
    {
        Lifetime += Time.DeltaTime;
        if (Lifetime > MaxLife)
        {
            this.Entity.Destroy();
        }
    }

    private void OnHit(Entity other, bool predicted)
    {
        if (AlreadyHitSomething) return;
        if (other.GetComponent<ProjectileIgnore>() != null) return;

        MyPlayer player = null;
        var collisionChild = other.GetComponent<PlayerCollisionChild>();
        if (collisionChild != null)
        {
            player = collisionChild.Player;
        }

        var potentialPlayer = other.GetComponent<MyPlayer>();
        if (potentialPlayer != null && player == null)
        {
            player = potentialPlayer;
        }

        if (player != null)
        {
            if (player.Alive() == false) return;
            if (player.IsDead) return;
            if (player.HasEffect<SpectatorEffect>()) return;
            if (!player.IsValidTarget) return;
        }

        var projectile = Entity.GetComponent<Projectile>();
        if (player != null && player.Entity == projectile.OwnerEntity) return;
        if (other.Name == projectile.OwnerEntity.Name) return;
        if (other.Name == Entity.Name) return;
        if (player != null && player.PlayerRole == projectile.OwnerEntity.GetComponent<MyPlayer>().PlayerRole) return;

        // HIT CONFIRMED
        AlreadyHitSomething = true;

        // spawn crater and shake screen. Hit everything in a radius
        var crater = References.Instance.MushBatCrater.Instantiate();
        crater.Position = Position;
        var target = References.Instance.SmallExplosion.Instantiate();
        target.Position = Position;

        SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/explosion_small.wav"), new() { Positional = true, Position = Entity.Position });

        foreach (MyPlayer p in Scene.Components<MyPlayer>())
        {
            if (Vector2.Distance(p.Position, Position) <= 10)
            {
                if (p.IsLocal)
                {
                    p.ShakeScreen(0.2f, 0.5f);
                }
            }
        }

        if (predicted == false)
        {
            foreach (MyPlayer p in Scene.Components<MyPlayer>())
            {
                if (Vector2.Distance(p.Position, Position) <= 2.85f &&
                    p.IsValidTarget &&
                    p.PlayerRole != projectile.OwnerEntity.GetComponent<MyPlayer>().PlayerRole)
                {
                    if (Network.IsServer)
                    {
                        p.CallClient_CAddHitEffect((Player)p, 75, projectile.OwnerEntity.GetComponent<MyPlayer>());
                    }
                }
            }
        }

        Entity.Destroy();
    }
}

public partial class AssaultRifleShot : Component
{
    public float Lifetime;
    public const float MaxLife = 1.5f;
    public bool AlreadyHitSomething;

    public override void Awake()
    {
        GetComponent<Projectile>().OnHit += OnHit;
    }

    public override void Update()
    {
        Lifetime += Time.DeltaTime;
        if (Lifetime > MaxLife)
        {
            this.Entity.Destroy();
        }
    }

    private void OnHit(Entity other, bool predicted)
    {
        if (AlreadyHitSomething) return;
        if (other.GetComponent<ProjectileIgnore>() != null) return;

        MyPlayer player = null;
        var projectile = Entity.GetComponent<Projectile>();

        var collisionChild = other.GetComponent<PlayerCollisionChild>();
        if (collisionChild != null)
        {
            player = collisionChild.Player;
        }

        var potentialPlayer = other.GetComponent<MyPlayer>();
        if (potentialPlayer != null && player == null && potentialPlayer.Entity != projectile.OwnerEntity)
        {
            player = potentialPlayer;
        }

        if (player != null)
        {
            if (player.Alive() == false) return;
            if (player.IsDead) return;
            if (player.HasEffect<SpectatorEffect>()) return;
            if (!player.IsValidTarget) return;
        }
       
        if (player != null && player.Entity == projectile.OwnerEntity) return;
        if (other.Name == projectile.OwnerEntity.Name) return;
        if (other.Name == Entity.Name) return;
        if (player != null && player.PlayerRole == projectile.OwnerEntity.GetComponent<MyPlayer>().PlayerRole) return;

        // HIT CONFIRMED
        AlreadyHitSomething = true;

        var fx = References.Instance.BulletHitPrefab.Instantiate();
        fx.Position = Position;

        SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/RifleHit.wav"), new() { Positional = true, Position = Entity.Position });

        if (predicted == false && player != null)
        {
            if (Network.IsServer)
            {
                player.CallClient_CAddHitEffect((Player)player, 20, projectile.OwnerEntity.GetComponent<MyPlayer>());
            }
        }

        Entity.Destroy();
    }
}

public partial class RaygunShot : Component
{
    public float Lifetime;
    public const float MaxLife = 1.5f;
    public bool AlreadyHitSomething;

    public override void Awake()
    {
        GetComponent<Projectile>().OnHit += OnHit;
    }

    public override void Update()
    {
        Lifetime += Time.DeltaTime;
        if (Lifetime > MaxLife)
        {
            this.Entity.Destroy();
        }
    }

    private void OnHit(Entity other, bool predicted)
    {
        if (AlreadyHitSomething) return;
        if (other.GetComponent<ProjectileIgnore>() != null) return;

        MyPlayer player = null;
        var projectile = Entity.GetComponent<Projectile>();

        var collisionChild = other.GetComponent<PlayerCollisionChild>();
        if (collisionChild != null)
        {
            player = collisionChild.Player;
        }

        var potentialPlayer = other.GetComponent<MyPlayer>();
        if (potentialPlayer != null && player == null && potentialPlayer.Entity != projectile.OwnerEntity)
        {
            player = potentialPlayer;
        }

        if (player != null)
        {
            if (player.Alive() == false) return;
            if (player.IsDead) return;
            if (player.HasEffect<SpectatorEffect>()) return;
            if (!player.IsValidTarget) return;
        }

        if (player != null && player.Entity == projectile.OwnerEntity) return;
        if (other.Name == projectile.OwnerEntity.Name) return;
        if (other.Name == Entity.Name) return;
        if (player != null && player.PlayerRole == projectile.OwnerEntity.GetComponent<MyPlayer>().PlayerRole) return;

        // HIT CONFIRMED
        AlreadyHitSomething = true;

        var fx = References.Instance.BulletHitPrefab.Instantiate();
        fx.Position = Position;

        SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/RifleHit.wav"), new() { Positional = true, Position = Entity.Position });

        if (predicted == false && player != null)
        {
            if (Network.IsServer)
            {
                player.CallClient_CHitRaygun((Player)player, projectile.OwnerEntity.GetComponent<MyPlayer>());
            }
        }

        Entity.Destroy();
    }
}

public partial class BeehiveShot : Component
{
    public float Lifetime;
    public const float MaxLife = 2f;
    public bool AlreadyHitSomething;

    public Spine_Animator Animator;

    public override void Awake()
    {
        GetComponent<Projectile>().OnHit += OnHit;

        Animator = GetComponent<Spine_Animator>();

        Animator.Awaken();
        var sm = StateMachine.Make();
        var layer = sm.CreateLayer("main");
        var idle = layer.CreateState("Beehive", 0, true);
        layer.InitialState = (idle);
        Animator.SpineInstance.SetStateMachine(sm, Animator.Entity);
    }

    public override void Update()
    {
        Lifetime += Time.DeltaTime;
        if (Lifetime > MaxLife)
        {
            this.Entity.Destroy();
        }
    }

    private void OnHit(Entity other, bool predicted)
    {
        if (AlreadyHitSomething) return;
        if (other.GetComponent<ProjectileIgnore>() != null) return;

        MyPlayer player = null;
        var projectile = Entity.GetComponent<Projectile>();

        var collisionChild = other.GetComponent<PlayerCollisionChild>();
        if (collisionChild != null)
        {
            player = collisionChild.Player;
        }

        var potentialPlayer = other.GetComponent<MyPlayer>();
        if (potentialPlayer != null && player == null && potentialPlayer.Entity != projectile.OwnerEntity)
        {
            player = potentialPlayer;
        }

        if (player != null)
        {
            if (player.Alive() == false) return;
            if (player.IsDead) return;
            if (player.HasEffect<SpectatorEffect>()) return;
            if (!player.IsValidTarget) return;
        }

        if (player != null && player.Entity == projectile.OwnerEntity) return;
        if (other.Name == projectile.OwnerEntity.Name) return;
        if (other.Name == Entity.Name) return;
        if (player != null && player.PlayerRole == projectile.OwnerEntity.GetComponent<MyPlayer>().PlayerRole) return;

        // HIT CONFIRMED
        AlreadyHitSomething = true;

        var fx = References.Instance.BulletHitPrefab.Instantiate();
        fx.Position = Position;

        SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/RifleHit.wav"), new() { Positional = true, Position = Entity.Position });

        if (predicted == false && player != null)
        {
            if (Network.IsServer)
            {
                //player.CallClient_CHitRaygun((Player)player, projectile.OwnerEntity);
                player.CallClient_CAddHitEffect((Player)player, 35, projectile.OwnerEntity.GetComponent<MyPlayer>());               
            }
        }

        if (predicted == false && Network.IsServer)
        {
            var Trap = Network.InstantiateAndSpawn(References.Instance.BeeCloudPrefab, e =>
            {
                e.Position = Entity.Position;
                e.GetComponent<BeeCloud>().PlayerRole = projectile.OwnerEntity.GetComponent<MyPlayer>().PlayerRole;
                e.GetComponent<BeeCloud>().Owner = projectile.OwnerEntity.GetComponent<MyPlayer>();
            });
        }

        Entity.Destroy();
    }
}

public partial class ShotgunShot : Component
{
    public float Lifetime;
    public const float MaxLife = 1.5f;
    public bool AlreadyHitSomething;

    public override void Awake()
    {
        GetComponent<Projectile>().OnHit += OnHit;
    }

    public override void Update()
    {
        Lifetime += Time.DeltaTime;
        if (Lifetime > MaxLife)
        {
            this.Entity.Destroy();
        }
    }

    private void OnHit(Entity other, bool predicted)
    {
        if (AlreadyHitSomething) return;
        if (other.GetComponent<ProjectileIgnore>() != null) return;

        MyPlayer player = null;
        var projectile = Entity.GetComponent<Projectile>();

        var collisionChild = other.GetComponent<PlayerCollisionChild>();
        if (collisionChild != null)
        {
            player = collisionChild.Player;
        }

        var potentialPlayer = other.GetComponent<MyPlayer>();
        if (potentialPlayer != null && player == null && potentialPlayer.Entity != projectile.OwnerEntity)
        {
            player = potentialPlayer;
        }

        if (player != null)
        {
            if (player.Alive() == false) return;
            if (player.IsDead) return;
            if (player.HasEffect<SpectatorEffect>()) return;
            if (!player.IsValidTarget) return;
        }

        if (player != null && player.Entity == projectile.OwnerEntity) return;
        if (other.Name == projectile.OwnerEntity.Name) return;
        if (other.Name == Entity.Name) return;
        if (player != null && player.PlayerRole == projectile.OwnerEntity.GetComponent<MyPlayer>().PlayerRole) return;

        // HIT CONFIRMED
        AlreadyHitSomething = true;

        var fx = References.Instance.BulletHitPrefab.Instantiate();
        fx.Position = Position;

        SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/RifleHit.wav"), new() { Positional = true, Position = Entity.Position });

        if (predicted == false && player != null)
        {
            if (Network.IsServer)
            {
                player.CallClient_CAddHitEffect((Player)player, 15, projectile.OwnerEntity.GetComponent<MyPlayer>());
            }
        }

        Entity.Destroy();
    }
}