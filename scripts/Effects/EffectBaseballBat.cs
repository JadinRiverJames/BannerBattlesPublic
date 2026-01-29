using AO;

public class AbilityBaseballBat : MyAbility
{
    public override Type Effect => typeof(EffectSwingBaseballBat);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => Player.Mobile ? TargettingMode.Self : TargettingMode.CircleAOE;
    public override Type TargettingEffect => Player.Mobile ? null : typeof(EffectAimBaseballBat);
    public override float Cooldown => 0.25f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/BaseballBat.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;

        Item_Instance weapon = null;
        foreach (var item in Player.DefaultInventory.Items)
        {
            if (item != null && item.Definition.Name == "Baseball Bat")
            {
                weapon = item;
                break;
            }
        }

        if (weapon != null)
        {
            if (weapon.Durability <= 0)
            {
                return false;
            }
        }

        return true;
    }
}

public class AbilityEquipBaseballBat : MyAbility
{
    public override Type Effect => typeof(EffectEquipBaseballBat);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/BaseballBat.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class AbilityDequipBaseballBat : MyAbility
{
    public override Type Effect => typeof(EffectDequipBaseballBat);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/DequipBaseballBat.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class EffectAimBaseballBat : AimEffect
{
    public override bool IsActiveEffect => false;
    public override bool GetInterruptedByNewActiveEffects => true;
    public override bool BlockAbilityActivation => false;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!Player.HasEffect<EffectEquipBaseballBat>()) Player.AddEffect<EffectEquipBaseballBat>();
        Player.SetMouseIKEnabled(true);
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", true);
    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (interrupt)
        {
            Player.SetMouseIKEnabled(false);
            Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", false);
        }
    }
}

public class EffectEquipBaseballBat : MyEffect
{
    public override bool IsActiveEffect => false;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.DequipAllItems(typeof(EffectEquipBaseballBat));
        Player.SpineAnimator.SpineInstance.EnableSkin("weapons/baseball_bat");
        Player.SpineAnimator.SpineInstance.RefreshSkins();
    }

    public override void OnEffectUpdate()
    {

        if (Player.CurrentItemInHand != "Baseball Bat")
        {
            Player.RemoveEffect(this, true);
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (Player.HasEffect<EffectAimBaseballBat>()) Player.RemoveEffect<EffectAimBaseballBat>(true);
        Player.SetMouseIKEnabled(false);
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", false);

        Player.SpineAnimator.SpineInstance.DisableSkin("weapons/baseball_bat");
        Player.SpineAnimator.SpineInstance.RefreshSkins();
    }
}

public class EffectDequipBaseballBat : MyEffect
{
    public override bool IsActiveEffect => false;
    public override float DefaultDuration => 0.35f;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.RemoveEffect<EffectEquipBaseballBat>(true);
    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}

public class EffectSwingBaseballBat : MyEffect
{
    public override bool IsActiveEffect => true;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 0.583f;

    Vector2 target = Vector2.Zero;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            Player.SpineAnimator.SpineInstance.StateMachine.SetTrigger("melee");
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/ImpactBat.wav"), new() { Positional = true, Position = Entity.Position, Volume = 0.6f });
        }

        if (Player.Mobile)
        {
            foreach (var player in Scene.Components<MyPlayer>())
            {
                if (target == Vector2.Zero)
                {
                    if (Vector2.Distance(player.Position, Player.Position) <= 1.75f &&
                        player.PlayerRole != Player.PlayerRole &&
                        !player.IsDead &&
                        player.IsValidTarget)
                    {
                        target = player.Position;
                    }
                }
                else
                {
                    if (Vector2.Distance(player.Position, Player.Position) <= Vector2.Distance(Player.Position, target) &&
                        player.PlayerRole != Player.PlayerRole &&
                        !player.IsDead &&
                        player.IsValidTarget)
                    {
                        target = player.Position;
                    }
                }
            }

            if (target != Vector2.Zero)
            {
                Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", true);
                Player.SetAimTarget(target);
            }
        }
    }

    float timer = 0;
    bool hit = false;
    public override void OnEffectUpdate()
    {
        if (Network.IsServer)
        {
            if (!Player.Mobile)
            {
                timer += Time.DeltaTime;
                if (timer >= 0.083f && !hit)
                {
                    foreach (MyPlayer player in Scene.Components<MyPlayer>())
                    {
                        if (player.PlayerRole != Player.PlayerRole &&
                            !player.IsDead &&
                            Vector2.Distance(player.Position, Player.Position + AbilityDirection * AbilityMagnitude) <= 1.75f &&
                            player.IsValidTarget)
                        {
                            player.CallClient_CAddFlyingHitEffect((Player)player, player.CarriedFlag.Value.Alive() ? 40 : 30, Player);
                        }
                    }

                    foreach (Crate crate in Scene.Components<Crate>())
                    {
                        if (Vector2.Distance(crate.Position, Player.Position + AbilityDirection * AbilityMagnitude) <= 1.75f)
                        {
                            crate.CallClient_RemoteBreak(Player);
                        }
                    }
                    hit = true;
                }
            }

            // Mobile targetting
            if (Player.Mobile && target != Vector2.Zero)
            {
                timer += Time.DeltaTime;
                if (timer >= 0.083f && !hit)
                {
                    foreach (MyPlayer player in Scene.Components<MyPlayer>())
                    {
                        if (player.PlayerRole != Player.PlayerRole &&
                            !player.IsDead &&
                            Vector2.Distance(player.Position, target) <= 1.75f &&
                            player.IsValidTarget)
                        {
                            player.CallClient_CAddFlyingHitEffect((Player)player, player.CarriedFlag.Value.Alive() ? 40 : 30, Player);
                        }
                    }

                    foreach (Crate crate in Scene.Components<Crate>())
                    {
                        if (Vector2.Distance(crate.Position, Player.Position + AbilityDirection * AbilityMagnitude) <= 1.75f)
                        {
                            crate.CallClient_RemoteBreak(Player);
                        }
                    }
                    hit = true;
                }
            }
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        Item_Instance sword = null;
        foreach (var item in Player.DefaultInventory.Items)
        {
            if (item != null && item.Definition.Name == "Baseball Bat")
            {
                sword = item;
                break;
            }
        }

        if (sword != null)
        {

            sword.Durability -= 0.15f;

            if (Network.IsServer)
            {
                if (sword.Durability <= 0)
                {
                    sword.Durability = 0;
                }
            }
        }

        Player.SetMouseIKEnabled(false);
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", false);
    }
}
