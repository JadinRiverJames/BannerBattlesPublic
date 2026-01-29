using AO;

public class AbilityBalloonSword : MyAbility
{
    public override Type Effect => typeof(EffectSwingBalloonSword);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => Player.Mobile ? TargettingMode.Self : TargettingMode.CircleAOE;
    public override Type TargettingEffect => Player.Mobile ? null : typeof(EffectAimBalloonSword);
    public override float Cooldown => 0.25f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/BalloonSword.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class AbilityEquipBalloonSword : MyAbility
{
    public override Type Effect => typeof(EffectEquipBalloonSword);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/BalloonSword.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }

}

public class AbilityDequipBalloonSword : MyAbility
{
    public override Type Effect => typeof(EffectDequipBalloonSword);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/DequipBalloonSword.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class EffectAimBalloonSword : AimEffect
{
    public override bool IsActiveEffect => false;
    public override bool GetInterruptedByNewActiveEffects => true;
    public override bool BlockAbilityActivation => false;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!Player.HasEffect<EffectEquipBalloonSword>()) Player.AddEffect<EffectEquipBalloonSword>();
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

public class EffectEquipBalloonSword : MyEffect
{
    public override bool IsActiveEffect => false;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.DequipAllItems(typeof(EffectEquipBalloonSword));
        Player.SpineAnimator.SpineInstance.EnableSkin("weapons/balloon_sword");
        Player.SpineAnimator.SpineInstance.RefreshSkins();
    }

    public override void OnEffectUpdate()
    {

        if (Player.CurrentItemInHand != "Balloon Sword")
        {
            Player.RemoveEffect(this, true);
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (Player.HasEffect<EffectAimBalloonSword>()) Player.RemoveEffect<EffectAimBalloonSword>(true);
        Player.SetMouseIKEnabled(false);
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", false);

        Player.SpineAnimator.SpineInstance.DisableSkin("weapons/balloon_sword");
        Player.SpineAnimator.SpineInstance.RefreshSkins();
    }
}

public class EffectDequipBalloonSword : MyEffect
{
    public override bool IsActiveEffect => false;
    public override float DefaultDuration => 0.35f;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.RemoveEffect<EffectEquipBalloonSword>(true);
    }

    public override void OnEffectUpdate()
    {
       
    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}

public class EffectSwingBalloonSword : MyEffect
{
    public override bool IsActiveEffect => true;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 0.583f;

    public Vector2 target = Vector2.Zero;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            Player.SpineAnimator.SpineInstance.StateMachine.SetTrigger("melee");
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/balloon_sword.wav"), new() { Positional = true, Position = Entity.Position });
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
            // Normal targetting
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
                            player.CallClient_CAddHitEffect((Player)player, player.CarriedFlag.Value.Alive() ? 25 : 20, Player);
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
                            player.CallClient_CAddHitEffect((Player)player, player.CarriedFlag.Value.Alive() ? 25 : 20, Player);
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
            if (item != null && item.Definition.Name == "Balloon Sword")
            {
                sword = item;
                break;
            }
        }

        if (sword != null)
        {

            sword.Durability -= 0.1f;

            if (Network.IsServer)
            {
                if (sword.Durability <= 0)
                {
                    Inventory.DestroyItem(sword);
                }
            }
        }

        Player.SetMouseIKEnabled(false);
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", false);
    }
}
