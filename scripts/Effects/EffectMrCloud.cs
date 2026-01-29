using AO;

public class AbilityMrCloud : MyAbility
{
    public override Type Effect => typeof(EffectMrCloud);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.CircleAOE;
    public override Type TargettingEffect => typeof(EffectAimMrCloud);
    public override float Cooldown => 20f;
    public override float MaxDistance => 10f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/mrcloud.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        if (Player.GetItemAmount("MrCloud") <= 0) return false;
        return true;
    }
}

public class EffectMrCloud : MyEffect
{
    public override bool IsActiveEffect => true;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 0.65f;

    public override bool FreezePlayer => true;
    public override bool IsValidTarget => false;

    Vector2 clickedPos;

    public override void OnEffectStart(bool isDropIn)
    {
        clickedPos = Player.Position + AbilityDirection * AbilityMagnitude;
        if (!isDropIn)
        {
            var smoke = Assets.GetAsset<Prefab>("SlowSmokePoof.prefab").Instantiate();
            smoke.Scale = new Vector2(2f, 2f);
            smoke.Position = clickedPos + new Vector2(0, 4);
        }

        if (Network.IsServer)
        {
            Item_Instance bt = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "Mr. Cloud")
                {
                    bt = item;
                    break;
                }
            }

            if (bt != null)
            {
                Inventory.DestroyItem(bt);
            }
        }
    }

    float timer = 0;
    bool placeCloud;
    public override void OnEffectUpdate()
    {
        timer += Time.DeltaTime;
        if (Util.OneTime(placeCloud == false && timer >= 0.33f, ref placeCloud))
        {
            if (Network.IsServer)
            {
                var Trap = Network.InstantiateAndSpawn(References.Instance.MrCloudPrefab, e =>
                {
                    e.Position = clickedPos;
                    e.GetComponent<MrCloud>().PlayerRole = Player.PlayerRole;
                    e.GetComponent<MrCloud>().Owner = Player;
                });
            }
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}

public class EffectAimMrCloud : AimEffect
{
    public override bool IsActiveEffect => false;
    public override bool GetInterruptedByNewActiveEffects => true;

    public override void OnEffectStart(bool isDropIn)
    {

    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}