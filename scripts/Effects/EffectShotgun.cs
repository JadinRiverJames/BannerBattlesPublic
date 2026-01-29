using AO;

public class AbilityShotgun : MyAbility
{
    public override Type Effect => typeof(EffectShootShotgun);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => Player.Mobile ? TargettingMode.Self : TargettingMode.Line;
    public override Type TargettingEffect => Player.Mobile ? null : typeof(EffectAimShotgun);
    public override float Cooldown => 0;
    public override float MaxDistance => 10f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/Shotgun.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class AbilityEquipShotgun : MyAbility
{
    public override Type Effect => typeof(EffectEquipShotgun);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/Shotgun.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class AbilityDequipShotgun : MyAbility
{
    public override Type Effect => typeof(EffectDequipShotgun);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/DequipShotgun.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class EffectAimShotgun : AimEffect
{
    public override bool IsActiveEffect => false;
    public override bool GetInterruptedByNewActiveEffects => true;
    public override bool BlockAbilityActivation => false;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!Player.HasEffect<EffectEquipShotgun>()) Player.AddEffect<EffectEquipShotgun>();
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

public class EffectEquipShotgun : MyEffect
{
    public override bool IsActiveEffect => false;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.DequipAllItems(typeof(EffectEquipShotgun));
        Player.SpineAnimator.SpineInstance.EnableSkin("weapons/shotgun");
        Player.SpineAnimator.SpineInstance.RefreshSkins();

        if (Player.Mobile)
        {
            Player.SetMouseIKEnabled(true);
            Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", true);
        }
    }

    public override void OnEffectUpdate()
    {

        if (Player.CurrentItemInHand != "Shotgun")
        {
            Player.RemoveEffect(this, true);
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (Player.HasEffect<EffectAimShotgun>()) Player.RemoveEffect<EffectAimShotgun>(true);
        Player.SetMouseIKEnabled(false);
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", false);
        Player.SpineAnimator.SpineInstance.DisableSkin("weapons/shotgun");
        Player.SpineAnimator.SpineInstance.RefreshSkins();
    }
}

public class EffectDequipShotgun : MyEffect
{
    public override bool IsActiveEffect => false;
    public override float DefaultDuration => 0.35f;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.RemoveEffect<EffectEquipShotgun>(true);
    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}

public class EffectShootShotgun : MyEffect
{
    public override bool IsActiveEffect => true;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 0.225f;

    Vector2 target = Vector2.Zero;
    Random rng = new Random(GameManager.Instance.GameSeed); 
    public override void OnEffectStart(bool isDropIn)
    {
        if (Network.IsServer)
        {
            GameManager.Instance.GameSeed.Set(GameManager.Instance.GameSeed + 1);
        }
       // if (!Player.HasEffect<EffectEquipShotgun>()) Player.AddEffect<EffectEquipShotgun>();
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
    int i = 0;
    public override void OnEffectUpdate()
    {
        if (!shoot)
        {
            //SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/rifle_shot.wav"), new() { Positional = true, Position = Entity.Position, Volume = 0.65f });
            Item_Instance gun = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "Shotgun")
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
                        Inventory.DestroyItem(gun);
                    }
                }
            }
            shoot = true;
        }

        if (i < 5)
        {
            Vector2 curDirection = (Player.Mobile ? (target == Vector2.Zero ? (Player.GetFacingDirection() ? Vector2.Right.Normalized : Vector2.Left.Normalized) : (target - Player.Entity.Position).Normalized) : AbilityDirection);
            Game.SpawnProjectile(Player.Entity, "ShotgunBullet.prefab", "Shotgun_bullet" + i + Game.FrameNumber.ToString(), Player.Entity.Position + new Vector2(0, 0.25f), curDirection + (new Vector2(rng.Next(-10, 10) * 0.01f, rng.Next(-10, 10) * 0.01f)));
            i++;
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
