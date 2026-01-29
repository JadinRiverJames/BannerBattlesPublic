using AO;

public class AbilityAirStrike : MyAbility
{
    public override Type Effect => typeof(EffectAirStrike);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => Player.Mobile ? TargettingMode.PointAndClick : TargettingMode.CircleAOE;
    public override Type TargettingEffect => typeof(EffectAimAirStrike);
    public override float Cooldown => 1f;
    public override float MaxDistance => 30f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/Remote.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        if (Player.TryGetItem("Air_Strike") == null) return false;
        return true;
    }
}

public class AbilityEquipAirStrike : MyAbility
{
    public override Type Effect => typeof(EffectEquipAirStrike);
    public override bool MonitorEffectDuration => true;
    public override TargettingMode TargettingMode => TargettingMode.Self;
    public override float Cooldown => 1f;
    public override float MaxDistance => 2f;
    public override Texture Icon => Assets.GetAsset<Texture>("AbilityIcons/Remote.png");

    public override bool CanUse()
    {
        if (!base.CanUse()) return false;
        if (Player.PlayerRole == PlayerRole.Spectator) return false;
        return true;
    }
}

public class EffectEquipAirStrike : MyEffect
{
    public override bool IsActiveEffect => false;
    public override float DefaultDuration => 0.35f;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.DequipAllItems(typeof(EffectEquipAirStrike));
    }

    bool aim = false;
    public override void OnEffectUpdate()
    {
        if (Player.Mobile)
        {
            if (ElapsedTime >= 0.1f && !aim)
            {
                Player.TryLocalSetCurrentTargettingAbility(Player.GetAbility<AbilityAirStrike>(), -1);
                aim = true;
            }
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}

public class EffectAimAirStrike : AimEffect
{
    public override bool IsActiveEffect => false;
    public override bool GetInterruptedByNewActiveEffects => true;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.DequipAllItems(typeof(EffectAimAirStrike));
        if (Network.IsServer)
        {
            Player.CurrentZoomLevel.Set(5f);
        }
        if (!isDropIn)
        {
            Player.SpineAnimator.SpineInstance.EnableSkin("weapons/remote");
            Player.SpineAnimator.SpineInstance.RefreshSkins();
        }
    }

    public override void OnEffectUpdate()
    {
        Item_Instance remote = null;
        foreach (var item in Player.DefaultInventory.Items)
        {
            if (item != null && item.Definition.Name == "Air Strike")
            {
                remote = item;
                break;
            }
        }

        if (remote == null)
        {
            Player.RemoveEffect(this, true);
            return;
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        Player.SpineAnimator.SpineInstance.DisableSkin("weapons/remote");
        Player.SpineAnimator.SpineInstance.RefreshSkins();

        if (Network.IsServer && interrupt)
        {
            Player.CurrentZoomLevel.Set(1f);
        }
    }
}

public class EffectAirStrike : MyEffect
{
    public override bool IsActiveEffect => true;
    public override bool FreezePlayer => true;
    public override bool BlockAbilityActivation => true;
    public override bool IsValidTarget => false;

    public override float DefaultDuration => 5f;

    Entity jet;

    List<Vector2> targets = new List<Vector2>();

    Vector2 clickedPos;

    public override void OnEffectStart(bool isDropIn)
    {
        Random rng = new Random(GameManager.Instance.GameSeed);

        if (Network.IsServer)
        {
            GameManager.Instance.GameSeed.Set(GameManager.Instance.GameSeed + 1);
            Item_Instance remote = null;
            foreach (var item in Player.DefaultInventory.Items)
            {
                if (item != null && item.Definition.Name == "Air Strike")
                {
                    remote = item;
                    break;
                }
            }

            if (remote != null)
            {
                Inventory.DestroyItem(remote);
            }
        }

        clickedPos = Player.Position + AbilityDirection * AbilityMagnitude;

        Player.SpineAnimator.SpineInstance.EnableSkin("weapons/remote");
        Player.SpineAnimator.SpineInstance.RefreshSkins();

        Player.SpineAnimator.SpineInstance.StateMachine.SetTrigger("remote");

        if (!isDropIn)
        {
            // spawn jet
            jet = References.Instance.CapyJet.Instantiate();
            jet.Position = new Vector2(GameManager.Instance.JetSpawn.Position.X, clickedPos.Y);
            jet.GetComponent<CapyJet>().YCoord = clickedPos.Y;
        }

        // pick positions and spawn missles
        for (int i = 0; i < 5; i++)
        {
            var myTarget = new Vector2(clickedPos.X + (rng.Next(-100, 100) * 0.025f), clickedPos.Y + (rng.Next(-100, 100) * 0.025f));
            targets.Add(myTarget);
            // spawn target
            var target = References.Instance.TargetIndicator.Instantiate();
            target.Position = myTarget;
        }
    }

    float timer = 0f;
    bool missles;
    bool strike;
    bool zoomed;
    public override void OnEffectUpdate()
    {
        //if (Network.IsServer)
        //{
        timer += Time.DeltaTime;
        if (timer >= 1f && !missles)
        {            
            foreach (var target in targets)
            {
                var missle = References.Instance.AirstrikeMissle.Instantiate();
                missle.Position = new Vector2(GameManager.Instance.JetSpawn.Position.X, target.Y + 10f);
                missle.GetComponent<AirStrikeMissle>().StrikeCoord = target;
            }

            missles = true;
        }

        if (Network.IsServer && !strike && timer >= 2f)
        {
            //foreach (var target in targets)
            //{
                foreach (MyPlayer player in Scene.Components<MyPlayer>())
                {
                    if (player.PlayerRole != Player.PlayerRole &&
                        !player.IsDead &&
                        Vector2.Distance(player.Position, clickedPos) <= 5f &&
                        player.IsValidTarget)
                    {
                        player.CallClient_CAddHitEffect((Player)player, 150, Player);
                    }
                }
            //}
            strike = true;
        }

        if (Network.IsClient)
        {
            if (!strike && timer >= 2)
            {              
                SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/explosion_missle.wav"), new() { Positional = true, Position = clickedPos });
                strike = true;
            }
        }

        if (Network.IsServer &&
            timer >= 4f && !zoomed)
        {
            Player.CurrentZoomLevel.Set(1f);
            zoomed = true;
        }
        // }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        Player.SpineAnimator.SpineInstance.DisableSkin("weapons/remote");
        Player.SpineAnimator.SpineInstance.RefreshSkins();

        if (Network.IsServer && interrupt)
        {
            Player.CurrentZoomLevel.Set(1f);
        }
    }
}