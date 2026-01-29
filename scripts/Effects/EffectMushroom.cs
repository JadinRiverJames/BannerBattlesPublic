using AO;

public class AbilityMushroom : MyAbility
{
    public override Type Effect => typeof(EffectMushroomStart);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("ItemIcons/Mushroom.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        if (Player.TryGetItem("Mushroom") == null) return false;
        return true;
    }
}

public class AbilityMushroomBat : MyAbility
{
    public override Type Effect => typeof(EffectSwingMushroomBat);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.FiniteLine;
    public override Type TargettingEffect => typeof(EffectAimMushroomBat);
    public override float Cooldown => 3f;
    public override float MaxDistance => 6f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/BaseballBat.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        if (!Player.HasEffect<EffectMushroom>()) return false;
        return true;
    }
}


public class EffectMushroomStart : MyEffect
{
    public override bool IsActiveEffect => true;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 2.5f;

    public override bool FreezePlayer => true;
    public override bool IsValidTarget => false;


    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {          
            Player.SpineAnimator.SpineInstance.StateMachine.SetTrigger("grow");
        }
        if (Network.IsServer)
        {
            Player.ScaleMod = 3f;
        }
        Player.DequipAllItems(typeof(EffectMushroomStart));
        SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/mushroom_grow.wav"), new() { Positional = true, Position = Entity.Position });
    }

    public override void OnEffectUpdate()
    {
        Player.CScaleMod = Util.Lerp(1f, 3f, DurationProgress01);
    }

    public override void OnEffectEnd(bool interrupt)
    {
        Player.AddEffect<EffectMushroom>();
    }
}

public class EffectMushroom : MyEffect
{
    public override bool IsActiveEffect => false;

    public override bool BlockAbilityActivation => true;

    public override bool FreezePlayer => false;

    public override float DefaultDuration => 30.1f;
    public override bool IsValidTarget => false;

    public override List<Type> AbilityWhitelist { get; } = new List<Type>() { typeof(AbilityMushroomBat) };

    public override void OnEffectStart(bool isDropIn)
    {
        Player.SpineAnimator.OnEvent += OnSpineEvent;
        Player.SpineAnimator.SpineInstance.EnableSkin("weapons/baseball_bat");
        Player.SpineAnimator.SpineInstance.RefreshSkins();
    }

    private void OnSpineEvent(string evnt)
    {
        if (Network.IsClient)
        {
            if (evnt == "footstep")
            {
                // spawn crater and shake screen
                var crater = References.Instance.MushCrater.Instantiate();
                var rng = new Random();
                crater.Position = Player.SpineAnimator.GetBonePosition("Jump") + new Vector2(rng.Next(-10, 10) * 0.05f, rng.Next(-5, 10) * 0.05f + 0.2f);
                crater.Rotation = 0f;
                Player.ShakeScreen(0.2f, 0.2f);
                SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/mushroom_step2.wav"), new() { Positional = true, Position = Entity.Position, Volume = 0.35f });
            }
        }
    }

    public override void OnEffectUpdate()
    {
        Item_Instance mushroom = null;
        foreach (var item in Player.DefaultInventory.Items)
        {
            if (item != null && item.Definition.Name == "Mushroom")
            {
                mushroom = item;
                break;
            }
        }

        if (mushroom != null)
        {
            mushroom.Durability -= Time.DeltaTime / 30.0f;
            if (Network.IsServer)
            {
                if (mushroom.Durability <= 0)
                {
                    Inventory.DestroyItem(mushroom);
                }
            }
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        Player.SpineAnimator.OnEvent -= OnSpineEvent;
        Player.SpineAnimator.SpineInstance.DisableSkin("weapons/baseball_bat");
        Player.SpineAnimator.SpineInstance.RefreshSkins();
        Player.AddEffect<EffectMushroomEnd>();        
    }
}

public class EffectMushroomEnd : MyEffect
{
    public override bool IsActiveEffect => true;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 2.5f;

    public override bool FreezePlayer => true;
    public override bool IsValidTarget => false;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            Player.SpineAnimator.SpineInstance.StateMachine.SetTrigger("shrink");
        }
        if (Network.IsServer)
        {
            Player.ScaleMod = 1f;
        }
    }

    public override void OnEffectUpdate()
    {
        Player.CScaleMod = Util.Lerp(3f, 1f, DurationProgress01);
    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}

public class EffectAimMushroomBat : MyEffect
{
    public override bool IsActiveEffect => false;
    public override List<Type> AbilityWhitelist { get; } = new List<Type>() { typeof(AbilityMushroomBat) };
    public override bool GetInterruptedByNewActiveEffects => true;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.SetMouseIKEnabled(true);
    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}

public class EffectSwingMushroomBat : MyEffect
{
    public override bool IsActiveEffect => true;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 0.96778f;


    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            Player.SpineAnimator.SpineInstance.StateMachine.SetTrigger("smash");
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/Whoosh.wav"), new() { Positional = true, Position = Entity.Position });
        }
        Player.SpineAnimator.OnEvent += OnSpineEvent;
    }

    private void OnSpineEvent(string evnt)
    {
        if (evnt == "Attack")
        {
            if (Network.IsClient)
            {
                // spawn crater and shake screen
                var crater = References.Instance.MushBatCrater.Instantiate();
                crater.Position = Player.Position + AbilityDirection * Ability.MaxDistance;
                Player.ShakeScreen(0.2f, 0.5f);
                SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/bat_smash2.wav"), new() { Positional = true, Position = Entity.Position, Volume = 0.8f });
            }
            if (Network.IsServer)
            {
                foreach (MyPlayer player in Scene.Components<MyPlayer>())
                {
                    if (player.PlayerRole != Player.PlayerRole &&
                        !player.IsDead &&
                        Vector2.Distance(player.Position, Player.Position + (AbilityDirection * Ability.MaxDistance)) <= 3f &&
                        player.IsValidTarget)
                    {
                        player.CallClient_CAddHitEffect((Player)player, 150, Player);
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
        Player.SpineAnimator.OnEvent -= OnSpineEvent;
        Player.SetMouseIKEnabled(false);
    }
}
