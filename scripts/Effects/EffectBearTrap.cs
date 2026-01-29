using AO;
using static System.Net.Mime.MediaTypeNames;

public class AbilityBearTrap : MyAbility
{
    public override Type Effect => typeof(EffectBearTrap);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => Player.Mobile ? TargettingMode.PointAndClick : TargettingMode.CircleAOE;
    public override Type TargettingEffect => typeof(EffectAimBearTrap);
    public override float Cooldown => 1f;
    public override float MaxDistance => 3f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/BearTrap.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        if (Player.TryGetItem("Bear_Trap") == null) return false;
        return true;
    }
}

public class EffectAimBearTrap : AimEffect
{
    public override bool IsActiveEffect => false;
    public override bool GetInterruptedByNewActiveEffects => true;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.DequipAllItems(typeof(EffectAimBearTrap));
    }

    public override void OnEffectUpdate()
    {
        Item_Instance bt = null;
        foreach (var item in Player.DefaultInventory.Items)
        {
            if (item != null && item.Definition.Name == "Bear Trap")
            {
                bt = item;
                break;
            }
        }

        if (bt == null)
        {
            Player.RemoveEffect(this, true);
            return;
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}

public partial class EffectBearTrap : MyEffect
{
    public override bool IsActiveEffect => true;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 0.35f;

    Vector2 clickedPos;

    public override void OnEffectStart(bool isDropIn)
    {

        clickedPos = Player.Position + AbilityDirection * AbilityMagnitude;

        if (Network.IsServer)
        {
            Item_Instance bt = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "Bear Trap")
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

    bool placed = false;
    float timer = 0;
    public override void OnEffectUpdate()
    {
        timer += Time.DeltaTime;
        if (Util.OneTime(placed == false && timer >= 0.1f, ref placed))
        {
            if (Network.IsServer)
            {
                var Trap = Network.InstantiateAndSpawn(References.Instance.BearTrapPrefab, e =>
                {
                    e.Position = clickedPos;
                    e.GetComponent<BearTrap>().PlayerRole = Player.PlayerRole;
                    e.GetComponent<BearTrap>().Owner = Player;
                });
            }
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {

    }

}

public partial class EffectBearTrapped : MyEffect
{
    public override bool IsActiveEffect => true;

    public override bool BlockAbilityActivation => true;
    public override bool FreezePlayer => true;

    public override float DefaultDuration => 4f;

    public override void OnEffectStart(bool isDropIn)
    {        
        if (Player.IsLocal)
        {
            Player.SetFlash(new Vector4(1, 0, 0, 1));
        }
    }

    public override void OnEffectUpdate()
    {
        if (Player.IsLocal)
        {
            using var _ = UI.PUSH_LAYER(200);

            var rtRect = UI.ScreenRect.CutBottom(350).Offset(0, 0);

            var rts = GameManager.Instance.GetTextSettingsColor(40, new Vector4(1, 1, 1, 1), 0f, null);
            UI.TextAsync(rtRect, "Trapped for: " + ((int)DurationRemaining).ToString(), rts);
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {

    }

}