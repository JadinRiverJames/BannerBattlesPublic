using AO;

public class AbilityAssaultRifle : MyAbility
{
    public override Type Effect => typeof(EffectShootAssaultRifle);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => Player.Mobile ? TargettingMode.Self : TargettingMode.Line;
    public override Type TargettingEffect => Player.Mobile ? null : typeof(EffectAimAssaultRifle);
    public override float Cooldown => 0;
    public override float MaxDistance => 10f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/AssaultRifle.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class AbilityEquipAssaultRifle : MyAbility
{
    public override Type Effect => typeof(EffectEquipAssaultRifle);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/AssaultRifle.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class AbilityDequipAssaultRifle : MyAbility
{
    public override Type Effect => typeof(EffectDequipAssaultRifle);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/DequipAssaultRifle.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class EffectAimAssaultRifle : AimEffect
{
    public override bool IsActiveEffect => false;
    public override bool GetInterruptedByNewActiveEffects => true;
    public override bool BlockAbilityActivation => false;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!Player.HasEffect<EffectEquipAssaultRifle>()) Player.AddEffect<EffectEquipAssaultRifle>();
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

public class EffectEquipAssaultRifle : MyEffect
{
    public override bool IsActiveEffect => false;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.DequipAllItems(typeof(EffectEquipAssaultRifle));
        Player.SpineAnimator.SpineInstance.EnableSkin("weapons/assault_rifle");
        Player.SpineAnimator.SpineInstance.RefreshSkins();

        if (Player.Mobile)
        {
            Player.SetMouseIKEnabled(true);
            Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", true);
        }
    }

    public override void OnEffectUpdate()
    {

        if (Player.CurrentItemInHand != "Assault Rifle")
        {
            Player.RemoveEffect(this, true);
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (Player.HasEffect<EffectAimAssaultRifle>()) Player.RemoveEffect<EffectAimAssaultRifle>(true);
        Player.SetMouseIKEnabled(false);
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", false);
        Player.SpineAnimator.SpineInstance.DisableSkin("weapons/assault_rifle");
        Player.SpineAnimator.SpineInstance.RefreshSkins();
    }
}

public class EffectDequipAssaultRifle : MyEffect
{
    public override bool IsActiveEffect => false;
    public override float DefaultDuration => 0.35f;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.RemoveEffect<EffectEquipAssaultRifle>(true);
    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}

public class EffectShootAssaultRifle : MyEffect
{
    public override bool IsActiveEffect => true;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 0.225f;

    Vector2 target = Vector2.Zero;
    public override void OnEffectStart(bool isDropIn)
    {
        //if (!Player.HasEffect<EffectEquipAssaultRifle>()) Player.AddEffect<EffectEquipAssaultRifle>();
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
            Game.SpawnProjectile(Player.Entity, "AssaultBullet.prefab", "AssaultRifle_bullet" + Game.FrameNumber.ToString(), Player.Entity.Position + new Vector2(0, 0.25f), Player.Mobile ? (target == Vector2.Zero ? (Player.GetFacingDirection() ? Vector2.Right.Normalized : Vector2.Left.Normalized) : (target - Player.Entity.Position).Normalized) : AbilityDirection);
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/rifle_shot.wav"), new() { Positional = true, Position = Entity.Position, Volume = 0.45f });

            Item_Instance gun = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "Assault Rifle")
                {
                    gun = item;
                    break;
                }
            }

            if (gun != null)
            {
                gun.Durability -= 0.03125f;

                if (Network.IsServer)
                {
                    if (gun.Durability <= 0)
                    {
                        Inventory.DestroyItem(gun);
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
        };
    }
}
