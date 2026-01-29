using AO;

public class AbilityMedpack : MyAbility
{
    public override Type Effect => typeof(EffectMedpack);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 3f;
    public override Texture Icon => Assets.GetAsset<Texture>("ItemIcons/Medpack.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        if (Player.TryGetItem("Medpack") == null) return false;
        return true;
    }
}

public partial class EffectMedpack : MyEffect
{
    public override bool IsActiveEffect => false;

    public override bool BlockAbilityActivation => false;

    public override float DefaultDuration => 0.5f;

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
                if (item != null && item.Definition.Name == "Medpack")
                {
                    potion = item;
                    break;
                }
            }

            if (potion != null)
            {
                Player.TryRemoveItems("Medpack", 1);
            }
        }

        if (Network.IsServer)
        {
            Player.CurrentHealth = 100;
        }
    }


    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {

    }

}