using AO;

public class AbilitySniper : MyAbility
{
    public override Type Effect => typeof(EffectShootSniper);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => Player.Mobile ? TargettingMode.PointAndClick : TargettingMode.FiniteLine;
    public override Type TargettingEffect => typeof(EffectAimSniper);
    public override float Cooldown => 0.25f;
    public override float MaxDistance => 20f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/Sniper.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class AbilityEquipSniper : MyAbility
{
    public override Type Effect => typeof(EffectEquipSniper);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/Sniper.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }

    public override bool OnTryActivate(List<Player> targetPlayers, Vector2 positionOrDirection, float magnitude)
    {
        return base.OnTryActivate(targetPlayers, positionOrDirection, magnitude);
    }
}

public class AbilityDequipSniper : MyAbility
{
    public override Type Effect => typeof(EffectDequipSniper);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/DequipSniper.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class EffectAimSniper : AimEffect
{
    public override bool IsActiveEffect => false;
    public override bool BlockAbilityActivation => false;
    public override bool GetInterruptedByNewActiveEffects => true;

    public override void OnEffectStart(bool isDropIn)
    {
        if (Network.IsServer)
        {
            Player.CurrentZoomLevel.Set(3f);
        }
        if (!Player.HasEffect<EffectEquipSniper>()) Player.AddEffect<EffectEquipSniper>();
        Player.SetMouseIKEnabled(true);
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", true);
    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {
        //Player.SetMouseIKEnabled(false);
        if (interrupt)
        {
            if (Network.IsServer)
            {
                Player.CurrentZoomLevel.Set(1f);   
            }
            Player.SetMouseIKEnabled(false);
            Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", false);
        }
    }
}

public class EffectEquipSniper : MyEffect
{
    public override bool IsActiveEffect => false;
    //public override List<Type> AbilityWhitelist { get; } = new List<Type>() { typeof(AbilitySniper) };

    public override void OnEffectStart(bool isDropIn)
    {
        Player.DequipAllItems(typeof(EffectEquipSniper));
        Player.SpineAnimator.SpineInstance.EnableSkin("weapons/sniper_rifle");
        Player.SpineAnimator.SpineInstance.RefreshSkins();
    }

    bool aim = false;
    public override void OnEffectUpdate()
    {

        if (Player.CurrentItemInHand != "Sniper Rifle")
        {
            Player.RemoveEffect(this, true);
        }

        if (Player.Mobile)
        {
            if (ElapsedTime >= 0.1f && !aim)
            {
                Player.TryLocalSetCurrentTargettingAbility(Player.GetAbility<AbilitySniper>(), -1);
                aim = true;
            }
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (Network.IsServer)
        {
            Player.CurrentZoomLevel.Set(1f);
        }
        Player.SetMouseIKEnabled(false);
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", false);
        if (Player.HasEffect<EffectAimSniper>()) Player.RemoveEffect<EffectAimSniper>(true);

        Player.SpineAnimator.SpineInstance.DisableSkin("weapons/sniper_rifle");
        Player.SpineAnimator.SpineInstance.RefreshSkins();
    }
}

public class EffectDequipSniper : MyEffect
{
    public override bool IsActiveEffect => false;
    public override float DefaultDuration => 0.35f;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.RemoveEffect<EffectEquipSniper>(true);
    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {
        
    }
}

public class EffectShootSniper : MyEffect
{
    public override bool IsActiveEffect => true;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 1f;


    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            Player.SpineAnimator.SpineInstance.StateMachine.SetTrigger("shoot_gun");
            Game.SpawnProjectile(Player.Entity, "SniperBullet.prefab", "Sniper_bullet" + Game.FrameNumber.ToString(), Player.Entity.Position + new Vector2(0, 0.25f), AbilityDirection);
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/RifleShot.wav"), new() { Positional = true, Position = Entity.Position, Volume = 0.45f });

            Item_Instance gun = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "Sniper Rifle")
                {
                    gun = item;
                    break;
                }
            }

            if (gun != null)
            {

                gun.Durability -= 0.26f;

                if (Network.IsServer)
                {
                    if (gun.Durability <= 0)
                    {
                        Inventory.DestroyItem(gun);
                    }
                }
            }
        }
    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {

        Player.SetMouseIKEnabled(false);
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", false);
        if (Network.IsServer)
        {
            Player.CurrentZoomLevel.Set(1f);
        }

        if (Player.Mobile)
        {
            Player.DequipAllItems(typeof(EffectMushroom));
        }
    }
}