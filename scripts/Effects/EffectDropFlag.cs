using AO;

public class AbilityDropFlag : MyAbility
{
    public override Type Effect => typeof(EffectDropFlag);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/DropFlag.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (!Player.CarriedFlag.Value.Alive()) return false;
        return true;
    }
}

public partial class EffectDropFlag : MyEffect
{
    public override bool IsActiveEffect => true;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 0.15f;

    public override void OnEffectStart(bool isDropIn)
    {
        if (Network.IsServer)
        {
            if (Player.CarriedFlag.Value.Alive())
            {
                Flag flag = Player.CarriedFlag.Value.GetComponent<Flag>();
                if (flag.Alive())
                {
                    flag.Drop();
                }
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