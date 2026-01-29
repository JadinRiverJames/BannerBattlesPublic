using AO;

public class AbilityPunch : MyAbility
{
    public override Type Effect => typeof(EffectPunch);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => Player.Mobile ? TargettingMode.Self : TargettingMode.CircleAOE;
    public override Type TargettingEffect => Player.Mobile ? null : typeof(EffectAimPunch);
    public override float Cooldown => 0.25f;
    public override float MaxDistance => 1.5f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/PunchIcon.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class EffectAimPunch : AimEffect
{
    public override bool IsActiveEffect => false;
    public override bool GetInterruptedByNewActiveEffects => true;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.SetMouseIKEnabled(true);
        //Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", true);
    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (interrupt)
        {
            Player.SetMouseIKEnabled(false);
        }
    }
}

public class EffectPunch : MyEffect
{
    public override bool IsActiveEffect => true;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 0.766f;

    Vector2 target = Vector2.Zero;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            Player.SpineAnimator.SpineInstance.StateMachine.SetTrigger("punch_mIK");
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/punch.wav"), new() { Positional = true, Position = Entity.Position });
        }

        if (Player.Mobile)
        {
            foreach (var player in Scene.Components<MyPlayer>())
            {
                if (target == Vector2.Zero)
                {
                    if (Vector2.Distance(player.Position, Player.Position) <= 1.5 &&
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
    }

    float timer = 0;
    bool hit = false;
    public override void OnEffectUpdate()
    {
        if (Network.IsServer)
        {
            timer += Time.DeltaTime;
            if (timer >= 0.083f && !hit)
            {
                if (!Player.Mobile)
                {
                    foreach (MyPlayer player in Scene.Components<MyPlayer>())
                    {
                        if (player.PlayerRole != Player.PlayerRole &&
                            !player.IsDead &&
                            Vector2.Distance(player.Position, Player.Position + AbilityDirection * AbilityMagnitude) <= 1.5f &&
                            player.IsValidTarget)
                        {
                            player.CallClient_CAddHitEffect((Player)player, player.CarriedFlag.Value.Alive() ? 20 : 15, Player);
                        }
                    }

                    foreach (Crate crate in Scene.Components<Crate>())
                    {
                        if (Vector2.Distance(crate.Position, Player.Position + AbilityDirection * AbilityMagnitude) <= 1.5f)
                        {
                            crate.CallClient_RemoteBreak(Player);
                        }
                    }

                }

                // Mobile targetting
                if (Player.Mobile && target != Vector2.Zero)
                {
                    foreach (MyPlayer player in Scene.Components<MyPlayer>())
                    {
                        if (player.PlayerRole != Player.PlayerRole &&
                            !player.IsDead &&
                            Vector2.Distance(player.Position, target) <= 1.5f &&
                            player.IsValidTarget)
                        {
                            player.CallClient_CAddHitEffect((Player)player, player.CarriedFlag.Value.Alive() ? 20 : 15, Player);
                        }
                    }

                    foreach (Crate crate in Scene.Components<Crate>())
                    {
                        if (Vector2.Distance(crate.Position, Player.Position + AbilityDirection * AbilityMagnitude) <= 1.5f)
                        {
                            crate.CallClient_RemoteBreak(Player);
                        }
                    }
                }
                hit = true;
            }

        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        Player.SetMouseIKEnabled(false);
        //Player.SpineAnimator.SpineInstance.StateMachine.SetBool("mIK", false);
    }
}