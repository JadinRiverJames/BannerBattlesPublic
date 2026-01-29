using AO;

public class AbilityMeteorStorm : MyAbility
{
    public override Type Effect => typeof(EffectMeteorStorm);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => Player.Mobile ? TargettingMode.PointAndClick : TargettingMode.CircleAOE;
    public override Type TargettingEffect => typeof(EffectAimMeteorStorm);
    public override float Cooldown => 1f;
    public override float MaxDistance => 30f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/Meteor.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        if (Player.TryGetItem("Meteor_Storm") == null) return false;
        return true;
    }
}

public class AbilityEquipMeteorStorm : MyAbility
{
    public override Type Effect => typeof(EffectEquipMeteorStorm);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/Meteor.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class EffectEquipMeteorStorm : MyEffect
{
    public override bool IsActiveEffect => false;
    public override float DefaultDuration => 0.35f;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.DequipAllItems(typeof(EffectEquipMeteorStorm));
    }

    bool aim = false;
    public override void OnEffectUpdate()
    {
        if (Player.Mobile)
        {
            if (ElapsedTime >= 0.1f && !aim)
            {
                Player.TryLocalSetCurrentTargettingAbility(Player.GetAbility<AbilityMeteorStorm>(), -1);
                aim = true;
            }
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}

public class EffectAimMeteorStorm : AimEffect
{
    public override bool IsActiveEffect => false;
    public override bool GetInterruptedByNewActiveEffects => true;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.DequipAllItems(typeof(EffectAimMeteorStorm));
        if (Network.IsServer)
        {
            Player.CurrentZoomLevel.Set(5f);
        }
    }

    public override void OnEffectUpdate()
    {
        Item_Instance remote = null;
        foreach (var item in Player.DefaultInventory.Items)
        {
            if (item != null && item.Definition.Name == "Meteor Storm")
            {
                remote = item;
                break;
            }
        }

        if (remote == null)
        {
            Player.RemoveEffect(this, true);
            return;
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (Network.IsServer && interrupt)
        {
            Player.CurrentZoomLevel.Set(1f);
        }
    }
}

public class EffectMeteorStorm : MyEffect
{
    public override bool IsActiveEffect => false;
    public override bool FreezePlayer => false;
    public override bool BlockAbilityActivation => false;
    public override bool IsValidTarget => true;

    public override float DefaultDuration => 23f;

    List<Vector2> targets = new List<Vector2>();

    Vector2 clickedPos;

    public override void OnEffectStart(bool isDropIn)
    {
        Random rng = new Random(GameManager.Instance.GameSeed);

        if (Network.IsServer)
        {
            GameManager.Instance.GameSeed.Set(GameManager.Instance.GameSeed + 1);
            Item_Instance remote = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "Meteor Storm")
                {
                    remote = item;
                    break;
                }
            }

            if (remote != null)
            {
                Inventory.DestroyItem(remote);
            }
        }

        clickedPos = Player.Position + AbilityDirection * AbilityMagnitude;

        // pick positions and spawn Meteors
        for (int i = 0; i < 15; i++)
        {
            var myTarget = new Vector2(clickedPos.X + (rng.Next(-100, 100) * 0.025f), clickedPos.Y + (rng.Next(-100, 100) * 0.055f));
            targets.Add(myTarget);           
        }

        var cloud = References.Instance.GravPrefab.Instantiate();
        cloud.Position = new Vector2(clickedPos.X, clickedPos.Y);
    }

    float timer = 0f;
    bool strike;
    bool zoomed;
    bool spawn;
    Vector2 target;
    public override void OnEffectUpdate()
    {
        //if (Network.IsServer)
        //{
        timer += Time.DeltaTime;
        if (timer >= 1f &&
            targets.Count > 0 &&
            !spawn)
        {
            target = targets.Pop();
            var meteor = References.Instance.MeteorPrefab.Instantiate();
            meteor.Position = new Vector2(target.X, target.Y);

            spawn = true;
        }

        if (Network.IsServer && timer >= 1.5f)
        {
            foreach (MyPlayer player in Scene.Components<MyPlayer>())
            {
                if (player.PlayerRole != Player.PlayerRole &&
                    !player.IsDead &&
                    Vector2.Distance(player.Position, clickedPos) <= 8f &&
                    player.IsValidTarget)
                {
                    player.CallClient_CAddHitEffect((Player)player, 150, Player);
                }
            }
            spawn = false;
            timer = 0;
        }

        if (Network.IsClient)
        {
            if (timer >= 1.5)
            {
                SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/explosion_missle.wav"), new() { Positional = true, Position = target, Volume = 0.5f });
                // spawn crater at targets pop
                timer = 0;
                spawn = false;
                var crater = References.Instance.MushBatCrater.Instantiate();
                crater.Position = target;
                crater.Rotation = 0f;
                Player.ShakeScreen(0.2f, 0.2f);
            }
        }

        if (Network.IsServer &&
            ElapsedTime >= 22.5f && !zoomed)
        {
            Player.CurrentZoomLevel.Set(1f);
            zoomed = true;
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {

        if (Network.IsServer && interrupt)
        {
            Player.CurrentZoomLevel.Set(1f);
        }
    }
}