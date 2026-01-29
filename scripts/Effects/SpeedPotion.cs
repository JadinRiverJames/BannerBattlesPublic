using AO;

public class AbilitySpeedPotion : MyAbility
{
    public override Type Effect => typeof(EffectSpeedPotion);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 3f;
    public override Texture Icon => Assets.GetAsset<Texture>("ItemIcons/SpeedPotion.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        if (Player.TryGetItem("Speed_Potion") == null) return false;
        if (Player.HasEffect<EffectSpeedPotion>()) return false;
        return true;
    }
}

public partial class EffectSpeedPotion : MyEffect
{
    public override bool IsActiveEffect => false;

    public override bool BlockAbilityActivation => false;

    public override float DefaultDuration => 10f;

    Entity fx;
    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            fx = References.Instance.HealingPoofPrefab.Instantiate();
            fx.Position = Player.Position;
            fx.GetComponent<HealingPoof>().Owner = Player;
            fx.GetComponent<HealingPoof>().isSpeed = true;
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/OnHitBuff.wav"), new() { Positional = true, Position = Entity.Position });
        }

        if (Network.IsServer)
        {
            Item_Instance potion = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "Speed Potion")
                {
                    potion = item;
                    break;
                }
            }

            if (potion != null)
            {
                Player.TryRemoveItems("Speed_Potion", 1);
            }
        }
    }


    public override void OnEffectUpdate()
    {
        
    }

    public override void OnEffectEnd(bool interrupt)
    {

    }

}