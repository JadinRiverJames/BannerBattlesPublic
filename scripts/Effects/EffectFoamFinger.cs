using AO;

public class AbilityFoamFinger : MyAbility
{
    public override Type Effect => typeof(EffectFoamFinger);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 3f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/FoamFinger.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        if (Player.TryGetItem("Foam_Finger") == null) return false;
        if (Player.HasEffect<EffectFoamFinger>()) return false;
        return true;
    }
}

public partial class EffectFoamFinger : MyEffect
{
    public override bool IsActiveEffect => false;

    public override bool BlockAbilityActivation => false;

    public override float DefaultDuration => 30f;

    Entity fx;
    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            fx = References.Instance.HealingPoofPrefab.Instantiate();
            fx.Position = Player.Position;
            fx.GetComponent<HealingPoof>().Owner = Player;
            fx.GetComponent<HealingPoof>().isFoam = true;
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/OnHitBuff.wav"), new() { Positional = true, Position = Entity.Position });

            Player.SpineAnimator.SpineInstance.StateMachine.SetTrigger("grow");
        }

        Player.AddFreezeReason("Foam");

        Player.DequipAllItems(typeof(EffectFoamFinger));
        Player.SpineAnimator.SpineInstance.EnableSkin("weapons/foam_hand");
        Player.SpineAnimator.SpineInstance.RefreshSkins();

        if (Network.IsServer)
        {
            Item_Instance potion = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "Foam Finger")
                {
                    potion = item;
                    break;
                }
            }

            if (potion != null)
            {
                Player.TryRemoveItems("Foam_Finger", 1);
            }

            foreach (MyPlayer player in Scene.Components<MyPlayer>())
            {
                if (player != Player &&
                    player.PlayerRole == Player.PlayerRole &&
                    Vector2.Distance(player.Position, Player.Position) <= 10 &&
                    !player.IsDead) 
                {
                    player.CallClient_CAddFoamFinger(player, Player);
                }
            }
        }
    }


    float timer = 0;
    bool anim = false;
    public override void OnEffectUpdate()
    {

        if (ElapsedTime >= 1.333f && !anim)
        {
            Player.RemoveFreezeReason("Foam");
            anim = true;

            Player.SpineAnimator.SpineInstance.DisableSkin("weapons/foam_hand");
            Player.SpineAnimator.SpineInstance.RefreshSkins();
        }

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
        Player.RemoveFreezeReason("Foam");
    }

}

public partial class EffectFoamFingerBuff : MyEffect
{
    public override bool IsActiveEffect => false;

    public override bool BlockAbilityActivation => false;

    public override float DefaultDuration => 30f;

    Entity fx;
    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            fx = References.Instance.HealingPoofPrefab.Instantiate();
            fx.Position = Player.Position;
            fx.GetComponent<HealingPoof>().Owner = Player;
            fx.GetComponent<HealingPoof>().isFoam = true;
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/OnHitBuff.wav"), new() { Positional = true, Position = Entity.Position });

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