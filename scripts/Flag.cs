using AO;
using System;
using System.Collections.Generic;
using System.Diagnostics;

public partial class Flag : Component
{
    public Interactable Interactable;
    [Serialized] public Sprite_Renderer Renderer;
    [Serialized] public PlayerRole Team;
    public Collider Collider;

    public SyncVar<Entity> Carrier = new SyncVar<Entity>();

    public float CollisionCooldown;

    public override void Awake()
    {
        base.Awake();
        Interactable = Entity.GetComponent<Interactable>();
       // Renderer = Entity.GetComponent<Sprite_Renderer>();
        Collider = Entity.GetComponent<Collider>();

        Interactable.CanUseCallback = (Player p) =>
        {
            if (GameManager.Instance.State != GameState.Round) return false;
            if (((MyPlayer)p).PlayerRole == PlayerRole.Spectator) return false;
            if (((MyPlayer)p).PlayerRole != Team) return false;
            if (Entity.Position == (Team == PlayerRole.Red ? References.Instance.RedFlagHome.Position : References.Instance.BlueFlagHome.Position) + new Vector2(0, 0.5f)) return false;
            return !Carrier.Value.Alive();
        };

        Interactable.OnInteract = (Player p) =>
        {
            if (Carrier.Value.Alive()) return;
            Interact(p);
        };

        Collider.OnCollisionEnter += other =>
        {
            if (Network.IsServer)
            {
                var player = other.GetComponent<MyPlayer>();
                if (player.Alive() &&
                GameManager.Instance.State == GameState.Round &&
                CollisionCooldown <= 0 &&
                player.deathFlagPickupCD <= 0)
                {
                    if (player.PlayerRole != Team &&
                    player.PlayerRole != PlayerRole.Spectator &&
                    !Carrier.Value.Alive())
                    {
                        if (CanPickupFlag(player))
                        {
                            Carrier.Set(player.Entity);
                            player.CarriedFlag.Set(this.Entity);
                        }
                    }
                }
            }
        };
    }

    public bool CanPickupFlag(MyPlayer p)
    {
        //if (p.HasActiveEffect) return false;
        if (p.CarriedFlag.Value.Alive()) return false;
        if (p.HasEffect<EffectMushroom>()) return false;
        if (p.HasEffect<EffectMushroomStart>()) return false;
        if (p.HasEffect<EffectMushroomEnd>()) return false;
        if (p.HasEffect<EffectChicken>()) return false;

        return true;
    }

    public override void Update()
    {
        base.Update();
        if (Carrier.Value.Alive())
        {
            if (Network.IsClient)
            {
                Renderer.DepthOffset = 0.25f;
                Player player = Carrier.Value.GetComponent<Player>();
                Entity.Position = Carrier.Value.Position;
                Entity.Position = player.SpineAnimator.GetBonePosition("Hips") + new Vector2(0f, 0.5f);
                Entity.Rotation = player.SpineAnimator.GetBoneRotation("Hips") * (player.Entity.LocalScaleX < 0 ? -1 : 1);
            }
            else if (Network.IsServer)
            {
                Entity.Position = Carrier.Value.Position;
            }
        }
        else if (Carrier.Value == null || !Carrier.Value.Alive()) 
        {
            Renderer.DepthOffset = -1f;
            Entity.Rotation = 0;
        }

        if (CollisionCooldown > 0)
        {
            CollisionCooldown -= Time.DeltaTime;
        }

        if (Network.LocalPlayer != null)
        {
            foreach (var p in Scene.Components<MyPlayer>())
            {
                if (p.IsLocal && GameManager.Instance.State == GameState.Round)
                {
                    // same team. Only draw if it's not in it's spawn
                    if (Team == p.PlayerRole)
                    {
                        if (Entity.Position != (Team == PlayerRole.Red ? References.Instance.RedFlagHome.Position : References.Instance.BlueFlagHome.Position) + new Vector2(0, 0.5f))
                        {
                            p.DrawArrowToPosition(Entity.Position, Team == PlayerRole.Red);
                        }
                    }
                    else
                    {
                        // opposite team. Draw at all times if you're not holding it maybe?
                        if (Carrier.Value.Alive() && Carrier.Value == p.Entity)
                        {
                            // don't draw it
                        }
                        else
                        {
                            p.DrawArrowToPosition(Entity.Position, p.PlayerRole == PlayerRole.Red ? false : true);
                        }
                    }
                }
            }
        }
    }

    public void Interact(Player player)
    {
        MyPlayer p = (MyPlayer)player;
        if (Network.IsServer)
        {
            if (p.PlayerRole == Team)
            {
                Reset();
            }
        }
        else
        {
            p.SetFlash(References.Instance.winGreen);
        }

    }

    public void Drop()
    {
        // server only
        if (Carrier.Value.Alive())
        {
            Carrier.Value.GetComponent<MyPlayer>().CarriedFlag.Set(null);
        }
        Carrier.Set(null);
        CollisionCooldown = 1.5f;
    }

    public void Pickup(MyPlayer player)
    {
        // server only
        Carrier.Set(player.Entity);
    }

    public void Reset()
    {
        if (Carrier.Value.Alive())
        {
            Carrier.Value.GetComponent<MyPlayer>().CarriedFlag.Set(null);
        }
        Carrier.Set(null);
        CollisionCooldown = 1.5f;
        CallClient_CReset();
    }

    [ClientRpc]
    public void CReset()
    {
        switch (Team)
        {
            case PlayerRole.Red:
                Entity.Position = References.Instance.RedFlagHome.Position + new Vector2(0, 0.5f);
                Entity.Rotation = 0f;
                break;

            case PlayerRole.Blue:
                Entity.Position = References.Instance.BlueFlagHome.Position + new Vector2(0, 0.5f);
                Entity.Rotation = 0f;
                break;
        }
        SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/return_flag.wav"), new() { Volume = 0.5f});
        
    }

}

public partial class FlagPedestal : Component
{
    [Serialized] public PlayerRole Team;
    public Collider Collider;

    public override void Awake()
    {
        base.Awake();     
        Collider = GetComponent<Collider>();

        Collider.OnCollisionEnter += other =>
        {
            if (Network.IsServer)
            {
                var player = other.GetComponent<MyPlayer>();
                if (player.Alive() &&
                GameManager.Instance.State == GameState.Round)
                {
                    if (player.PlayerRole == Team &&
                    player.CarriedFlag.Value.Alive())
                    {
                        ScoreFlag(player);
                    }
                }
            }
        };

    }

    public void ScoreFlag(MyPlayer player)
    {
        // server only
        if (player.CarriedFlag.Value.Alive())
        {
            // cache it
            Flag flag = player.CarriedFlag.Value.GetComponent<Flag>();
            flag.Reset();
            switch (player.PlayerRole)
            {
                case PlayerRole.Red:
                    GameManager.Instance.RedScore.Set(GameManager.Instance.RedScore + 1);
                    break;

                case PlayerRole.Blue:
                    GameManager.Instance.BlueScore.Set(GameManager.Instance.BlueScore + 1);
                    break;
            }
            CallClient_Score(player);
        }
    }

    [ClientRpc]
    public void Score(MyPlayer player)
    {
        if (Network.LocalPlayer.Alive())
        {
            if (((MyPlayer)Network.LocalPlayer).PlayerRole == player.PlayerRole)
            {
                ((MyPlayer)Network.LocalPlayer).SetFlash(References.Instance.winGreen);
            }
            else
            {
                ((MyPlayer)Network.LocalPlayer).SetFlash(References.Instance.loseRed);
            }
        }
        Notifications.Show(player.Name + " has scored for the " + (player.PlayerRole == PlayerRole.Red ? "Red" : "Blue") + " team!");
        if (Network.IsClient)
        {
            var smoke = Assets.GetAsset<Prefab>("SmokePoof.prefab").Instantiate();
            smoke.Scale = new Vector2(3, 3);
            smoke.Position = Entity.Position + new Vector2(0, 0.5f);
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/score_flag.wav"), new() { });
        }
        player.FlagsScored++;
    }

}