using AO;

public class AbilityHealthPotion : MyAbility
{
    public override Type Effect => typeof(EffectHealthPotion);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 3f;
    public override Texture Icon => Assets.GetAsset<Texture>("ItemIcons/HealthPotion.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        if (Player.TryGetItem("Health_Potion") == null) return false;
        if (Player.HasEffect<EffectHealthPotion>()) return false;
        return true;
    }
}

public partial class EffectHealthPotion : MyEffect
{
    public override bool IsActiveEffect => false;

    public override bool BlockAbilityActivation => false;

    public override float DefaultDuration => 5f;

    Entity fx;
    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            fx = References.Instance.HealingPoofPrefab.Instantiate();
            fx.Position = Player.Position;
            fx.GetComponent<HealingPoof>().Owner = Player;
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/OnHitBuff.wav"), new() { Positional = true, Position = Entity.Position });
        }

        if (Network.IsServer)
        {
            Item_Instance potion = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "Health Potion")
                {
                    potion = item;
                    break;
                }
            }

            if (potion != null)
            {
                Player.TryRemoveItems("Health_Potion", 1);
            }
        }
    }


    float timer = 0;
    public override void OnEffectUpdate()
    {
        timer += Time.DeltaTime;
        if (Network.IsServer && timer >= 1)
        {
            Player.CurrentHealth = Player.CurrentHealth + 10;
            if (Player.CurrentHealth > 100) Player.CurrentHealth = 100;
            timer = 0;
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {

    }

}