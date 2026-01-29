using AO;

public class AbilityChickenSword : MyAbility
{
    public override Type Effect => typeof(EffectSwingChickenSword);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => Player.Mobile ? TargettingMode.Self : TargettingMode.CircleAOE;
    public override Type TargettingEffect => Player.Mobile ? null : typeof(EffectAimChickenSword);
    public override float Cooldown => 0.25f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/ChickenSword.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;

        Item_Instance sword = null;
        foreach (var item in Player.DefaultInventory.Items)
        {
            if (item != null && item.Definition.Name == "Chicken Sword")
            {
                sword = item;
                break;
            }
        }

        if (sword != null)
        {
            if (sword.Durability <= 0)
            {
                return false;
            }
        }

        return true;
    }
}

public class AbilityEquipChickenSword : MyAbility
{
    public override Type Effect => typeof(EffectEquipChickenSword);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/ChickenSword.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class AbilityDequipChickenSword : MyAbility
{
    public override Type Effect => typeof(EffectDequipChickenSword);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/DequipChickenSword.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class EffectAimChickenSword : AimEffect
{
    public override bool IsActiveEffect => false;
    public override bool GetInterruptedByNewActiveEffects => true;
    public override bool BlockAbilityActivation => false;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!Player.HasEffect<EffectEquipChickenSword>()) Player.AddEffect<EffectEquipChickenSword>();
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

public class EffectEquipChickenSword : MyEffect
{
    public override bool IsActiveEffect => false;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.DequipAllItems(typeof(EffectEquipChickenSword));
        Player.SpineAnimator.SpineInstance.EnableSkin("weapons/chicken");
        Player.SpineAnimator.SpineInstance.RefreshSkins();
    }

    public override void OnEffectUpdate()
    {

        if (Player.CurrentItemInHand != "Chicken Sword")
        {
            Player.RemoveEffect(this, true);
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (Player.HasEffect<EffectAimChickenSword>()) Player.RemoveEffect<EffectAimChickenSword>(true);
        Player.SetMouseIKEnabled(false);
        Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", false);

        Player.SpineAnimator.SpineInstance.DisableSkin("weapons/chicken");
        Player.SpineAnimator.SpineInstance.RefreshSkins();
    }
}

public class EffectDequipChickenSword : MyEffect
{
    public override bool IsActiveEffect => false;
    public override float DefaultDuration => 0.35f;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.RemoveEffect<EffectEquipChickenSword>(true);
    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}

public class EffectSwingChickenSword : MyEffect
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
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/chicken_2_bwak_02.wav"), new() { Positional = true, Position = Entity.Position });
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
                            player.CallClient_CAddChickenEffect((Player)player, Player);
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
                            player.CallClient_CAddChickenEffect((Player)player, Player);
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
            if (item != null && item.Definition.Name == "Chicken Sword")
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

public class EffectChicken : MyEffect
{
    public override bool IsActiveEffect => true;
    public override bool FreezePlayer => false;
    public override bool IsValidTarget => false;
    public override float DefaultDuration => 5f;
    public override bool BlockAbilityActivation => true;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            var smoke = Assets.GetAsset<Prefab>("SlowSmokePoof.prefab").Instantiate();
            smoke.Scale = new Vector2(1.5f, 1.5f);
            smoke.Position = Player.Position + new Vector2(0, 0);
            Player.AddInvisibilityReason(nameof(EffectChicken));
            Player.SetWorldOverrideSkeleton("Chicken");
        }

        Player.DequipAllItems(typeof(EffectChicken));

        if (Network.IsServer)
        {
            if (Player.CarriedFlag.Value.Alive())
            {
                Player.CarriedFlag.Value.GetComponent<Flag>().Drop();
            }
        }

        //Player.SetWorldOverrideSkeleton("Chicken");

    }

    public override void OnEffectEnd(bool interrupt)
    {
        var smoke = Assets.GetAsset<Prefab>("SlowSmokePoof.prefab").Instantiate();
        smoke.Scale = new Vector2(1.5f, 1.5f);
        smoke.Position = Player.Position + new Vector2(0, 0);
        Player.RemoveInvisibilityReason(nameof(EffectChicken));
        Player.RemoveWorldOverrideSkeleton();

        // deal some damage here too
        if (Network.IsServer)
        {
            Player.CurrentHealth -= 35;
        }
    }

    public override void OnEffectUpdate()
    {
        if (Player.IsLocal)
        {
            using var _ = UI.PUSH_LAYER(200);

            var rtRect = UI.ScreenRect.CutBottom(350).Offset(0, 0);

            var rts = GameManager.Instance.GetTextSettingsColor(40, new Vector4(1, 1, 1, 1), 0f, null);
            UI.TextAsync(rtRect, "Chicken for: " + ((int)DurationRemaining).ToString(), rts);

        }
    }
}

