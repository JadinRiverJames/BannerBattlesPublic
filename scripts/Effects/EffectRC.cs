using AO;

public partial class AbilityRC : MyAbility
{
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/rc_car.png");
    public override float Cooldown => 20;

    public override bool OnTryActivate(List<Player> targetPlayers, Vector2 positionOrDirection, float magnitude)
    {
        if (Network.IsServer)
        {
            var rcCar = Assets.GetAsset<Prefab>("RCCar.prefab").Instantiate<RCCar>();
            rcCar.ControllingPlayer = Player;
            rcCar.Entity.Position = Player.Position - new Vector2(0, 0.1f);
            Network.Spawn(rcCar.Entity);
            CallClient_Begin(rcCar, Player);
        }
        return true;
    }

    [ClientRpc]
    public static void Begin(RCCar car, MyPlayer player)
    {
        // No CustomImpulseCallback needed - Movement_Agent handles input in RCCar.cs
        player.AddEffect<RCCarEffect>(preInit: e => e.Car = car);
    }
}

public partial class RCCarEffect : MyEffect
{
    public override bool IsActiveEffect => true;
    public override bool FreezePlayer => true;
    public override bool BlockAbilityActivation => true;
    public override List<Type> AbilityWhitelist { get; } = new() { typeof(DetonateRCCarAbility) };

    public RCCar Car;
    public CameraControl Camera;

    public bool Detonated;

    public override void NetworkSerialize(AO.StreamWriter writer)
    {
        writer.WriteNetworkedComponent(Car);
        writer.Write(Detonated);
    }

    public override void NetworkDeserialize(AO.StreamReader reader)
    {
        Car = reader.ReadNetworkedComponent<RCCar>();
        Detonated = reader.Read<bool>();
    }

    public override void OnEffectStart(bool isDropIn)
    {
        if (Player.IsLocal)
        {
            Player.HideHudReasons.Add(nameof(RCCarEffect));
            Camera = CameraControl.Create(10);
            Camera.Position = Player.CameraControl.Position;
            Camera.Zoom = Player.CameraControl.Zoom;
            Camera.AmbientColour = Player.CameraControl.AmbientColour;
        }

        if (Network.IsServer)
        {
            Item_Instance car = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "RCX")
                {
                    car = item;
                    break;
                }
            }

            if (car != null)
            {
                Player.TryRemoveItems("RCX", 1);
            }
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (!Detonated)
        {
            Car.DestroyAfterTime = 0.01f;
        }
        if (Player.IsLocal)
        {
            Player.HideHudReasons.Remove(nameof(RCCarEffect));
            Camera.Destroy();
        }
    }

    public override void OnEffectUpdate()
    {
        // Client-side input for smoother prediction
        if (Car.Alive() && !Detonated)
        {
            if (Network.IsServer || Player.IsLocal)
            {
                if (Car.Agent.Alive())
                {
                    Car.Agent.InputThisFrame = Player.InputThisFrame;
                }
            }
        }

        if (Player.IsLocal)
        {
            MyPlayer.DrawTVEffect();

            var abilityResult = Player.DrawDefaultAbilityUI(new Player.AbilityDrawOptions()
            {
                AbilityElementSize = 75,
                Abilities = new Ability[]{
                    Player.GetAbility<DetonateRCCarAbility>(),
                }
            });
        }
    }

    public void Detonate()
    {
        Detonated = true;
        DurationRemaining = 2;
        if (!Car.Alive())
        {
            return;
        }
        Car.Explode();
    }
}

public partial class DetonateRCCarAbility : MyAbility
{
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/rc_car.png");

    public override bool CanUse()
    {
        var effect = Player.GetEffect<RCCarEffect>();
        if (effect.Alive() == false) return false;
        if (effect.Car.Alive() == false) return false;
        if (effect.Detonated) return false;
        return true;
    }

    public override bool OnTryActivate(List<Player> targetPlayers, Vector2 positionOrDirection, float magnitude)
    {
        if (Network.IsServer)
        {
            var rc = Player.GetEffect<RCCarEffect>();
            if (rc.Alive() == false) return false;
            CallClient_Detonate(Player);
        }
        return true;
    }

    [ClientRpc]
    public static void Detonate(MyPlayer player)
    {
        var effect = player.GetEffect<RCCarEffect>();
        if (effect.Alive() == false) return;
        effect.Detonate();
    }
}