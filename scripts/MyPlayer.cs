using AO;
using System;

public partial class MyPlayer : Player
{
    public static Texture HealthBarBack_BlueTeam = Assets.KeepLoaded<Texture>("UI/Health_Bar/health_bar_blue/healthbar_back.png", synchronous: false);
    public static Texture HealthBarBack_RedTeam = Assets.KeepLoaded<Texture>("UI/Health_Bar/health_bar_red/healthbar_back.png", synchronous: false);
    public static Texture HealthBarFill_BlueTeam = Assets.KeepLoaded<Texture>("UI/Health_Bar/health_bar_blue/healthbar_fill.png", synchronous: false);
    public static Texture HealthBarFill_RedTeam = Assets.KeepLoaded<Texture>("UI/Health_Bar/health_bar_red/healthbar_fill.png", synchronous: false);
    public static Texture Pip_RedTeam = Assets.KeepLoaded<Texture>("UI/Health_Bar/health_bar_red/healthbar_pip.png", synchronous: false);
    public static Texture Pip_BlueTeam = Assets.KeepLoaded<Texture>("UI/Health_Bar/health_bar_blue/healthbar_pip.png", synchronous: false);

    public const float LightOuterRadius = 30;
    public const float LightInnerRadius = 21;

    public bool Music = true;

    public bool IsDead => HasEffect<SpectatorEffect>();

    public SyncVar<Entity> CarriedFlag = new();
    public SyncVar<bool> Mobile = new();

    private string _currentItemID = new("");
    public string CurrentItemInHand
    {
        get => _currentItemID;
        set
        {
            if (Network.IsClient)
            {
                _currentItemID = value;
            }
        }
    }
    string oldItemInHand = "";

    public bool HasEXPBuff;

    public bool GotMobileTutorial = false;

    public static readonly int DefaultMaxHealth = 100;
    private SyncVar<int> _currentHealth = new(DefaultMaxHealth);
    public int CurrentHealth
    {
        get => _currentHealth.Value;
        set
        {
            if (Network.IsServer)
            {
                _currentHealth.Set(value);
            }
        }
    }

    public int Wins
    {
        get
        {
            if (Network.IsClient) return 0;
            return Save.GetInt(this, "wins", 0);
        }

        set
        {
            if (Network.IsServer)
            {
                Save.SetInt(this, "wins", value);
                Save.OrderedSet("wins", $"{this.UserId}", value);
            }
        }
    }

    public double Flags
    {
        get
        {
            if (Network.IsClient) return 0;
            return Save.GetDouble(this, "flags", 0);
        }

        set
        {
            if (Network.IsServer)
            {
                Save.SetDouble(this, "flags", value);
                Save.OrderedSet("flags", $"{this.UserId}", value);
            }
        }
    }

    public SyncVar<float> _exp = new();
    public double Exp
    {
        get
        {
            return (double)_exp.Value;
        }

        set
        {
            if (Network.IsServer)
            {
                _exp.Set((float)value);
                Save.SetDouble(this, "exp", value);
                Save.OrderedSet("exp", $"{this.UserId}", value);
            }
        }
    }

    public SyncVar<int> _level = new();
    public int Level
    {
        get
        {
           return _level.Value;
        }

        set
        {
            if (Network.IsServer)
            {
                _level.Set(value);
                Save.SetInt(this, "level", value);
                Save.OrderedSet("level", $"{this.UserId}", value);
            }
        }
    }

    private SyncVar<int> _playerRole = new((int)PlayerRole.Spectator);
    public PlayerRole PlayerRole
    {
        get => (PlayerRole)_playerRole.Value;
        set => _playerRole.Set((int)value);
    }

    private SyncVar<int> _playerRoleAtEnd = new((int)PlayerRole.Spectator);
    public PlayerRole PlayerRoleAtEndOfRound
    {
        get => (PlayerRole)_playerRoleAtEnd.Value;
        set => _playerRoleAtEnd.Set((int)value);
    }


    public SyncVar<float> CurrentZoomLevel = new(1.0f);

    public SyncVar<bool> ShadowsEnabled = new(true);

    public SyncVar<int> KillStreak = new(0);
    public SyncVar<int> KillStreakIndex = new(-1);

    public CameraControl CameraControl;

    public bool FocusingUI = false;
    public bool FocusingUIVignette = false;
    public float CurrentFocusUI = 1f;
    public float CurrentFocusUIVelocity = 0f;
    public float CurrentFocusUIVignette = 0f;
    public float CurrentFocusUIVignetteVelocity = 0f;
    public float FlashAlpha = 0f;
    public float FlashAlphavel = 0f;
    public Vector4 FlashColor = new Vector4(1f, 0f, 0f, 1f);

    public float CurrentCamSlider;
    public float CurrentCamVelocity = 0f;

    public SyncVar<float> CheatSpeedMultiplier = new(1);

    public Entity SecondaryCamTarget;

    public List<string> HideHudReasons = new List<string>();
    public SyncVar<Entity> PlayerCorpse = new();

    public Vector3 AmbientColour = new Vector3(35f / 255f, 20f / 255f, 20f / 255f);

    public Vector2 Dash = Vector2.Zero;
    protected float DashRemainingDuration;
    protected const float DashDecayThreshold = 0.1f;

    public Entity LightFollow;
    public Light PlayerLight;

    public float TimeIdleInSeconds = 0;

    public BillboardSign NearSign;

    public Spine_Animator WorldOverrideSkeleton;
    protected Vector2 SkeletonScaleOriginal;

    private SyncVar<float> _scaleMod = new(1f);
    public float ScaleMod
    {
        get => _scaleMod.Value;
        set
        {
            if (Network.IsServer)
            {
                _scaleMod.Set(value);
            }
        }
    }
    public float CScaleMod = 1f;

    public int Kills = 0;
    public int FlagsScored = 0;
    public int CratesOpened = 0;

    public float deathFlagPickupCD = 0;

    public Entity StoreEntity;

    public bool RoadmapOpen;

    public override void Awake()
    {
        if (IsLocal)
        {
            CameraControl = CameraControl.Create(1);
            CameraControl.Zoom = CurrentZoomLevel.Value;
            CameraControl.AmbientColour = AmbientColour;

            var lightEntity = Entity.FindByName("LightPlayer");
            PlayerLight = lightEntity.GetComponent<Light>();            
        }

        if (Network.IsClient)
        {
            var overrideSkeletonEntity = Entity.Create();
            overrideSkeletonEntity.SetParent(Entity, false);
            SkeletonScaleOriginal = new Vector2(0.1f, 0.1f);
            WorldOverrideSkeleton = overrideSkeletonEntity.AddComponent<Spine_Animator>();
            WorldOverrideSkeleton.Entity.LocalScale = SkeletonScaleOriginal;
            WorldOverrideSkeleton.Entity.LocalEnabled = false;
        }

        CurrentZoomLevel.OnSync += (old, value) =>
        {
        };

        _playerRole.OnSync += (old, value) =>
        {
            RemoveEffect<SpectatorEffect>(false);
            if (PlayerRole == PlayerRole.Spectator)
            {
                AddEffect<SpectatorEffect>();
            }
        };

        ShadowsEnabled.OnSync += (old, value) =>
        {
            if (IsLocal == false) return;

            var lightEntity = Entity.FindByName("LightPlayer");
            lightEntity.LocalEnabled = value;
        };

        // movement agent:
        Agent.CustomVelocityCallback = (agent, currentVelocity, input, dt) =>
        {
            float speed = 300;

            MyPlayer player = agent.Entity.GetComponent<MyPlayer>();

            if (CarriedFlag.Value.Alive())
            {
                speed *= 0.75f;
            }

            if (player.HasEffect<EffectSpeedPotion>() || player.HasEffect<EffectFoamFinger>() || player.HasEffect<EffectFoamFingerBuff>())
            {
                speed *= 1.5f;
            }

            Vector2 velocity = DefaultPlayerVelocityCalculation(currentVelocity, input, dt, speed);

            velocity += Dash * dt;

            if (Network.IsServer)
            {
                if (IsDead == false && velocity == Vector2.Zero)
                {
                    var timeBefore = TimeIdleInSeconds;
                    TimeIdleInSeconds += Time.DeltaTime;
                    if ((int)timeBefore == 239 && (int)TimeIdleInSeconds == 240)
                    {
                        CallClient_ShowNotificationLocal("You will be kicked due to inactivity in 1 minute unless you move.");
                    }
                }
                else
                {
                    TimeIdleInSeconds = 0;
                }
            }

            currentVelocity += input * dt * speed;
            return currentVelocity;
        };

        // Base player spine
        {
            StateMachineVariable mIKBool = null;
            StateMachineVariable movingBool = null;

            var gameLayer = SpineAnimator.SpineInstance.StateMachine.CreateLayer("game_layer", 10);
            var empty = gameLayer.CreateState("__CLEAR_TRACK__", 0, true);

            var gameLayer2 = SpineAnimator.SpineInstance.StateMachine.CreateLayer("game_layer2", 11);
            var empty2 = gameLayer2.CreateState("__CLEAR_TRACK__", 0, true);

            var aoLayer = SpineAnimator.SpineInstance.StateMachine.TryGetLayerByName("main");
            var aoIdleState = aoLayer.TryGetStateByName("Idle");
            var aoRunState = aoLayer.TryGetStateByName("Run_Fast");

            mIKBool = SpineAnimator.SpineInstance.StateMachine.CreateVariable("mIK", StateMachineVariableKind.BOOLEAN);
            movingBool = SpineAnimator.SpineInstance.StateMachine.TryGetVariableByName("moving");
            var gameIdleMIKState = gameLayer.CreateState("008BED/Idle_mIK", 0, true);
            var gameRunMIKState = gameLayer.CreateState("008BED/Run_Fast_mIK", 0, true);

            // mIK
            gameLayer.CreateTransition(empty, gameIdleMIKState, false).CreateBoolCondition(mIKBool, true);
            gameLayer.CreateTransition(empty, gameRunMIKState, false).CreateBoolCondition(mIKBool, true);
            gameLayer.CreateTransition(gameIdleMIKState, gameRunMIKState, false).CreateBoolCondition(movingBool, true);
            gameLayer.CreateTransition(gameRunMIKState, gameIdleMIKState, false).CreateBoolCondition(movingBool, false);
            gameLayer.CreateTransition(gameIdleMIKState, empty, false).CreateBoolCondition(mIKBool, false);
            gameLayer.CreateTransition(gameRunMIKState, empty, false).CreateBoolCondition(mIKBool, false);


            var attackMik = gameLayer.CreateState("008BED/attack_mIK_AL", 0, false);
            var meleeTrigger = SpineAnimator.SpineInstance.StateMachine.CreateVariable("melee", StateMachineVariableKind.TRIGGER);
            gameLayer.CreateGlobalTransition(attackMik).CreateTriggerCondition(meleeTrigger);
            gameLayer.CreateTransition(attackMik, empty, true);

            var doubleAttackMik = gameLayer.CreateState("008BED/double_attack_mIK_AL", 0, false);
            var doubleMeleeTrigger = SpineAnimator.SpineInstance.StateMachine.CreateVariable("double_melee", StateMachineVariableKind.TRIGGER);
            gameLayer.CreateGlobalTransition(doubleAttackMik).CreateTriggerCondition(doubleMeleeTrigger);
            gameLayer.CreateTransition(doubleAttackMik, empty, true);

            var getHit = gameLayer.CreateState("008BED/get_hit", 0, false);
            var hitTrigger = SpineAnimator.SpineInstance.StateMachine.CreateVariable("hit", StateMachineVariableKind.TRIGGER);
            gameLayer.CreateGlobalTransition(getHit).CreateTriggerCondition(hitTrigger);
            gameLayer.CreateTransition(getHit, empty, true);

            var teleportLand = gameLayer.CreateState("Teleport_Appear", 0, false);
            var teleportLandTrigger = SpineAnimator.SpineInstance.StateMachine.CreateVariable("teleport_land", StateMachineVariableKind.TRIGGER);
            gameLayer.CreateGlobalTransition(teleportLand).CreateTriggerCondition(teleportLandTrigger);
            gameLayer.CreateTransition(teleportLand, empty, true);

            var hitFlying = gameLayer.CreateState("CTF/hit_fly", 0, false);
            var hitFlyingTrigger = SpineAnimator.SpineInstance.StateMachine.CreateVariable("hit_fly", StateMachineVariableKind.TRIGGER);
            gameLayer.CreateGlobalTransition(hitFlying).CreateTriggerCondition(hitFlyingTrigger);
            gameLayer.CreateTransition(hitFlying, teleportLand, true);

            var grow = gameLayer.CreateState("Grow_Big", 0, false);
            var growTrigger = SpineAnimator.SpineInstance.StateMachine.CreateVariable("grow", StateMachineVariableKind.TRIGGER);
            gameLayer.CreateGlobalTransition(grow).CreateTriggerCondition(growTrigger);
            gameLayer.CreateTransition(grow, empty, true);

            var shrink = gameLayer.CreateState("CTF/Shrink", 0, false);
            var shrinkTrigger = SpineAnimator.SpineInstance.StateMachine.CreateVariable("shrink", StateMachineVariableKind.TRIGGER);
            gameLayer.CreateGlobalTransition(shrink).CreateTriggerCondition(shrinkTrigger);
            gameLayer.CreateTransition(shrink, empty, true);

            var smash = gameLayer.CreateState("CTF/attack_mIK_AL2", 0, false);
            var smashTrigger = SpineAnimator.SpineInstance.StateMachine.CreateVariable("smash", StateMachineVariableKind.TRIGGER);
            gameLayer.CreateGlobalTransition(smash).CreateTriggerCondition(smashTrigger);
            gameLayer.CreateTransition(smash, empty, true);

            var remote = gameLayer.CreateState("CTF/UseRemote", 0, false);
            var remoteTrigger = SpineAnimator.SpineInstance.StateMachine.CreateVariable("remote", StateMachineVariableKind.TRIGGER);
            gameLayer.CreateGlobalTransition(remote).CreateTriggerCondition(remoteTrigger);
            gameLayer.CreateTransition(remote, empty, true);

            var punchMik = gameLayer.CreateState("CTF/punch_mIK", 0, false);
            var punchTrigger = SpineAnimator.SpineInstance.StateMachine.CreateVariable("punch_mIK", StateMachineVariableKind.TRIGGER);
            gameLayer.CreateGlobalTransition(punchMik).CreateTriggerCondition(punchTrigger);
            gameLayer.CreateTransition(punchMik, empty, true);

            var shootGun = gameLayer2.CreateState("CTF/shoot_gun_AL", 0, false);
            var shootGunTrigger = SpineAnimator.SpineInstance.StateMachine.CreateVariable("shoot_gun", StateMachineVariableKind.TRIGGER);
            gameLayer2.CreateGlobalTransition(shootGun).CreateTriggerCondition(shootGunTrigger);
            gameLayer2.CreateTransition(shootGun, empty2, true);

            gameLayer.InitialState = (empty);
            gameLayer2.InitialState = (empty);
        }      

        var collisionEntity = Assets.GetAsset<Prefab>("PlayerCollision.prefab").Instantiate();
        collisionEntity.GetComponent<PlayerCollisionChild>().Player = this;
        collisionEntity.LocalScale = new Vector2(1.1f, 1.1f);
        collisionEntity.SetParent(Entity, false);

        if (IsLocal)
        {
            LightFollow = Entity.Create();
            LightFollow.SetParent(Entity, false);
            LightFollow.LocalPosition = new Vector2(0, 0.75f);
            var light = Entity.FindByName("LightPlayer");
            light.GetComponent<PlayerFollower>().Following = LightFollow;
        }

        if (Network.IsServer)
        {
            LoadPlayerData();
        }
    }

    public void LoadPlayerData()
    {
        Level = Save.GetInt(this, "level");
        Exp = Save.GetDouble(this, "exp");
    }

    public void SetWorldOverrideSkeleton(string id)
    {
        if (Network.IsServer) { return; }

        if (WorldOverrideSkeleton.Alive())
        {
            WorldOverrideSkeleton.Entity.Destroy();
        }
        WorldOverrideSkeleton = null;

        var woStateMachine = StateMachine.Make(); ;
        var woLayer = woStateMachine.CreateLayer("woLayer", 0);

        var woEntity = Entity.Create();
        woEntity.SetParent(Entity, false);
        WorldOverrideSkeleton = woEntity.AddComponent<Spine_Animator>();
        WorldOverrideSkeleton.Awaken();
        StateMachineVariable movingBool = null;

        switch (id)
        {
            case "Chicken":
                WorldOverrideSkeleton.SpineInstance.SetSkeleton(Assets.GetAsset<SpineSkeletonAsset>("animations/chicken/FUSE105_chicken.spine"));
                WorldOverrideSkeleton.MaskInShadow = true;

                movingBool = woStateMachine.CreateVariable("moving", StateMachineVariableKind.BOOLEAN);
                var idleState = woLayer.CreateState("FUSE105/idle", 0, true);
                var runState = woLayer.CreateState("FUSE105/run", 0, true);
                woLayer.CreateTransition(idleState, runState, false).CreateBoolCondition(movingBool, true);
                woLayer.CreateTransition(runState, idleState, false).CreateBoolCondition(movingBool, false);
                woLayer.InitialState = (idleState);

                WorldOverrideSkeleton.SpineInstance.SetStateMachine(woStateMachine, woEntity);
                WorldOverrideSkeleton.SpineInstance.Scale = new Vector2(2, 2);
                WorldOverrideSkeleton.LocalEnabled = true;
                break;

            default:
                Log.Warn("Invalid ID given to Override Skeleton");
                return;

        }
        AddInvisibilityReason("OverrideSkeleton");
    }

    public void RemoveWorldOverrideSkeleton()
    {
        if (Network.IsServer) { return; }

        RemoveInvisibilityReason("OverrideSkeleton");
        WorldOverrideSkeleton.Entity.LocalEnabled = false;
        SpineAnimator.SpineInstance.SetStateMachine(SpineAnimator.SpineInstance.StateMachine, null);
    }

    public Vector2 GetCameraViewSize()
    {
        float height = 2 * CameraControl.Zoom * 5;
        float aspect = UI.ScreenRect.Width / UI.ScreenRect.Height;
        float width = height * aspect;
        return new Vector2(width, height);
    }


    bool start = false;
    public override void Update()
    {
        if (Util.OneTime(start == false, ref start))
        {
            if (Network.IsServer)
            {
                if (GameManager.Instance.State == GameState.WaitingForPlayers)
                {
                    PlayerRole = PlayerRole.Red;
                }

                if ((GameManager.Instance.State == GameState.Round || GameManager.Instance.State == GameState.CountingDown))
                {
                    GameManager.Instance.AssignPlayerToTeam(this);
                }              
            }           

            if (Network.IsClient && IsLocal)
            {
                CallServer_SetIsMobile(Game.IsMobile);
            }

            CarriedFlag.OnSync += (old, value) =>
            {
                if (value.Alive())
                {
                    DequipAllItems(typeof(EffectMushroom));
                    SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/pickup_flag2.wav"), new() { Positional = true, Position = Entity.Position });
                }
                else if (old.Alive())
                {
                    SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/drop_flag.wav"), new() { Positional = true, Position = Entity.Position, Volume = 0.65f });
                }
            };

        }


        DrawAbilities();

        // Player light
        if (IsLocal)
        {
            var currentCamera = CameraControl.GetCurrent();
            if (currentCamera != CameraControl)
            {
                CameraControl.Zoom = AOMath.Lerp(CameraControl.Zoom, currentCamera.Zoom, 10 * Time.DeltaTime);
            }
            else
            {
                CameraControl.Zoom = AOMath.Lerp(CameraControl.Zoom, CurrentZoomLevel, 10 * Time.DeltaTime);
            }

            var rc = GetEffect<RCCarEffect>();
            if (rc.Alive() && rc.Car.Alive())
            {
                PlayerLight.GetComponent<PlayerFollower>().Following = rc.Car.Entity;
                PlayerLight.Color = new Vector4(1, 1, 1, 1);
                PlayerLight.Radi = Vector2.Lerp(PlayerLight.Radi, new Vector2(LightInnerRadius, LightOuterRadius), 10 * Time.DeltaTime);
                PlayerLight.GetComponent<LOS_Caster>().Radi = Vector2.Lerp(PlayerLight.Radi, new Vector2(LightInnerRadius, LightOuterRadius), 10 * Time.DeltaTime);
                PlayerLight.Entity.Position = rc.Car.Position;
                rc.Camera.Position = rc.Car.Position;
            }
            else
            {
                PlayerLight.GetComponent<PlayerFollower>().Following = LightFollow;

                PlayerLight.Color = new Vector4(1, 1, 1, 1);

                PlayerLight.Radi = Vector2.Lerp(PlayerLight.Radi, new Vector2(LightInnerRadius, LightOuterRadius), 10 * Time.DeltaTime);
                PlayerLight.GetComponent<LOS_Caster>().Radi = Vector2.Lerp(PlayerLight.Radi, new Vector2(LightInnerRadius, LightOuterRadius), 10 * Time.DeltaTime);

                if (HasEffect<WatchingCutsceneEffect>())
                {
                    PlayerLight.LocalEnabled = false;
                }
                else
                {
                    PlayerLight.LocalEnabled = true;
                }

            }
           

            if (HideHudReasons.Count == 0 && GameManager.Instance.State == GameState.Round)
            {
               
            }
        }

        /*
        // Searching anim
        if (IsLocal)
        {
            using var _1 = UI.PUSH_CONTEXT(UI.Context.WORLD);
            using var _2 = UI.PUSH_LAYER(GameManager.SearchResultLayer);

            var ts = GetTextSettings(0.25f);
            for (int i = ActiveSearchResults.Count - 1; i >= 0; i -= 1)
            {
                var result = ActiveSearchResults[i];
                result.T += Time.DeltaTime * 0.5f;
                if (result.T >= 1)
                {
                    ActiveSearchResults.UnorderedRemoveAt(i);
                    continue;
                }
                var pos = result.Position;
                pos.Y += AOMath.Lerp(0, 0.5f, Ease.OutQuart(result.T));
                var rect = new Rect(pos, pos);
                var color01 = Ease.FadeInAndOut(0.1f, 1, result.T);
                ts.Color = Vector4.Lerp(new Vector4(0, 0, 0, 0), result.Color, color01);
                UI.TextAsync(rect, result.Line, ts);
            }
        }*/

        bool moving = GetComponent<Movement_Agent>().Velocity.Length > 0.03f;

        if (WorldOverrideSkeleton.Alive() && WorldOverrideSkeleton.SpineInstance != null && WorldOverrideSkeleton.SpineInstance.StateMachine != null)
        {
            WorldOverrideSkeleton.SpineInstance.StateMachine.SetBool("moving", moving);
        }

        if (IsLocal)
        {
            if (SecondaryCamTarget.Alive())
            {
                CurrentCamSlider = GameManager.SmoothDamp(CurrentCamSlider, 1f, ref CurrentCamVelocity, 0.4f);
                Vector2 currentCamPos = Vector2.Lerp(CameraControl.Position, SecondaryCamTarget.Position, CurrentCamSlider);
                CameraControl.Position = currentCamPos;
            }
            else
            {
                Vector2 playerPos = this.Entity.Position + new Vector2(0, 0.5f);
                //CameraControl.Position = GameManager.SmoothDamp(CurrentFocusUI,1f,ref CurrentFocusUIVelocity,0.1f);
                CurrentCamSlider = GameManager.SmoothDamp(CurrentCamSlider, 0f, ref CurrentCamVelocity, 0.4f);

                Vector2 currentCamPos = Vector2.Lerp(playerPos, CameraControl.Position, CurrentCamSlider);
                CameraControl.Position = currentCamPos;
            }

            // don't draw this

            if (!IsDead)
            {
                // hotbar
                {
                    using var _1 = UI.PUSH_LAYER(GameManager.HotbarLayer);
                    var shouldDrawHotbar = HideHudReasons.Count == 0;
                    if (shouldDrawHotbar)
                    {
                        var hotbarResult = Inventory.DrawHotbar(DefaultInventory.Id, new Inventory.DrawOptions()
                        {
                            HotbarItemCount = 6,
                            AllowDragDrop = true,
                            ScrollItemSelection = true,
                            KeyboardItemSelection = true,
                            EnableUseFromHotbar = true,
                            EnableSelection = true
                        });

                        if (hotbarResult.DroppedItem != null)
                        {
                            CallServer_PleaseDropItem(hotbarResult.DroppedItem.InventorySlot);
                        }

                        if (hotbarResult.SelectedItem != null)
                        {
                            CurrentItemInHand = hotbarResult.SelectedItem.Definition.Name;
                        }
                        else
                        {
                            CurrentItemInHand = "";
                        }
                    }
                }
            }

            // vignette
            {
                using var _2 = UI.PUSH_LAYER(GameManager.VignetteLayer);

                var fullscreenrect = UI.ScreenRect;
                UI.Image(fullscreenrect, Assets.GetAsset<Texture>("vignetteoverlay5.png"), new Vector4(0f, 0f, 0.3f, 0.8f), default, 0);
                CurrentFocusUI = AOMath.MoveToward(CurrentFocusUI, FocusingUI ? 1f : 0f, Time.DeltaTime * 5);
                CurrentFocusUIVignette = AOMath.MoveToward(CurrentFocusUIVignette, FocusingUIVignette ? 1f : 0f, Time.DeltaTime * 5);

                UI.Image(fullscreenrect, Assets.GetAsset<Texture>("emptysquare.png"), new Vector4(0f, 0f, 0.2f, CurrentFocusUI * 0.95f), default, 0);
                UI.Image(fullscreenrect, Assets.GetAsset<Texture>("vignetteoverlay3.png"), new Vector4(0f, 0f, 0.2f, CurrentFocusUIVignette * 1f), default, 0);
                UI.Image(fullscreenrect, Assets.GetAsset<Texture>("vignetteoverlay3.png"), new Vector4(0f, 0f, 0.2f, CurrentFocusUIVignette * 1f), default, 0);
                UI.Image(fullscreenrect, Assets.GetAsset<Texture>("vignetteoverlay3.png"), new Vector4(0f, 0f, 0.2f, CurrentFocusUIVignette * 1f), default, 0);

                Vector4 _flashCol = FlashColor;
                _flashCol.W = FlashAlpha * 0.8f;
                UI.Image(fullscreenrect, Assets.GetAsset<Texture>("vignetteoverlay5.png"), _flashCol, default, 0);

                FlashAlpha = AOMath.MoveToward(FlashAlpha, 0f, Time.DeltaTime * 1);
            }
        }

        if (CurrentItemInHand != oldItemInHand &&
            !HasEffect<EffectMushroom>() &&
            !HasEffect<EffectMushroomStart>() &&
            !HasEffect<EffectMushroomEnd>() &&
            !HasEffect<EffectAirStrike>() &&
            !HasEffect<EffectNuke>())
        {
            AdjustSkins();
            if (IsLocal)
            {
                CallServer_RemoveAllAimEffects(this);
            }
        }

        DashDecay();
    }

    [ServerRpc]
    public void RemoveAllAimEffects(MyPlayer player)
    {
        CallClient_CRemoveAllAimEffects(player);
    }

    [ClientRpc]
    public void CRemoveAllAimEffects(MyPlayer player)
    {
        foreach (AEffect effect in player.Effects)
        {
            if (effect is AimEffect)
            {
                player.RemoveEffect(effect, true);
                break;
            }
        }
    }

    string currentSkin = "";
    void AdjustSkins()
    {
        if (currentSkin != "")
        {
            SpineAnimator.SpineInstance.DisableSkin(currentSkin);
        }

        switch (CurrentItemInHand)
        {
            case "Assault Rifle":
                currentSkin = "weapons/assault_rifle";
                SpineAnimator.SpineInstance.EnableSkin("weapons/assault_rifle");
                break;

            case "Balloon Sword":
                currentSkin = "weapons/balloon_sword";
                SpineAnimator.SpineInstance.EnableSkin("weapons/balloon_sword");
                break;

            case "Baseball Bat":
                currentSkin = "weapons/baseball_bat";
                SpineAnimator.SpineInstance.EnableSkin("weapons/baseball_bat");
                break;

            case "Beam Saber":
                currentSkin = "weapons/beam_saber";
                SpineAnimator.SpineInstance.EnableSkin("weapons/beam_saber");
                break;

            case "Bee Cannon":
                currentSkin = "weapons/beehive_launcher";
                SpineAnimator.SpineInstance.EnableSkin("weapons/beehive_launcher");
                break;

            case "Chicken Sword":
                currentSkin = "weapons/chicken";
                SpineAnimator.SpineInstance.EnableSkin("weapons/chicken");
                break;

            case "Katana":
                currentSkin = "weapons/katana";
                SpineAnimator.SpineInstance.EnableSkin("weapons/katana");
                break;

            case "Raygun":
                currentSkin = "weapons/ray_gun";
                SpineAnimator.SpineInstance.EnableSkin("weapons/ray_gun");
                break;

            case "Rocket Launcher":
                currentSkin = "weapons/rocket_launcher";
                SpineAnimator.SpineInstance.EnableSkin("weapons/rocket_launcher");
                break;

            case "Shotgun":
                currentSkin = "weapons/shotgun";
                SpineAnimator.SpineInstance.EnableSkin("weapons/shotgun");
                break;

            case "Sniper Rifle":
                currentSkin = "weapons/sniper_rifle";
                SpineAnimator.SpineInstance.EnableSkin("weapons/sniper_rifle");
                break;

            case "Revolver":
                currentSkin = "weapons/revolver";
                SpineAnimator.SpineInstance.EnableSkin("weapons/revolver");
                break;

            default:
                break;
        }

        SpineAnimator.SpineInstance.RefreshSkins();
        oldItemInHand = CurrentItemInHand;
    }

    public override void WriteFrameData(AO.StreamWriter writer)
    {
        Util.Assert(Network.IsClient);
        writer.WriteString(_currentItemID);
    }
    public override void ReadFrameData(AO.StreamReader reader)
    {
        _currentItemID = reader.ReadString();
    }

    float PremiumRechargeTimer = 0;
    public override void LateUpdate()
    {
        base.LateUpdate();

        if (Network.IsServer)
        {        
            if (!PlayerCorpse.Value.Alive() && GameManager.Instance.State == GameState.Round)
            {
                var playerCorpse = References.Instance.PlayerCorpsePrefab.Instantiate<PlayerCorpse>();
                playerCorpse.Entity.Name = $"{Name}_corpse";
                playerCorpse.Entity.Position = new Vector2(1000, 1000);
                playerCorpse.PlayerName = Name;
                playerCorpse.ColorIndex = ColorIndex;

                Network.Spawn(playerCorpse.Entity);
                playerCorpse.ForPlayer.Set(this.Entity);
                GameManager.Instance.AllPlayerCorpses.Add(playerCorpse.Entity);
                playerCorpse.CallClient_SetSkins(SpineAnimator.SpineInstance.GetSkins());

                PlayerCorpse.Set(playerCorpse.Entity);
            }

            PremiumRechargeTimer += Time.DeltaTime;
            if (PremiumRechargeTimer >= 5)
            {
                CallClient_RechargePremiumWeapons();
                PremiumRechargeTimer = 0;
            }

        }

        if (CarriedFlag.Value.Alive())
        {
            DequipAllItems(typeof(EffectMushroom));
        }

        if (!IsDead)
        {
            if (HasEffect<EffectInvisPotion>())
            {
                if (IsLocal)
                {
                    DrawHealthBar();
                }
                else { }
            }
            else DrawHealthBar();
        }

        if (deathFlagPickupCD > 0)
        {
            deathFlagPickupCD -= Time.DeltaTime;
        }

        if (this.IsLocal)
        {
            if (Store.Instance.ItemShopOpen == true &&
                StoreEntity.Alive())
            {
                if (Vector2.Distance(Entity.Position, StoreEntity.Position) >= 4f)
                {
                    Store.Instance.ItemShopOpen = false;
                }
            }

            DrawCurrencies();
            DrawDamageNumber();
            if (InMobileTutorial && !GotMobileTutorial) DrawMobileTutorial();
            //DrawLevelUp();
            if (GameManager.Instance.State == GameState.Round) DrawKillStreak();
            if (RoadmapOpen) DrawRoadmapScroll();
        }

        if (HasEffect<EffectMushroomStart>() || HasEffect<EffectMushroomEnd>())
        {
            SpineAnimator.SpineInstance.Scale = new Vector2(CScaleMod, CScaleMod);
            SpineAnimator.SpineInstance.Speed = 1f / CScaleMod;
            if (IsLocal && CurrentZoomLevel.Value == 1f &&
                !DoesEffectControlZoom())
            {
                CameraControl.Zoom = 1f + ((CScaleMod - 1f) * 0.33f);
            }
        }
        else
        {
            SpineAnimator.SpineInstance.Scale = new Vector2(ScaleMod, ScaleMod);
            SpineAnimator.SpineInstance.Speed = 1f / ScaleMod;
            if (IsLocal && CurrentZoomLevel.Value == 1f &&
                !DoesEffectControlZoom())
            {
                CameraControl.Zoom = 1f + ((ScaleMod - 1f) * 0.33f);
            }
        }
    }

    bool DoesEffectControlZoom()
    {
        if (HasEffect<EffectAirStrike>())
        {
            return true;
        }

        if (HasEffect<EffectMeteorStorm>())
        {
            return true;
        }

        if (HasEffect<EffectWatchNuke>())
        {
            return true;
        }

        return false;
    }

    public void DrawArrowToPosition(Vector2 position, bool red)
    {
        // Copied from Fatsim sell area stuff
        var aspect = UI.SafeRect.Width / UI.SafeRect.Height;
        var worldOffset = position - Entity.Position;
        var targetPlayerScreenPos = Camera.WorldToScreen(position + new Vector2(0, 1f));
        var killerPlayerScreenPos = Camera.WorldToScreen(Entity.Position + new Vector2(0, 0.5f));
        var dir = (targetPlayerScreenPos - killerPlayerScreenPos).Normalized;
        var pos = killerPlayerScreenPos;
        var distance = worldOffset.Length;
        float arrowSize = 40;
        var anim = (float)Math.Pow(Math.Abs(Math.Sin(Math.PI * Time.TimeSinceStartup)), 0.75);
        float distanceThreshold = 5;
        distanceThreshold = ((dir * distanceThreshold) / new Vector2(1, aspect)).Length;
        if (distance >= (distanceThreshold + 0.5f))
        {
            var t = 1 - Ease.T(distance - distanceThreshold, 1);
            var arrowScreenPos = new Rect(pos, pos).Offset(dir.X * 300, dir.Y * 300).Center; // note(josh): using rects to scale by screen size
            arrowScreenPos = Vector2.Lerp(arrowScreenPos, targetPlayerScreenPos, t);
            var rect = new Rect(arrowScreenPos, arrowScreenPos).Grow(arrowSize);
            var rotation = Math.Atan2(dir.Y, dir.X) * (180.0 / Math.PI);
            UI.Image(rect, Assets.GetAsset<Texture>(red ? "RedArrow.png" : "BlueArrow.png"), new Vector4(1, 1, 1, 0.75f), default, (float)rotation);
        }
        else
        {
            var rect = new Rect(targetPlayerScreenPos, targetPlayerScreenPos).Grow(arrowSize);
            rect = rect.Offset(0, anim * 50);
            UI.Image(rect, Assets.GetAsset<Texture>(red ? "RedArrow.png" : "BlueArrow.png"), new Vector4(1, 1, 1, 0.75f), default, 270);
        }
    }

    public UI.TextSettings GetTextSettings(float size, float offset = 0, FontAsset font = null, UI.HorizontalAlignment halign = UI.HorizontalAlignment.Center)
    {
        if (font == null)
        {
            font = UI.Fonts.BarlowBold;
        }
        var ts = new UI.TextSettings()
        {
            Font = font,
            Size = size,
            Color = Vector4.White,
            DropShadowColor = new Vector4(0f, 0f, 0.02f, 0.5f),
            DropShadowOffset = new Vector2(0f, -3f),
            HorizontalAlignment = halign,
            VerticalAlignment = UI.VerticalAlignment.Center,
            WordWrap = false,
            WordWrapOffset = 0,
            Outline = true,
            OutlineThickness = 3,
            Offset = new Vector2(0, offset),
        };
        return ts;
    }

    protected void DashDecay()
    {
        if (DashRemainingDuration > 0) DashRemainingDuration -= Time.DeltaTime;
        Dash = DashRemainingDuration > 0 ? Dash : Vector2.Zero;
    }

    [ClientRpc]
    public void AddDash(Vector2 add, float duration)
    {
        SetFacingDirection(add.X > 0);
        Dash = add;
        DashRemainingDuration = duration;
    }

    public override Vector2 CalculatePlayerVelocity(Vector2 currentVelocity, Vector2 input, float deltaTime)
    {
        var multiplier = 0.7f * CheatSpeedMultiplier;

        if (CarriedFlag.Value.Alive())
        {
            multiplier *= 0.75f;
        }

        if (HasEffect<EffectSpeedPotion>() || HasEffect<EffectFoamFinger>() || HasEffect<EffectFoamFingerBuff>())
        {
            multiplier *= 1.5f;
        }

        Vector2 velocity = DefaultPlayerVelocityCalculation(currentVelocity, input, deltaTime, multiplier);

        velocity += Dash * deltaTime;

        if (Network.IsServer)
        {
            if (IsDead == false && velocity == Vector2.Zero)
            {
                var timeBefore = TimeIdleInSeconds;
                TimeIdleInSeconds += Time.DeltaTime;
                if ((int)timeBefore == 239 && (int)TimeIdleInSeconds == 240)
                {
                    CallClient_ShowNotificationLocal("You will be kicked due to inactivity in 1 minute unless you move.");
                }
            }
            else
            {
                TimeIdleInSeconds = 0;
            }
        }

        return velocity;
    }

    [ClientRpc]
    public void ShakeScreen(float intensity, float duration)
    {
        if (CameraControl != null)
        {
            CameraControl.Shake(intensity, duration);
        }
    }

    public bool TryRemoveItems(Item_Definition defn, int countToRemove)
    {
        var items = DefaultInventory.Items;
        int haveCount = 0;
        for (int i = items.Length - 1; i >= 0; i--)
        {
            var item = items[i];
            if (item == null) continue;
            if (item.Definition == defn)
            {
                haveCount += (int)item.Quantity;
            }
        }

        if (haveCount < countToRemove)
        {
            return false;
        }

        for (int i = items.Length - 1; i >= 0; i--)
        {
            if (countToRemove == 0)
            {
                break;
            }

            var item = items[i];
            if (item == null) continue;
            if (item.Definition == defn)
            {
                if ((int)item.Quantity <= countToRemove)
                {
                    countToRemove -= (int)item.Quantity;
                    Inventory.DestroyItem(item);
                }
                else
                {
                    item.Quantity -= (long)countToRemove;
                    countToRemove = 0;
                    break;
                }
            }
        }

        return true;
    }

    public bool TryRemoveItems(string itemID, int countToRemove)
    {
        var defn = ItemManager.Instance.TryFindItem(itemID);
        if (defn == null) return false;
        return TryRemoveItems(defn, countToRemove);
    }

    [ClientRpc]
    public void SetFlash(Vector4 _flashColor)
    {
        FlashAlpha = 1f;
        FlashColor = _flashColor;
    }

    public void DequipAllItems(Type newquip)
    {
        if (HasEffect<EffectEquipBalloonSword>() && typeof(EffectEquipBalloonSword) != newquip)
        {
            AddEffect<EffectDequipBalloonSword>();
        }
        if (HasEffect<EffectEquipRevolver>() && typeof(EffectEquipRevolver) != newquip)
        {
            AddEffect<EffectDequipRevolver>();
        }
        if (HasEffect<EffectEquipRaygun>() && typeof(EffectEquipRaygun) != newquip)
        {
            AddEffect<EffectDequipRaygun>();
        }
        if (HasEffect<EffectEquipSniper>() && typeof(EffectEquipSniper) != newquip)
        {
            AddEffect<EffectDequipSniper>();
        }
        if (HasEffect<EffectEquipRocketLauncher>() && typeof(EffectEquipRocketLauncher) != newquip)
        {
            AddEffect<EffectDequipRocketLauncher>();
        }
        if (HasEffect<EffectEquipBeeCannon>() && typeof(EffectEquipBeeCannon) != newquip)
        {
            AddEffect<EffectDequipBeeCannon>();
        }
        if (HasEffect<EffectEquipAssaultRifle>() && typeof(EffectEquipAssaultRifle) != newquip)
        {
            AddEffect<EffectDequipAssaultRifle>();
        }
        if (HasEffect<EffectEquipShotgun>() && typeof(EffectEquipShotgun) != newquip)
        {
            AddEffect<EffectDequipShotgun>();
        }
        if (HasEffect<EffectEquipBeamSaber>() && typeof(EffectEquipBeamSaber) != newquip)
        {
            AddEffect<EffectDequipBeamSaber>();
        }
        if (HasEffect<EffectEquipBaseballBat>() && typeof(EffectEquipBaseballBat) != newquip)
        {
            AddEffect<EffectDequipBaseballBat>();
        }
        if (HasEffect<EffectEquipChickenSword>() && typeof(EffectEquipChickenSword) != newquip)
        {
            AddEffect<EffectDequipChickenSword>();
        }
        if (HasEffect<EffectEquipKatana>() && typeof(EffectEquipKatana) != newquip)
        {
            AddEffect<EffectDequipKatana>();
        }
    }

    Ability AssignedMainAbility()
    {

        if (HasEffect<EffectHPDeath>()) return null;

        if (CarriedFlag.Value.Alive())
        {
            return GetAbility<AbilityPunch>();
        }

        if (HasEffect<EffectMushroom>())
        {
            return GetAbility<AbilityMushroomBat>();
        }

        // Deadzone checks
        if (HasEffect<EffectMushroomStart>() ||
            HasEffect<EffectMushroomEnd>() ||
            HasEffect<EffectAirStrike>())
            return null;

        // Item Checks

        if (CurrentItemInHand == "Balloon Sword")
        {
            return GetAbility<AbilityBalloonSword>();
        }

        if (CurrentItemInHand == "Beam Saber")
        {
            return GetAbility<AbilityBeamSaber>();
        }

        if (CurrentItemInHand == "Baseball Bat")
        {
            return GetAbility<AbilityBaseballBat>();
        }

        if (CurrentItemInHand == "Chicken Sword")
        {
            return GetAbility<AbilityChickenSword>();
        }

        if (CurrentItemInHand == "Katana")
        {
            return GetAbility<AbilityKatana>();
        }

        if (CurrentItemInHand == "Mushroom")
        {
            return GetAbility<AbilityMushroom>();
        }

        if (CurrentItemInHand == "Air Strike")
        {
            if (Game.IsMobile)
            {
                return GetAbility<AbilityEquipAirStrike>();
            }
            return GetAbility<AbilityAirStrike>();
        }

        if (CurrentItemInHand == "Meteor Storm")
        {
            if (Game.IsMobile)
            {
                return GetAbility<AbilityEquipMeteorStorm>();
            }
            return GetAbility<AbilityMeteorStorm>();
        }

        if (CurrentItemInHand == "Nuke")
        {
            return GetAbility<AbilityNuke>();
        }

        if (CurrentItemInHand == "Revolver")
        {           
            return GetAbility<AbilityRevolver>();
        }

        if (CurrentItemInHand == "Raygun")
        {
            return GetAbility<AbilityRaygun>();
        }

        if (CurrentItemInHand == "Sniper Rifle")
        {
            if (Game.IsMobile)
            {
                if (HasEffect<EffectEquipSniper>())
                {
                    return GetAbility<AbilitySniper>();
                }
                else return GetAbility<AbilityEquipSniper>();
            }
            return GetAbility<AbilitySniper>();
        }

        if (CurrentItemInHand == "Rocket Launcher")
        {          
            return GetAbility<AbilityRocketLauncher>();
        }

        if (CurrentItemInHand == "Bee Cannon")
        {
            return GetAbility<AbilityBeeCannon>();
        }

        if (CurrentItemInHand == "Assault Rifle")
        {           
            return GetAbility<AbilityAssaultRifle>();
        }

        if (CurrentItemInHand == "Shotgun")
        {
            return GetAbility<AbilityShotgun>();
        }

        if (CurrentItemInHand == "Bear Trap")
        {
            return GetAbility<AbilityBearTrap>();
        }

        if (CurrentItemInHand == "Mr. Cloud")
        {
            return GetAbility<AbilityMrCloud>();
        }

        if (CurrentItemInHand == "Health Potion")
        {
            return GetAbility<AbilityHealthPotion>();
        }

        if (CurrentItemInHand == "RCX")
        {
            return GetAbility<AbilityRC>();
        }

        if (CurrentItemInHand == "Medpack")
        {
            return GetAbility<AbilityMedpack>();
        }

        if (CurrentItemInHand == "Speed Potion")
        {
            return GetAbility<AbilitySpeedPotion>();
        }

        if (CurrentItemInHand == "Stealth Potion")
        {
            return GetAbility<AbilityInvisPotion>();
        }

        if (CurrentItemInHand == "EXP Potion")
        {
            return GetAbility<AbilityEXPPotion>();
        }

        if (CurrentItemInHand == "Foam Finger")
        {
            return GetAbility<AbilityFoamFinger>();
        }

        return GetAbility<AbilityPunch>();
    }

    Ability AssignedSecondaryAbility()
    {
        if (HasEffect<EffectHPDeath>()) return null;

        if (CarriedFlag.Value.Alive())
        {
            return GetAbility<AbilityDropFlag>();
        }

        return null;
    }

    public void DrawAbilities()
    {
        if (IsLocal && HideHudReasons.Count == 0 && GameManager.Instance.State == GameState.Round)
        {
            if (PlayerRole == PlayerRole.Red)
            {
                DrawDefaultAbilityUI(new AbilityDrawOptions()
                {
                    AbilityElementSize = 200,
                    Abilities = new Ability[]{
                        AssignedMainAbility(),
                        AssignedSecondaryAbility(),
                        null,
                        null,
                        null,
                        null,
                    }
                });
            }

            if (PlayerRole == PlayerRole.Blue)
            {
                DrawDefaultAbilityUI(new AbilityDrawOptions()
                {
                    AbilityElementSize = 200,
                    Abilities = new Ability[]{
                        AssignedMainAbility(),
                        AssignedSecondaryAbility(),
                        null,
                        null,
                        null,
                        null,
                    }
                });
            }

            if (PlayerRole == PlayerRole.Spectator)
            {
                DrawDefaultAbilityUI(new AbilityDrawOptions()
                {
                    AbilityElementSize = 200,
                    Abilities = new Ability[]{
                        null,
                        null,
                        null,
                        null,
                        null,
                    }
                });
            }
        }
    }

    public static T TryGetClosestComponent<T>(Vector2 point, float range = float.MaxValue) where T : Component
    {
        T closest = null;
        foreach (var t in Scene.Components<T>())
        {
            var distance = (t.Position - point).Length;
            if (distance < range)
            {
                range = distance;
                closest = t;
            }
        }
        return closest;
    }

    // INVENTORY
    public Item_Instance TryGetItem(string itemId)
    {
        var items = DefaultInventory.Items;
        foreach (Item_Instance item in items)
        {
            if (item != null && item.Definition.Id == itemId)
            {
                return item;
            }
        }
        return null;
    }

    public void ClearInventory()
    {
        var items = DefaultInventory.Items;
        foreach (var item in items)
        {
            if (item != null)
            {
                ReimburseGold(item.Definition.Name);
                Inventory.DestroyItem(item);
            }
        }
    }

    void ReimburseGold(string itemName)
    {
        if (itemName == "Nuke")
        {
            // reimburse player
            if (Network.IsServer)
            {
                Economy.DepositCurrency(this, Store.PremiumCurrency, 250);
            }
        }

        if (itemName == "Stealth Potion")
        {
            // reimburse player
            if (Network.IsServer)
            {
                Economy.DepositCurrency(this, Store.PremiumCurrency, 25);
            }
        }

        if (itemName == "EXP Potion")
        {
            // reimburse player
            if (Network.IsServer)
            {
                Economy.DepositCurrency(this, Store.PremiumCurrency, 35);
            }
        }
    }
    public override void OnDestroy()
    {
        base.OnDestroy();
        ClearInventory();
    }

    public bool AddItemToInventory(string itemId, long count = 1, float durability = 1f)
    {
        if (DefaultInventory == null)
        {
            return false;
        }
        var defn = ItemManager.Instance.TryFindItem(itemId);
        if (defn == null)
        {
            return false;
        }

        var itemsToDrop = new List<Item_Instance>();
        while (count > 0)
        {
            var stackSize = (long)defn.StackSize;
            if (stackSize > count) stackSize = count;
            count -= stackSize;

            var instance = ItemManager.CreateItem(defn, stackSize);

            if (instance.Durability == 1f)
            {
                instance.Durability = durability;
            }

            if (!Inventory.CanMoveItemToInventory(instance, DefaultInventory, out bool willDestroy))
            {
                if (!willDestroy)
                {
                    itemsToDrop.Add(instance);
                }
            }
            else
            {
                Inventory.MoveItemToInventory(instance, DefaultInventory);
            }
        }

        foreach (var item in itemsToDrop)
        {
            ServerDropItems(item);
        }

        return true;
    }

    /// <summary>
    /// A little check for puzzles or anything that needs to check if you have X of a specific item
    /// </summary>
    /// <param name="itemId"></param>
    /// <param name="reqAmount"></param>
    /// <returns></returns>
    public long GetItemAmount(string itemId)
    {
        long total = 0;
        foreach (var item in DefaultInventory.Items)
        {
            if (item != null && item.Definition.Id == itemId)
            {
                total += item.Quantity;
            }
        }
        return total;
    }

    public int InventoryBoxesSpawned;

    public void ServerDropItems(Item_Instance itemToDrop)
    {
        Util.Assert(Network.IsServer);

        ulong rng = RNG.Seed((ulong)Game.FrameNumber);
        var item = Network.InstantiateAndSpawn(References.Instance.ItemDropPrefab, e => { 
            e.Position = Entity.Position + new Vector2(RNG.RangeFloat(ref rng, -0.55f, 0.55f), RNG.RangeFloat(ref rng, -0.55f, 0.55f));
            e.GetComponent<ItemDrop>().CreateItemDrop(itemToDrop.Definition.Id, (int)itemToDrop.Quantity);
            e.GetComponent<ItemDrop>().timer = -0.5f;
            e.GetComponent<ItemDrop>().Durability = itemToDrop.Durability;
        });
    }

    public void ServerResetPlayer(PlayerRole role)
    {
        PlayerRole = role;
        ClearInventory();
        CurrentHealth = 100;

        var playerCorpse = References.Instance.PlayerCorpsePrefab.Instantiate<PlayerCorpse>();
        playerCorpse.Entity.Name = $"{Name}_corpse";
        playerCorpse.Entity.Position = new Vector2(1000, 1000);
        playerCorpse.PlayerName = Name;
        playerCorpse.ColorIndex = ColorIndex;

        Network.Spawn(playerCorpse.Entity);
        playerCorpse.ForPlayer.Set(this.Entity);
        GameManager.Instance.AllPlayerCorpses.Add(playerCorpse.Entity);
        playerCorpse.CallClient_SetSkins(SpineAnimator.SpineInstance.GetSkins());

        PlayerCorpse.Set(playerCorpse.Entity);
        TimeIdleInSeconds = 0;
        KillStreak.Set(0);
        KillStreakIndex.Set(-1);
        oldIndex = 0;
    }

    public Item_Instance HasItem(string itemID, int amount = 1)
    {
        Item_Instance item = null;
        foreach (var i in DefaultInventory.Items)
        {
            if (i == null) continue;
            if (i.Definition.Id == itemID)
            {
                if (i.Quantity >= amount)
                {
                    item = i;
                    break;
                }
            }
        }
        return item;
    }

    [ClientRpc]
    public void ResetPlayer()
    {
        if (!SpineAnimator.SpineInstance.TrySetToPlayerRig("animations/ctf_player/ctf_player.merged_spine_rig#output", this))
        {
            Util.Assert(false, "Failed to set to player rig.");
        }
    }

    [ClientRpc]
    public void ResetAllPlayerRigs()
    {
        foreach (MyPlayer player in Scene.Components<MyPlayer>())
        {
            if (!player.SpineAnimator.SpineInstance.TrySetToPlayerRig("animations/ctf_player/ctf_player.merged_spine_rig#output", player))
            {
                Log.Warn("Failed to set to player rig.");
            }
        }
    }

    [ServerRpc]
    public void ServerCloseIntro()
    {
        var player = Network.GetRemoteCallContextPlayer();
        if (player == null) return;
        if (player != this) return;

        CallClient_SkipIntro();
    }

    [ServerRpc]
    public void ServerCloseEnd()
    {
        var player = Network.GetRemoteCallContextPlayer();
        if (player == null) return;
        if (player != this) return;

        CallClient_SkipEnd();
    }

    [ClientRpc]
    public void SkipIntro()
    {
        RemoveEffect<EffectRoundStartAnimation>(true);
    }

    [ClientRpc]
    public void SkipEnd()
    {
        RemoveEffect<EffectRoundEnd>(true);
    }

    [ClientRpc]
    public void ShowNotificationLocal(string message)
    {
        if (IsLocal)
        {
            Notifications.Show(message);
        }
    }

    [ServerRpc]
    public void UseBalloonSword()
    {
        var player = Network.GetRemoteCallContextPlayer();
        if (GetItemAmount("Balloon_Sword") > 0)
        {
            //TryRemoveItems(TryGetItem("Balloon_Sword").Definition, 1);
            CallClient_CUseBalloonSword(player);
        }
    }

    [ClientRpc]
    public void CUseBalloonSword(Player player)
    {
        MyPlayer p = (MyPlayer)player;
        p.AddEffect<EffectEquipBalloonSword>();
    }

    [ClientRpc]
    public void CChainLightning(Player player, Player caster)
    {
        MyPlayer p = (MyPlayer)player;
        p.AddEffect<EffectRaygunChained>(caster);
    }

    [ClientRpc]
    public void CHitRaygun(Player player, Player caster)
    {
        MyPlayer p = (MyPlayer)player;
        p.AddEffect<EffectHitRaygun>(caster);
    }

    [ClientRpc]
    public void CAddFoamFinger(Player player, Player caster)
    {
        MyPlayer p = (MyPlayer)player;
        p.AddEffect<EffectFoamFingerBuff>(caster);
    }

    [ClientRpc]
    public void CAddHitEffect(Player player, int damage, Player source)
    {
        MyPlayer p = (MyPlayer)player;
        MyPlayer s = (MyPlayer)source;

        if (p.Alive() && p.CurrentHealth <= damage)
        {
            if (Network.IsServer)
            {
                GiveKillCredit(s);
                s.KillStreak.Set(s.KillStreak + 1);
                CheckKillstreakRewards(s);
            }
            if (s.Alive() && s.IsLocal)
            {
                s.SetFlash(new Vector4(0, 1, 0, 1));
                s.ShakeScreen(0.1f, 0.1f);
                GameManager.Instance.SpawnDamageNumber(UI.Fonts.Barlow, s.Position, new Vector4(1, 1, 0, 1), "Killed " + player.Name + "!");
                GameManager.Instance.SpawnDamageNumber(UI.Fonts.Barlow, s.Position, Vector4.White, "Silver x50");
                SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/kill_credit.wav"), new() { });
            }
            if (s.Alive()) 
            { 
                s.Kills++;
            }
        }

        p.AddEffect<EffectHit>(preInit: e =>
        {
            e.Damage = damage;
        });
    }

    [ClientRpc]
    public void CAddFlyingHitEffect(Player player, int damage, Player source)
    {
        MyPlayer p = (MyPlayer)player;
        MyPlayer s = (MyPlayer)source;

        if (p.CurrentHealth <= damage)
        {
            if (Network.IsServer)
            {
                GiveKillCredit(s);
                s.KillStreak.Set(s.KillStreak + 1);
                CheckKillstreakRewards(s);
            }
            if (s.IsLocal)
            {
                s.SetFlash(new Vector4(0, 1, 0, 1));
                s.ShakeScreen(0.1f, 0.1f);
                GameManager.Instance.SpawnDamageNumber(UI.Fonts.Barlow, s.Position, new Vector4(1, 1, 0, 1), "Killed " + player.Name + "!");
                GameManager.Instance.SpawnDamageNumber(UI.Fonts.Barlow, s.Position, Vector4.White, "Silver x50");
                SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/kill_credit.wav"), new() { });
            }
            s.Kills++;
        }

        p.AddEffect<EffectFlyingHit>(source, preInit: e =>
        {
            e.Damage = damage;
        });
    }

    public int oldIndex = 0;
    void CheckKillstreakRewards(MyPlayer p)
    {
        for (int i = 0; i < KillstreakConfig.Killstreaks.Count; i++) {
            for (int j = oldIndex; j <= p.KillStreak; j++)
            {
                if (j == KillstreakConfig.Killstreaks[i].KillsNeeded &&
                    p.KillStreakIndex < i)
                {
                    p.AddItemToInventory(KillstreakConfig.Killstreaks[i].ItemID, 1);
                    p.KillStreakIndex.Set(p.KillStreakIndex + 1);
                }
            }
        }

        oldIndex = p.KillStreak;
    }

    [ClientRpc]
    public void RechargePremiumWeapons()
    {
        var items = DefaultInventory.Items;
        foreach (var item in items)
        {
            if (item != null)
            {
                if ((item.Definition.Id == "Chicken_Sword" ||
                    item.Definition.Id == "Raygun" ||
                    item.Definition.Id == "Bee_Cannon" ||
                    item.Definition.Id == "Baseball_Bat") &&
                    item.Durability < 1)
                {
                    item.Durability += 0.1f;
                    if (item.Durability > 1)
                    {
                        item.Durability = 1;
                    }
                }
            }
        }
    }

    [ClientRpc]
    public void CAddChickenEffect(Player player, Player source)
    {
        MyPlayer p = (MyPlayer)player;
        MyPlayer s = (MyPlayer)source;

        if (p.CurrentHealth <= 35)
        {
            if (Network.IsServer)
            {
                GiveKillCredit(s);
                s.KillStreak.Set(s.KillStreak + 1);
            }
            if (s.IsLocal)
            {
                s.SetFlash(new Vector4(0, 1, 0, 1));
                s.ShakeScreen(0.1f, 0.1f);
                GameManager.Instance.SpawnDamageNumber(UI.Fonts.Barlow, s.Position, new Vector4(1, 1, 0, 1), "Killed " + player.Name + "!");
                GameManager.Instance.SpawnDamageNumber(UI.Fonts.Barlow, s.Position, Vector4.White, "Silver x50");
                SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/kill_credit.wav"), new() { });
            }
            s.Kills++;
        }

        p.AddEffect<EffectChicken>(s);
    }

    public void GiveKillCredit(MyPlayer source)
    {
        if (source.Alive())
        {
            Economy.DepositCurrency(source, Store.MoneyCurrency, 50);
        }
    }

    [ClientRpc]
    public void KillPlayer(Player player)
    {
        MyPlayer p = (MyPlayer)player;
        p.ClearAllEffects();
        p.AddEffect<EffectHPDeath>();
    }

    [ClientRpc]
    public void PlayShopSFX(Player player)
    {
        if (player.IsLocal)
        {
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/PurchaseSFX.wav"), new() { });
        }
    }

    [ClientRpc]
    public void PlayChestShopSFX(string message)
    {
        Notifications.Show(message);
        SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/ChestPurchase.wav"), new() { Volume = 0.5f});  
    }

    [ClientRpc]
    public void PlayLevelUpEffect(MyPlayer player, int newLevel)
    {
        if (player.IsLocal)
        {
            Notifications.Show("You reached level " + newLevel + "!" + "You've earned " + (newLevel * 2).ToString() + " Gold!");
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/ChestPurchase.wav"), new() { Volume = 0.5f });
        }
        if (Network.IsServer)
        {
            Economy.DepositCurrency(player, Store.PremiumCurrency, newLevel * 2);
        }
    }

    [ClientRpc]
    public void GiveLevelUpEffect(MyPlayer player)
    {
        player.AddEffect<EffectLevelUp>();
    }

    [ServerRpc]
    public void SetIsMobile(bool mobile)
    {
        MyPlayer p = (MyPlayer)Network.GetRemoteCallContextPlayer();
        p.Mobile.Set(mobile);
    }

    void DrawCurrencies()
    {
        var topItemBg = Assets.GetAsset<Texture>("UI/topbar_bg.png");

        {
            var leftRect = UI.ScreenRect.LeftRect().Inset(500, 0, 500, 0);

            using var _ = UI.PUSH_ID("Roadmap");
            var buttonRect = leftRect.Offset(Game.IsMobile ? 175 : 75, 75).Grow(0, 40, 0, 40);
            var bs = new UI.ButtonSettings();
            bs.Sprite = Assets.GetAsset<Texture>("ItemIcons/Scroll.png");
            bs.BackgroundColorMultiplier = new Vector4(1f, 1f, 1f, 1f);

            if (UI.BeginButton(buttonRect, "", bs, default).JustPressed)
            {
                RoadmapOpen = !RoadmapOpen;
            }

            UI.EndButton();

            using var _1 = UI.PUSH_ID("MusicToggle");
            var buttonRect1 = leftRect.Offset(Game.IsMobile ? 275 : 175, 75).Grow(0, 40, 0, 40);
            bs.Sprite = Assets.GetAsset<Texture>(Music ? "UI/MusicOn.png" : "UI/MusicOff.png");
            bs.BackgroundColorMultiplier = new Vector4(1f, 1f, 1f, 1f);

            if (UI.BeginButton(buttonRect1, "", bs, default).JustPressed)
            {
                Music = !Music;
                GameManager.Instance.ToggleAmbient(this);
            }

            UI.EndButton();

            var ribbonRect = leftRect.Offset(Game.IsMobile ? 130 : 30, -35);
            var ribbon = Assets.GetAsset<Texture>("UI/ribbon1.png");
            ribbonRect = ribbonRect.CutLeft(200).Grow(50, 0, 50, 0);
            UI.Image(ribbonRect, ribbon);

            var barRect = ribbonRect;
            float EXP01 = (float)this.Exp / (Convert.ToInt64(0.02 * Math.Pow((this.Level + 1), 3) + Math.Pow(3, 2) + 500 * (this.Level + 1) - 300));

            var holdRectBg = barRect.Inset(82, 25, 82, 35).Offset(-10, -18);
            var holdRect = holdRectBg.Inset(2, 2, 2, 2).SubRect(EXP01, 0, 1, 1);
            UI.Image(holdRectBg, null, new Vector4(0.9f, 0.716f, 0.21f, 1));
            UI.Image(holdRect, null, new Vector4(0.1f, 0.1f, 0.1f, 1));
           

            // Level text
            ribbonRect = ribbonRect.Offset(25, -55);
            UI.TextAsync(ribbonRect, "Lv: " + this.Level, new UI.TextSettings()
            {
                Font = UI.Fonts.BarlowBold,
                Size = 32,
                DoAutofit = true,
                AutofitMinSize = 10,
                AutofitMaxSize = 40,
                VerticalAlignment = UI.VerticalAlignment.Top,
                HorizontalAlignment = UI.HorizontalAlignment.Left,
                Color = Vector4.White,
                Outline = true,
                OutlineColor = Vector4.Black
            });

            leftRect = leftRect.Offset(Game.IsMobile ? 130 : 30, -150);

            var mainCurrencyRect = leftRect.CutLeft(200);
            UI.Image(mainCurrencyRect, topItemBg, new UI.NineSlice() { slice = new Vector4(35, 35, 35, 35), sliceScale = 1.0f });
            var currencyIcon = Assets.GetAsset<Texture>("ItemIcons/Silver.png");
            var currencyIconRect = mainCurrencyRect.CutLeft(80).Grow(5).FitAspect(currencyIcon.Aspect);
            UI.Image(currencyIconRect, currencyIcon);
            mainCurrencyRect.CutLeft(10);
            UI.TextAsync(mainCurrencyRect, $"{Economy.GetBalance(this, Store.MoneyCurrency):N0}", new UI.TextSettings()
            {
                Font = UI.Fonts.BarlowBold,
                Size = 40,
                DoAutofit = true,
                AutofitMinSize = 10,
                AutofitMaxSize = 40,
                VerticalAlignment = UI.VerticalAlignment.Center,
                HorizontalAlignment = UI.HorizontalAlignment.Left,
                Color = Vector4.Black
            });


            leftRect = UI.ScreenRect.LeftRect().Inset(500, 0, 500, 0);
            leftRect = leftRect.Offset(Game.IsMobile ? 130 : 30, -250);

            var premiumCurrencyRect = leftRect.CutLeft(200);
            UI.Image(premiumCurrencyRect, topItemBg, new UI.NineSlice() { slice = new Vector4(35, 35, 35, 35), sliceScale = 1.0f });
            var premiumCurrencyIcon = Assets.GetAsset<Texture>("ItemIcons/Gold.png");
            var premiumCurrencyIconRect = premiumCurrencyRect.CutLeft(80).Grow(5).FitAspect(currencyIcon.Aspect);
            UI.Image(premiumCurrencyIconRect, premiumCurrencyIcon);
            premiumCurrencyRect.CutLeft(10);
            UI.TextAsync(premiumCurrencyRect, $"{Economy.GetBalance(this, Store.PremiumCurrency):N0}", new UI.TextSettings()
            {
                Font = UI.Fonts.BarlowBold,
                Size = 40,
                DoAutofit = true,
                AutofitMinSize = 10,
                AutofitMaxSize = 40,
                VerticalAlignment = UI.VerticalAlignment.Center,
                HorizontalAlignment = UI.HorizontalAlignment.Left,
                Color = Vector4.Black
            });
        }
    }
    public void DrawRoadmapScroll()
    {
        var scroll = Assets.GetAsset<Texture>("UI/square.png");

        {
            var centerRect = UI.ScreenRect.CenterRect().Grow(400, 400, 400, 400);
            centerRect = centerRect.Offset(0, 70);

            var mainRect = centerRect;
            UI.Image(mainRect, scroll);

            var ts = new UI.TextSettings()
            {
                Font = UI.Fonts.BarlowBold,
                Size = 40,
                DoAutofit = true,
                WordWrap = true,
                AutofitMinSize = 16,
                AutofitMaxSize = 40,
                VerticalAlignment = UI.VerticalAlignment.Top,
                HorizontalAlignment = UI.HorizontalAlignment.Center,
                Color = new Vector4(189f / 255f, 153f / 255f, 92f / 255f, 1f),
                Outline = true,
            };

            var textRect = mainRect.Inset(200, 70, 125, 70).Offset(0, -60);
            UI.TextAsync(textRect, "Banner Battles Season 1 Sneak Peeks!", ts);
            ts.AutofitMaxSize = 32;

            var imgRect = textRect.CenterRect().Grow(75).Offset(-225, 125);
            UI.Image(imgRect, Assets.GetAsset<Texture>("AbilityIcons/BeeCanon.png"));
            textRect = textRect.CutTop(85).Offset(0, -65);
            UI.TextAsync(textRect, "The Bee Canon!", ts);

            imgRect = imgRect.Offset(435, -40);
            UI.Image(imgRect, Assets.GetAsset<Texture>("AbilityIcons/FoamFinger.png"));
            textRect = textRect.CutTop(85).Offset(0, -65);
            UI.TextAsync(textRect, "The Foam Finger!", ts);

            imgRect = imgRect.Offset(-400, -50);
            UI.Image(imgRect, Assets.GetAsset<Texture>("AbilityIcons/Shotgun.png"));
            textRect = textRect.CutTop(85).Offset(0, -65);
            UI.TextAsync(textRect, "The Shotgun!", ts);

            textRect = textRect.CutTop(85).Offset(0, -75);
            UI.TextAsync(textRect, "Abilities, Killstreaks, and More!", ts);

            ts.AutofitMaxSize = 22;
            textRect = textRect.CutTop(85).Offset(0, -105);
            UI.TextAsync(textRect, "Be sure to check back every week!", ts);

            if (DrawCloseButton())
            {
                RoadmapOpen = false;
            }
        }
    }

    void DrawKillStreak()
    {
        using var _ = UI.PUSH_LAYER(200);

        var reticle = Assets.GetAsset<Texture>("reticle.png");
        var frame = Assets.GetAsset<Texture>("UI/KillstreakReward.png");
        var frameHighlight = Assets.GetAsset<Texture>("UI/KillstreakRewardClaimed.png");

        for (int i = 0; i < 3; i++)
        {
            if (KillstreakConfig.Killstreaks.Count > i + KillStreakIndex)
            {
                var icon = Assets.GetAsset<Texture>(KillstreakConfig.Killstreaks[i + (KillStreakIndex > -1 ? KillStreakIndex : 0)].IconPath);

                var frame1Rect = UI.ScreenRect.RightCenterRect().Grow(60, 120, 60, 120).Offset(-120, 300 + (-125 * (3 - i))).FitAspect(frame.Aspect);
                var icon1Rect = frame1Rect;
                icon1Rect = icon1Rect.CutRight(120).Inset(8).FitAspect(icon.Aspect);

                UI.Image(frame1Rect, KillStreak.Value >= KillstreakConfig.Killstreaks[i + (KillStreakIndex > -1 ? KillStreakIndex : 0)].KillsNeeded ? frameHighlight : frame);
                UI.Image(icon1Rect, icon);

                var ts = new UI.TextSettings()
                {
                    Font = UI.Fonts.BarlowBold,
                    Size = 24,
                    DoAutofit = true,
                    AutofitMinSize = 16,
                    AutofitMaxSize = 36,
                    VerticalAlignment = UI.VerticalAlignment.Center,
                    HorizontalAlignment = UI.HorizontalAlignment.Left,
                    Color = Vector4.White,
                    Outline = true,
                };

                var text1Rect = frame1Rect;
                text1Rect = text1Rect.CutLeft(8).Grow(0, 120, 0, 0).Inset(30, 0, 50, 0).Offset(0, 10);

                //UI.Image(text1Rect, null);
                UI.TextAsync(text1Rect, KillstreakConfig.Killstreaks[i + (KillStreakIndex > -1 ? KillStreakIndex : 0)].Name, ts);
                ts.HorizontalAlignment = UI.HorizontalAlignment.Center;
                UI.Image(text1Rect.Offset(0, -42).Inset(0, 100, 0, 0).FitAspect(reticle.Aspect), reticle);
                UI.TextAsync(text1Rect.Offset(0, -40), KillStreak.Value.ToString() + "/" + KillstreakConfig.Killstreaks[i + (KillStreakIndex > -1 ? KillStreakIndex : 0)].KillsNeeded.ToString(), ts);
            }
        }
    }

    public bool DrawCloseButton()
    {
        var exitButton = Assets.GetAsset<Texture>("fail_x.png");
        var exitButtonRect = UI.ScreenRect.TopRightRect().Grow(0, 0, 100, 100).FitAspect(exitButton.Aspect).Offset(-200, -100);
        if (UI.Button(exitButtonRect, "EXIT", new UI.ButtonSettings() { Sprite = exitButton }, new UI.TextSettings()).JustPressed || Input.GetKeyDown(Input.Keycode.KEYCODE_ESCAPE, true))
        {
            return true;
        }
        return false;
    }

    public void DrawScroll()
    {
        var scroll = Assets.GetAsset<Texture>("UI/square.png");

        {
            var centerRect = UI.ScreenRect.CenterRect().Grow(400, 400, 400, 400);
            centerRect = centerRect.Offset(0, 70);

            var mainRect = centerRect;
            UI.Image(mainRect, scroll);

            var ts = new UI.TextSettings()
            {
                Font = UI.Fonts.BarlowBold,
                Size = 40,
                DoAutofit = false,
                VerticalAlignment = UI.VerticalAlignment.Center,
                HorizontalAlignment = UI.HorizontalAlignment.Center,
                Color = new Vector4(189f / 255f, 153f / 255f, 92f / 255f, 1f),
                Outline = true,
            };

            var textRect = mainRect.Inset(-25, 150, 200, 150);
            UI.TextAsync(textRect, "Kills: " + Kills, ts);

            textRect = textRect.Offset(0f, -80f);
            UI.TextAsync(textRect, "Flags: " + FlagsScored, ts);

            textRect = textRect.Offset(0f, -80f);
            UI.TextAsync(textRect, "Crates: " + CratesOpened, ts);

            textRect = textRect.Offset(0f, -80);
            ts.Size = 45;
            int amount = ((Kills * 100) + (FlagsScored * 500) + (CratesOpened * 15));
            if (HasEXPBuff) amount *= 2;
            UI.TextAsync(textRect, "Experience: " + amount.ToString(), ts);
        }
    }

    public void DrawLevelUp()
    {
        var ribbon = Assets.GetAsset<Texture>("UI/ribbon2.png");

        {
            var centerRect = UI.ScreenRect.TopRect().Grow(100, -200, 100, -200);
            centerRect = centerRect.Offset(0, -200);

            var mainRect = centerRect;
            UI.Image(mainRect, ribbon);

            mainRect = mainRect.Offset(-2, 14);
            UI.TextAsync(mainRect, "You have reached level " + this.Level + "!", new UI.TextSettings()
            {
                Font = UI.Fonts.BarlowBold,
                Size = 56,
                DoAutofit = true,
                AutofitMinSize = 10,
                AutofitMaxSize = 56,
                VerticalAlignment = UI.VerticalAlignment.Center,
                HorizontalAlignment = UI.HorizontalAlignment.Center,
                Color = Vector4.White,
                Outline = true,
                OutlineColor = Vector4.Black
            });

        }
    }

    float tutorialTimer = 0;
    int timerTickOver = 0;
    public bool InMobileTutorial = false;
    public void DrawMobileTutorial()
    {
        var tap1 = Assets.GetAsset<Texture>("UI/finger_up.png");
        var tap2 = Assets.GetAsset<Texture>("UI/finger_down.png");
        tutorialTimer += Time.DeltaTime;
        if (tutorialTimer >= 4)
        {
            tutorialTimer = 0;
            timerTickOver++;
            if (timerTickOver == 3)
            {
                GotMobileTutorial = true;
            }
        }
        {
            using var _ = UI.PUSH_LAYER(200);
            var centerRect = UI.ScreenRect.CenterRect().Grow(75, 75, 75, 75).FitAspect(tap1.Aspect);
            centerRect = centerRect.Offset(GetFingerTapPosition(tutorialTimer).X, GetFingerTapPosition(tutorialTimer).Y);

            var mainRect = centerRect;
            UI.Image(mainRect, (((int)Time.TimeSinceStartup) % 2 == 0) ? tap1 : tap2);

            var rtRect = UI.ScreenRect.CutBottom(350).Offset(0, 75);

            var rts = GameManager.Instance.GetTextSettingsColor(40, new Vector4(1, 1, 1, 1), 0f, null);
            UI.TextAsync(rtRect, "Now tap where you want to shoot!", rts);

        }
    }

    Vector2 GetFingerTapPosition(float timer)
    {
        if (timer < 1)
        {
            return new Vector2((timer / 1) * 200, 200 - ((timer / 1) * 200));
        }
        if (timer >= 1 && timer < 2)
        {
            return new Vector2(200 - (((timer - 1) / 1) * 200), ((timer - 1) / 1) * -200);
        }
        if (timer >= 2 && timer < 3)
        {
            return new Vector2(((timer - 2) / 1) * -200, -200 + (((timer - 2) / 1) * 200));
        }
        if (timer >= 3)
        {
            return new Vector2(-200 + (((timer - 3) / 1) * 200), ((timer - 3) / 1) * 200);
        }

        return Vector2.Zero;
    }

    // @Credit: Lookumz
    protected Rect DrawHealthBar()
    {
        using var _1 = UI.PUSH_CONTEXT(UI.Context.WORLD);
        using var _2 = IM.PUSH_Z(GetZOffset() - 0.0001f); // minus an epsilon so the health bar draws over the player
        using var _3 = UI.PUSH_SCALE_FACTOR(5.0f / 540.0f);
        using var _4 = UI.PUSH_PLAYER_MATERIAL(this);

        var healthRect = FinalNameRect.TopCenterRect().Offset(0, 5);
        healthRect = healthRect.Grow(13, 70, 0, 70).Offset(0, 0);
        var borderRect = healthRect.Grow(5.5f, 4, 5.5f, 4).Offset(0, -2);
        var levelRect = healthRect.CenterRect().Grow(15, 30, 15, 30).Offset(0, 24);

        var back = PlayerRole == PlayerRole.Red ? HealthBarBack_RedTeam : HealthBarBack_BlueTeam;
        var fill = PlayerRole == PlayerRole.Red ? HealthBarFill_RedTeam : HealthBarFill_BlueTeam;
        var pip = PlayerRole == PlayerRole.Red ? Pip_RedTeam : Pip_BlueTeam;

        // Draw bar background
        UI.Image(borderRect, back, HasEffect<EffectInvisPotion>() ? new Vector4(1, 1, 1, 0.5f) : Vector4.White, new UI.NineSlice());

        // Draw health percentage
        var healthPercent = CurrentHealth / (float)DefaultMaxHealth;
        var healthPercentRect = healthRect.SubRect(0, 0, healthPercent, 1, 0, 0, 0, 0);
        UI.Image(healthPercentRect, fill, HasEffect<EffectInvisPotion>() ? new Vector4(1, 1, 1, 0.5f) : Vector4.White, new UI.NineSlice());
        DrawPipOnHealthBar(healthRect, CurrentHealth, DefaultMaxHealth, 6, pip, 0.05f, 0.05f, HasEffect<EffectInvisPotion>() ? new Vector4(1, 1, 1, 0.5f) : Vector4.White);
        var ts = new UI.TextSettings()
        {
            Font = UI.Fonts.BarlowBold,
            Size = 28,
            VerticalAlignment = UI.VerticalAlignment.Top,
            HorizontalAlignment = UI.HorizontalAlignment.Center,
            Color = Vector4.White,
            Outline = true,
            OutlineColor = Vector4.Black
        };
        UI.LitTextAsync(levelRect, "Lv: " + Level.ToString(), ts);

        if (KillStreak.Value >= 3)
        {
            var reticle = Assets.GetAsset<Texture>("reticle.png");
            var reticleRect = healthRect.CenterRect().Grow(30, 30, 30, 30).Offset(2, 65).FitAspect(reticle.Aspect);

            UI.Image(reticleRect, reticle);
            ts.Size = 24;
            ts.VerticalAlignment = UI.VerticalAlignment.Center;

            UI.LitTextAsync(reticleRect, KillStreak.Value.ToString(), ts);
        }

        return healthRect;
    }

    public void DrawPipOnHealthBar(Rect barRect, float currentHealth, float maxHealth, int totalPips, Texture pipTexture, float leftOffset, float rightOffset, Vector4 color, float shrinkFactor = 0.3f)
    {
        float healthPerPip = maxHealth / (float)totalPips;

        float totalOffset = leftOffset + rightOffset;
        float availableWidth = 1.0f - totalOffset;  // Total width available for all pips
        float pipWidth = availableWidth / totalPips; // Width of each pip

        for (int i = 0; i < totalPips; i++)
        {
            // Calculate the threshold for this pip
            float pipThreshold = (i + 1) * healthPerPip;

            float xMin = leftOffset + i * pipWidth; // Start after the left offset for all pips
            float xMax = leftOffset + (i + 1) * pipWidth; // Extend by pipWidth

            // Only draw the pip if the current health is greater than the threshold for this pip
            if (currentHealth >= pipThreshold)
            {
                float newWidth = pipWidth * shrinkFactor;

                // Center the smaller pip rectangle
                float newXMin = xMin + (pipWidth - newWidth) / 2;
                float newXMax = xMax - (pipWidth - newWidth) / 2;

                var smallerPipRect = barRect.SubRect(newXMin, 0, newXMax, 1, 0, 0, 0, 0);
                UI.Image(smallerPipRect, pipTexture, color, new UI.NineSlice());
            }
        }
    }

    protected void DrawDamageNumber()
    {
        using var _1 = UI.PUSH_CONTEXT(UI.Context.WORLD);
        using var _2 = UI.PUSH_LAYER(5);

        List<DamageNumbers> numbers = GameManager.Instance.ActiveDamageNumbers;
        for (int i = numbers.Count - 1; i >= 0; i -= 1)
        {
            var result = numbers[i];
            float speed = 0.5f;
            var ts = result.TextSettings;

            result.T += Time.DeltaTime * speed;
            if (result.T >= 1 && result.DoingFading)
            {
                numbers.UnorderedRemoveAt(i);
                continue;
            }
            if (result.T >= 1 && !result.DoingFading)
            {
                result.T = 0.0f;
                result.DoingFading = true;
            }

            if (!result.DoingFading)
            {
                var pos = result.Position;
                pos.Y += AOMath.Lerp(0, 0.5f, Ease.OutQuart(result.T));               
                var color01 = Ease.FadeInAndOut(0.1f, 1f, result.T);
                ts.Color = Vector4.Lerp(ts.Color, result.Color, color01);
                result.LastPosition = pos;
            }
            else
            {
                ts.SpacingMultiplier = 1f;
                var colorAlpha = Vector4.Zero;
                ts.Color = Vector4.Lerp(ts.Color, colorAlpha, result.T);
            }

            var rect = new Rect(result.LastPosition, result.LastPosition);
            UI.TextAsync(rect, result.Text, ts);
        }
    }

    [ClientRpc]
    public void NotifyPlayer(string notif)
    {
        if (!IsLocal) return;
        Notifications.Show(notif);
    }

    public PlayerCorpse PlaceCorpseAndDropItems()
    {
        var corpse = PlayerCorpse.Value.GetComponent<PlayerCorpse>();
        corpse.Entity.Position = Entity.Position;

        corpse.PlayerAnimator.SpineInstance.StateMachine.SetTrigger("die");
        corpse.DeathAnim = "die";
        SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/0hp_death.wav"), new() { Positional = true, Position = Entity.Position });

        return corpse;
    }

    [ServerRpc]
    public void PleaseDropItem(long itemIndex)
    {
        var items = DefaultInventory.Items;
        if (itemIndex < 0 || itemIndex >= items.Length) return;
        var player = (MyPlayer)Network.GetRemoteCallContextPlayer();
        if (!player.Alive()) return;
        if (player.HasActiveEffect) return;
        var item = items[itemIndex];
        if (item == null) return;
        if (item.Inventory != player.DefaultInventory) return;
        
        ServerDropItems(item);
        TryRemoveItems(item.Definition, (int)item.Quantity);
    }

    public static void DrawTVEffect()
    {
        {
            using var _ = IM.PUSH_MATERIAL(GameManager.Instance.StaticMaterial);
            UI.Image(UI.ScreenRect, UI.WhiteSprite, new Vector4(1, 1, 1, 0.5f));
        }
        UI.Image(UI.ScreenRect, Assets.GetAsset<Texture>("crt_frame.png"));
    }

}

public enum PlayerRole
{
    Spectator = 0,
    Red,
    Blue
}

#region Effects
public abstract class MyEffect : AEffect
{
    public new MyPlayer Player => (MyPlayer)base.Player;
}

public abstract class AimEffect : MyEffect {}

public class SpectatorEffect : MyEffect
{
    public override bool IsActiveEffect => false;
    public override bool IsValidTarget => false;

    public bool HasNameInvisReason = false;

    public void UpdateInvis()
    {
        if (Player.IsLocal || (Network.LocalPlayer.Alive() && Network.LocalPlayer.HasEffect<SpectatorEffect>()))
        {
            Player.SpineAnimator.SpineInstance.ColorMultiplier = new Vector4(1, 1, 1, 0.5f);
            if (HasNameInvisReason)
            {
                HasNameInvisReason = false;
                Player.RemoveNameInvisibilityReason(nameof(SpectatorEffect));
            }
        }
        else
        {
            Player.SpineAnimator.SpineInstance.ColorMultiplier = new Vector4(1, 1, 1, 0);
            if (!HasNameInvisReason)
            {
                HasNameInvisReason = true;
                Player.AddNameInvisibilityReason(nameof(SpectatorEffect));
            }
        }
    }

    public override void OnEffectStart(bool isDropIn)
    {
       // UpdateInvis();
        Player.SpineAnimator.DepthOffset = -10000;
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("ghost_form", true);
        Player.Entity.GetComponent<Circle_Collider>().LocalEnabled = false;
        if (!isDropIn)
        {
            Player.AddEmoteBlockReason(nameof(SpectatorEffect));
        }

        if (Player.IsLocal && GameManager.Instance.VoiceChatEnabled)
        {
            Game.SetVoiceEnabled(false);
        }

        if (Network.IsServer &&
            Player.CarriedFlag.Value.Alive())
        {
            Player.CarriedFlag.Value.GetComponent<Flag>().Drop();
            //Player.CarriedFlag.Set(null);
        }
    }

    public override void OnEffectUpdate()
    {
        //UpdateInvis();
    }

    public override void OnEffectEnd(bool interrupt)
    {
        Player.RemoveEmoteBlockReason(nameof(SpectatorEffect));
        Player.SpineAnimator.DepthOffset = 0;
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("ghost_form", false);
        Player.SpineAnimator.SpineInstance.ColorMultiplier = new Vector4(1, 1, 1, 1);
        if (HasNameInvisReason)
        {
            Player.RemoveNameInvisibilityReason(nameof(SpectatorEffect));
        }
        Player.Entity.GetComponent<Circle_Collider>().LocalEnabled = true;

        if (Player.IsLocal && GameManager.Instance.VoiceChatEnabled)
        {
            Game.SetVoiceEnabled(true);
        }
        Player.SpineAnimator.SpineInstance.ColorMultiplier = new Vector4(1, 1, 1, 1);
    }
}

public class NoClipEffect : MyEffect
{
    public override bool IsActiveEffect => false;
    public override bool IsValidTarget => false;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.Entity.GetComponent<Circle_Collider>().LocalEnabled = false;
    }

    public override void OnEffectUpdate()
    {
    }

    public override void OnEffectEnd(bool interrupt)
    {
        Player.Entity.GetComponent<Circle_Collider>().LocalEnabled = true;
    }
}

public class EffectRoundStartAnimation : MyEffect
{
    public override bool IsActiveEffect => true;
    public override bool FreezePlayer => true;

    public float Hold01;

    public override void OnEffectStart(bool isDropIn)
    {
        
        Player.Kills = 0;
        Player.FlagsScored = 0;
        Player.CratesOpened = 0;

    }

    public override void OnEffectEnd(bool interrupt)
    {
    }

    public override void OnEffectUpdate()
    {
        const float TotalTime = 10f;

        Hold01 += Time.DeltaTime / TotalTime;
        Hold01 = (float)Math.Clamp(Hold01, 0, 1);

        if (Player.IsLocal)
        {
            var bgTint01 = Ease.FadeInAndOut(0.1f, 1.0f, Hold01);

            using var _1 = UI.PUSH_LAYER(GameManager.PuzzleLayer);
            using var _2 = UI.PUSH_COLOR_MULTIPLIER(new Vector4(1, 1, 1, bgTint01));

            UI.Image(UI.ScreenRect, null, new Vector4(0, 0, 0, 0.9f));

            var pos01 = Ease.SlideInAndOut(0.1f, 1.0f, Hold01);
            var ts = Player.GetTextSettings(52);
            ts.Color = Vector4.White;
            ts.WordWrap = true;
            var rect = UI.SafeRect.Offset(pos01 * 100, 0);
            switch (Player.PlayerRole)
            {
                case PlayerRole.Red:
                    {
                        var actualRect = UI.TextSync(rect, "Work together to gear up and capture the enemy flag!\nFind silver in crates to buy new items!", ts);
                        ts.Size = 64;
                        ts.Color = new Vector4(1, 0, 0, 1);
                        UI.TextAsync(actualRect.TopRect().Grow(100, 500, 0, 500), "You are on the Red Team.\n\n", ts);
                        break;
                    }
                case PlayerRole.Blue:
                    {
                        var actualRect = UI.TextSync(rect, "Work together to gear up and capture the enemy flag!\nFind silver in crates to buy new items!", ts);
                        ts.Size = 64;
                        ts.Color = new Vector4(0, 0, 1, 1);
                        UI.TextAsync(actualRect.TopRect().Grow(100, 500, 0, 500), "You are on the Blue Team.\n\n", ts);
                        break;
                    }                  
            }

            var emptyButtonSettings = new UI.ButtonSettings() { ColorMultiplier = Vector4.Zero };
            UI.Blocker(UI.ScreenRect, "intro blocker"); // to block drag and drop behind the intro
            if (UI.Button(UI.ScreenRect, "CLOSE", emptyButtonSettings, new UI.TextSettings()).Pressed)
            {
                Hold01 += Time.DeltaTime;
                Hold01 = (float)Math.Clamp(Hold01, 0, 1);
            }

            ts.Color = new Vector4(1, 1, 1, 1);
            var holdRectBg = UI.SafeRect.BottomCenterRect().Offset(0, 200).Grow(10, 150, 10, 150);
            var holdRect = holdRectBg.Inset(2, 2, 2, 2).SubRect(Hold01, 0, 1, 1);
            UI.Image(holdRectBg, null, new Vector4(0.8f, 0.8f, 0.8f, 1));
            UI.Image(holdRect, null, new Vector4(0.1f, 0.1f, 0.1f, 1));
            ts.Size = 28;
            var str = "Click and hold to close";
            if (Game.IsMobile)
            {
                str = "Tap and hold to close";
            }
            UI.TextAsync(holdRectBg.Offset(0, 35), str, ts);
        }

        if (Hold01 >= 1)
        {
            if (Player.IsLocal)
            {
                Player.CallServer_ServerCloseIntro();
            }
            Player.RemoveEffect(this, false);
        }
    }
}

public class EffectRoundEnd : MyEffect
{
    public override bool IsActiveEffect => true;
    public override bool FreezePlayer => true;

    public float Hold01;
    bool leveled = false;

    public override void OnEffectStart(bool isDropIn)
    {
        if (Network.IsServer)
        {
            if (Player.Kills > 0 || Player.FlagsScored > 0 || Player.CratesOpened > 0)
            {
                int exp = ((Player.Kills * 100) + (Player.FlagsScored * 500) + (Player.CratesOpened * 15));
                if (Player.HasEXPBuff) exp = exp * 2;
                Player.Exp += exp;
                long cost = 0;
                cost += Convert.ToInt64(0.02 * Math.Pow((Player.Level + 1), 3) + Math.Pow(3, 2) + 500 * (Player.Level + 1) - 300);
                while (Player.Exp >= cost)
                {
                    Player.Level++;
                    Player.Exp = exp - cost;
                    if (Player.Exp < 0) Player.Exp = 0;
                    cost = Convert.ToInt64(0.02 * Math.Pow((Player.Level + 1), 3) + Math.Pow(3, 2) + 500 * (Player.Level + 1) - 300);
                    //Player.CallClient_PlayLevelUpEffect(Player, (int)Player.Level);
                    leveled = true;
                }
            }
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (Network.IsServer)
        {
            if (leveled)
            {
                Player.CallClient_GiveLevelUpEffect(Player);
            }
        }

        Player.HasEXPBuff = false;
    }

    public override void OnEffectUpdate()
    {
        const float TotalTime = 60f;

        Hold01 += Time.DeltaTime / TotalTime;
        Hold01 = (float)Math.Clamp(Hold01, 0, 1);

        if (Player.IsLocal)
        {
            var bgTint01 = Ease.FadeInAndOut(0.01f, 1.0f, Hold01);

            using var _1 = UI.PUSH_LAYER(GameManager.PuzzleLayer);
            using var _2 = UI.PUSH_COLOR_MULTIPLIER(new Vector4(1, 1, 1, bgTint01));

            UI.Image(UI.ScreenRect, null, new Vector4(0, 0, 0, 0.9f));

            Player.DrawScroll();

            var pos01 = Ease.SlideInAndOut(0.1f, 1.0f, Hold01);
            var ts = Player.GetTextSettings(52);
            ts.Color = Vector4.White;
            ts.WordWrap = true;

            var emptyButtonSettings = new UI.ButtonSettings() { ColorMultiplier = Vector4.Zero };
            UI.Blocker(UI.ScreenRect, "intro blocker"); // to block drag and drop behind the intro
            if (UI.Button(UI.ScreenRect, "CLOSE", emptyButtonSettings, new UI.TextSettings()).Pressed)
            {
                Hold01 += Time.DeltaTime;
                Hold01 = (float)Math.Clamp(Hold01, 0, 1);
            }

            ts.Color = new Vector4(1, 1, 1, 1);
            var holdRectBg = UI.SafeRect.BottomCenterRect().Offset(0, 250).Grow(10, 150, 10, 150);
            var holdRect = holdRectBg.Inset(2, 2, 2, 2).SubRect(Hold01, 0, 1, 1);
            UI.Image(holdRectBg, null, new Vector4(0.8f, 0.8f, 0.8f, 1));
            UI.Image(holdRect, null, new Vector4(0.1f, 0.1f, 0.1f, 1));
            ts.Size = 28;
            var str = "Click and hold to close";
            if (Game.IsMobile)
            {
                str = "Tap and hold to close";
            }
            UI.TextAsync(holdRectBg.Offset(0, 35), str, ts);
        }

        if (Hold01 >= 1)
        {
            if (Player.IsLocal)
            {
                Player.CallServer_ServerCloseEnd();
            }
            Player.RemoveEffect(this, false);
        }
    }
}

public class EffectLevelUp : MyEffect
{
    public override bool IsActiveEffect => false;
    public override bool FreezePlayer => false;
    public override float DefaultDuration => 7f;

    public override void OnEffectStart(bool isDropIn)
    {
       if (Player.IsLocal)
        {
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/ChestPurchase.wav"), new() { Volume = 0.5f });
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
    }

    public override void OnEffectUpdate()
    {

        if (Player.IsLocal)
        {
            Player.DrawLevelUp();           
        }
    }
}

public class WaitForAnimEffect : MyEffect
{
    public override bool IsActiveEffect => true;
    public override bool FreezePlayer => true;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            DurationRemaining = Player.SpineAnimator.SpineInstance.StateMachine.TryGetLayerByIndex(0).GetCurrentStateLength();
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
    }

    public override void OnEffectUpdate()
    {
    }
}

public abstract class MyAbility : Ability
{
    public new MyPlayer Player => (MyPlayer)base.Player;

    public override bool CanTarget(Player p)
    {
        var player = (MyPlayer)p;
        if (player.PlayerRole == PlayerRole.Spectator)
        {
            return false;
        }
        return true;
    }

    public override bool CanUse()
    {
        if (GameManager.Instance.GlobalAbilityBlocker)
        {
            return false;
        }
        if (GameManager.Instance.State != GameState.Round)
        {
            return false;
        }
        if (Player.PlayerRole == PlayerRole.Spectator)
        {
            return false;
        }
        return true;
    }
}


#endregion
