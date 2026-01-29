using AO;

public class AbilityRaygun : MyAbility
{
    public override Type Effect => typeof(EffectShootRaygun);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => Player.Mobile ? TargettingMode.Self : TargettingMode.Line;
    public override Type TargettingEffect => Player.Mobile ? null : typeof(EffectAimRaygun);
    public override float Cooldown => 0.35f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/Raygun.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;

        Item_Instance weapon = null;
        foreach (var item in Player.DefaultInventory.Items)
        {
            if (item != null && item.Definition.Name == "Raygun")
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

public class AbilityEquipRaygun : MyAbility
{
    public override Type Effect => typeof(EffectEquipRaygun);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/Raygun.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class AbilityDequipRaygun : MyAbility
{
    public override Type Effect => typeof(EffectDequipRaygun);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/DequipRaygun.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class EffectAimRaygun : AimEffect
{
    public override bool IsActiveEffect => false;
    public override bool GetInterruptedByNewActiveEffects => true;
    public override bool BlockAbilityActivation => false;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!Player.HasEffect<EffectEquipRaygun>()) Player.AddEffect<EffectEquipRaygun>();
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

public class EffectEquipRaygun : MyEffect
{
    public override bool IsActiveEffect => false;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.DequipAllItems(typeof(EffectEquipRaygun));
        Player.SpineAnimator.SpineInstance.EnableSkin("weapons/ray_gun");
        Player.SpineAnimator.SpineInstance.RefreshSkins();

        if (Player.Mobile)
        {
            Player.SetMouseIKEnabled(true);
            Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", true);
        }
    }

    public override void OnEffectUpdate()
    {

        if (Player.CurrentItemInHand != "Raygun")
        {
            Player.RemoveEffect(this, true);
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (Player.HasEffect<EffectAimRaygun>()) Player.RemoveEffect<EffectAimRaygun>(true);
        Player.SetMouseIKEnabled(false);
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", false);
        Player.SpineAnimator.SpineInstance.DisableSkin("weapons/ray_gun");
        Player.SpineAnimator.SpineInstance.RefreshSkins();
    }
}

public class EffectDequipRaygun : MyEffect
{
    public override bool IsActiveEffect => false;
    public override float DefaultDuration => 0.35f;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.RemoveEffect<EffectEquipRaygun>(true);
    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}

public class EffectShootRaygun : MyEffect
{
    public override bool IsActiveEffect => true;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 0.25f;

    Vector2 target = Vector2.Zero;

    public override void OnEffectStart(bool isDropIn)
    {
        //if (!Player.HasEffect<EffectEquipRaygun>()) Player.AddEffect<EffectEquipRaygun>();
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
            Game.SpawnProjectile(Player.Entity, "RaygunBullet.prefab", "Raygun_bullet" + Game.FrameNumber.ToString(), Player.Entity.Position + new Vector2(0, 0.25f), Player.Mobile ? (target == Vector2.Zero ? (Player.GetFacingDirection() ? Vector2.Right.Normalized : Vector2.Left.Normalized) : (target - Player.Entity.Position).Normalized) : AbilityDirection);
            //SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/RaygunShot.wav"), new() { Positional = true, Position = Entity.Position });

            Item_Instance gun = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "Raygun")
                {
                    gun = item;
                    break;
                }
            }

            if (gun != null)
            {
                gun.Durability -= 0.15f;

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

        if (!Player.Mobile)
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

public class EffectHitRaygun : MyEffect
{
    public override bool IsActiveEffect => false;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 0.25f;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            Entity VFX = Entity.Instantiate(Assets.GetAsset<Prefab>("LightningStrikePrefab.prefab"));
            VFX.Position = Player.Position;
        }
        if (Network.IsServer)
        {
            Player.CallClient_CAddHitEffect((Player)Player, 35, Caster);

            foreach (MyPlayer p in Scene.Components<MyPlayer>())
            {
                if (!p.IsDead &&
                    p.PlayerRole == Player.PlayerRole &&
                    Vector2.Distance(p.Position, Player.Position) <= 6 &&
                    p != Player)
                {
                    p.CallClient_CChainLightning((Player)p, (Player)Caster);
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

public class EffectRaygunChained : MyEffect
{
    public override bool IsActiveEffect => false;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 0.25f;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            Entity VFX = Entity.Instantiate(Assets.GetAsset<Prefab>("LightningStrikePrefab.prefab"));
            VFX.Position = Player.Position;
        }
        if (Network.IsServer)
        {
            Player.CallClient_CAddHitEffect((Player)Player, 35, Caster);
        }
    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}
