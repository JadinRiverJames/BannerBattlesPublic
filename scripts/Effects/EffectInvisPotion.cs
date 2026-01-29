using AO;

public class AbilityInvisPotion : MyAbility
{
    public override Type Effect => typeof(EffectInvisPotion);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 3f;
    public override Texture Icon => Assets.GetAsset<Texture>("ItemIcons/StealthPotion.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        if (Player.TryGetItem("Stealth_Potion") == null) return false;
        if (Player.HasEffect<EffectInvisPotion>()) return false;
        return true;
    }
}

public partial class EffectInvisPotion : MyEffect
{
    public override bool IsActiveEffect => false;

    public override bool BlockAbilityActivation => false;

    public override float DefaultDuration => 8f;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/OnHitBuff.wav"), new() { Positional = true, Position = Entity.Position });
            if (Player.IsLocal)
            {
                Player.SpineAnimator.SpineInstance.ColorMultiplier = new Vector4(1, 1, 1, 0.5f);
            }
            else
            {
                Player.AddNameInvisibilityReason(nameof(EffectInvisPotion));
                Player.AddInvisibilityReason(nameof(EffectInvisPotion));
            }
        }

        if (Network.IsServer)
        {
            Item_Instance potion = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "Stealth Potion")
                {
                    potion = item;
                    break;
                }
            }

            if (potion != null)
            {
                Player.TryRemoveItems("Stealth_Potion", 1);
            }
        }       
    }

    public override void OnEffectUpdate()
    {
        if (Player.IsLocal)
        {
            using var _ = UI.PUSH_LAYER(200);

            var rtRect = UI.ScreenRect.CutBottom(350).Offset(0, 0);

            var rts = GameManager.Instance.GetTextSettingsColor(40, new Vector4(1, 1, 1, 1), 0f, null);
            UI.TextAsync(rtRect, "Invisible for: " + ((int)DurationRemaining).ToString(), rts);

        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (Player.IsLocal)
        {
            Player.SpineAnimator.SpineInstance.ColorMultiplier = new Vector4(1, 1, 1, 1f);
        }
        else
        {
            Player.RemoveNameInvisibilityReason(nameof(EffectInvisPotion));
            Player.RemoveInvisibilityReason(nameof(EffectInvisPotion));
        }
    }

}