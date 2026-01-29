using AO;

public class AbilityEXPPotion : MyAbility
{
    public override Type Effect => typeof(EffectExpPotion);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 3f;
    public override Texture Icon => Assets.GetAsset<Texture>("ItemIcons/InvincibilityPotion.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        if (Player.TryGetItem("EXP_Potion") == null) return false;
        if (Player.HasEXPBuff) return false;
        return true;
    }
}

public partial class EffectExpPotion : MyEffect
{
    public override bool IsActiveEffect => false;

    public override bool BlockAbilityActivation => false;

    public override float DefaultDuration => 5f;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/OnHitBuff.wav"), new() { Positional = true, Position = Entity.Position });
        }

        if (Network.IsServer)
        {
            Item_Instance potion = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "EXP Potion")
                {
                    potion = item;
                    break;
                }
            }

            if (potion != null)
            {
                Player.TryRemoveItems("EXP_Potion", 1);
            }
        }
        Player.HasEXPBuff = true;
    }

    public override void OnEffectUpdate()
    {
        if (Player.IsLocal)
        {
            using var _ = UI.PUSH_LAYER(200);

            var rtRect = UI.ScreenRect.CutBottom(350).Offset(0, 0);

            var rts = GameManager.Instance.GetTextSettingsColor(40, new Vector4(1, 1, 1, 1), 0f, null);
            UI.TextAsync(rtRect, "EXP BUFFED!", rts);

        }
    }

    public override void OnEffectEnd(bool interrupt)
    {

    }

}