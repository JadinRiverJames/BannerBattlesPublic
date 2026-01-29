using AO;
using System.Data;

public class AbilityNuke : MyAbility
{
    public override Type Effect => typeof(EffectNuke);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 180f;
    public override float MaxDistance => 30f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/Nuke.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        if (Player.TryGetItem("Nuke") == null) return false;
        return true;
    }
}

public class EffectNuke : MyEffect
{
    public override bool IsActiveEffect => true;
    public override bool FreezePlayer => true;
    public override bool BlockAbilityActivation => true;
    public override bool IsValidTarget => false;

    public override float DefaultDuration => 10f;

    Entity nuke;

    bool droppedIn;
    ulong sfx;

    public override void OnEffectStart(bool isDropIn)
    {

        Player.DequipAllItems(typeof(EffectNuke));
        foreach (MyPlayer player in Scene.Components<MyPlayer>())
        {
            player.ShowNotificationLocal("!!!NUKE INCOMING!!!");
            player.AddEffect<EffectWatchNuke>();
            if (Network.IsServer)
            {
                player.CurrentZoomLevel.Set(5f);
            }
        }

        if (!isDropIn)
        {
            Player.SpineAnimator.SpineInstance.EnableSkin("weapons/remote");
            Player.SpineAnimator.SpineInstance.RefreshSkins();

            sfx = SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/sci-fi_alarm_siren_loop_01.wav"), new() { Loop = true });
        }

        droppedIn = isDropIn;

        if (Network.IsServer)
        {
            Item_Instance remote = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "Nuke")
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

        Player.SpineAnimator.SpineInstance.StateMachine.SetTrigger("remote");

    }

    float timer = 0f;
    bool strike;
    bool spawn;
    bool zoom = false;

    public override void OnEffectUpdate()
    {
        timer += Time.DeltaTime;

        if (!droppedIn && timer >= 3f && !spawn)
        {
            // spawn nuke
            nuke = References.Instance.Nuke.Instantiate();
            nuke.Position = new Vector2(0, 0);
            spawn = true;
            SFX.Stop(sfx);
        }

        if (timer >= 6f && !strike)
        {
            if (Network.IsServer)
            {
                foreach (MyPlayer player in Scene.Components<MyPlayer>())
                {
                    if (player.PlayerRole != Player.PlayerRole &&
                        !player.IsDead &&
                        player.IsValidTarget)
                    {
                        player.CallClient_CAddHitEffect((Player)player, 300, Player);
                    }
                }
            }
            GameManager.Instance.NukeMap();
            strike = true;
        }

        if (Network.IsServer &&
            timer >= 9f && !zoom)
        {
            foreach (MyPlayer player in Scene.Components<MyPlayer>())
            {
                if (Network.IsServer)
                {
                    player.CurrentZoomLevel.Set(1f);
                }
            }
            zoom = true;
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        Player.SpineAnimator.SpineInstance.DisableSkin("weapons/remote");
        Player.SpineAnimator.SpineInstance.RefreshSkins();

        foreach (MyPlayer player in Scene.Components<MyPlayer>())
        {
            if (Network.IsServer)
            {
                player.CurrentZoomLevel.Set(1f);
            }
        }
    }
}

public partial class EffectWatchNuke : MyEffect
{
    public override bool IsActiveEffect => false;

    public override bool BlockAbilityActivation => false;

    public override float DefaultDuration => 10f;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.GetAbility<AbilityNuke>().CooldownRemaining = 180f;
    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {

    }

}