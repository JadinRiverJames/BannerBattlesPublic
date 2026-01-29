using AO;

public class AbilityBeeCannon : MyAbility
{
    public override Type Effect => typeof(EffectShootBeeCannon);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => Player.Mobile ? TargettingMode.Self : TargettingMode.Line;
    public override Type TargettingEffect => Player.Mobile ? null : typeof(EffectAimBeeCannon);
    public override float Cooldown => 0.25f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/BeeCanon.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;

        Item_Instance weapon = null;
        foreach (var item in Player.DefaultInventory.Items)
        {
            if (item != null && item.Definition.Name == "Bee Cannon")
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

public class AbilityEquipBeeCannon : MyAbility
{
    public override Type Effect => typeof(EffectEquipBeeCannon);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/BeeCanon.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class AbilityDequipBeeCannon : MyAbility
{
    public override Type Effect => typeof(EffectDequipBeeCannon);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/DequipBeeCannon.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class EffectAimBeeCannon : AimEffect
{
    public override bool IsActiveEffect => false;
    public override bool GetInterruptedByNewActiveEffects => true;
    public override bool BlockAbilityActivation => false;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!Player.HasEffect<EffectEquipBeeCannon>()) Player.AddEffect<EffectEquipBeeCannon>();
        Player.SetMouseIKEnabled(true);
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", true);

        if (Player.IsLocal && Player.Mobile && Player.Level <= 3)
        {
            Player.InMobileTutorial = true;
        }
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

public class EffectEquipBeeCannon : MyEffect
{
    public override bool IsActiveEffect => false;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.DequipAllItems(typeof(EffectEquipBeeCannon));
        Player.SpineAnimator.SpineInstance.EnableSkin("weapons/beehive_launcher");
        Player.SpineAnimator.SpineInstance.RefreshSkins();

        if (Player.Mobile)
        {
            Player.SetMouseIKEnabled(true);
            Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", true);
        }
    }

    public override void OnEffectUpdate()
    {

        if (Player.CurrentItemInHand != "Bee Cannon")
        {
            Player.RemoveEffect(this, true);
        }

    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (Player.HasEffect<EffectAimBeeCannon>()) Player.RemoveEffect<EffectAimBeeCannon>(true);
        Player.SetMouseIKEnabled(false);
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", false);
        Player.SpineAnimator.SpineInstance.DisableSkin("weapons/beehive_launcher");
        Player.SpineAnimator.SpineInstance.RefreshSkins();
    }
}

public class EffectDequipBeeCannon : MyEffect
{
    public override bool IsActiveEffect => false;
    public override float DefaultDuration => 0.35f;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.RemoveEffect<EffectEquipBeeCannon>(true);
    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}

public class EffectShootBeeCannon : MyEffect
{
    public override bool IsActiveEffect => true;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 0.583f;

    Vector2 target = Vector2.Zero;
    public override void OnEffectStart(bool isDropIn)
    {
        //if (!Player.HasEffect<EffectEquipBeeCannon>()) Player.AddEffect<EffectEquipBeeCannon>();
        if (!isDropIn)
        {
            if (Player.Mobile)
            {
                foreach (var player in Scene.Components<MyPlayer>())
                {
                    if (target == Vector2.Zero)
                    {
                        if (Vector2.Distance(player.Position, Player.Position) <= 30f &&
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
                    Player.SetAimTarget(target);
                }
            }

            Player.SpineAnimator.SpineInstance.StateMachine.SetTrigger("shoot_gun");

        }
    }

    bool shoot;
    public override void OnEffectUpdate()
    {
        if (!shoot)
        {
            Game.SpawnProjectile(Player.Entity, "BeehiveBullet.prefab", "Beehive_Bullet" + Game.FrameNumber.ToString(), Player.Entity.Position + new Vector2(0, 0.25f), Player.Mobile ? (target == Vector2.Zero ? (Player.GetFacingDirection() ? Vector2.Right.Normalized : Vector2.Left.Normalized) : (target - Player.Entity.Position).Normalized) : AbilityDirection);
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/rpg_shot.wav"), new() { Positional = true, Position = Entity.Position });

            Item_Instance gun = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "Bee Cannon")
                {
                    gun = item;
                    break;
                }
            }

            if (gun != null)
            {
                gun.Durability -= 0.5f;

                if (Network.IsServer)
                {
                    if (gun.Durability <= 0)
                    {
                        gun.Durability = 0;
                    }
                }
            }
            shoot = true;
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (!Player.Mobile && !interrupt)
        {
            Player.CurrentTargettingAbility = Ability;
            Player.TargettingEffect = Player.AddEffectCommon(Player, Player.CurrentTargettingAbility.TargettingEffect, null, e =>
            {
                e.Ability = Ability;
            });
        }

        //Player.SetMouseIKEnabled(false);
        //Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", false);
    }
}
