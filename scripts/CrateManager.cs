using AO;
using System;

public partial class CrateManager : Component
{
    public float Timer;
    [Serialized] public float CratesToSpawnPerTick = 10;

    public List<int> CrateList = new List<int>();

    public static CrateManager _instance;
    public static CrateManager Instance
    {
        get
        {
            if (_instance.Alive() == false)
            {
                foreach (var c in Scene.Components<CrateManager>())
                {
                    _instance = c;
                    _instance.Awaken();
                    break;
                }
            }
            return _instance;
        }
    }

    public override void Update()
    {
        base.Update();
        if (Network.IsServer)
        {
            Timer += Time.DeltaTime;
            if (GameManager.Instance.State == GameState.Round &&
                Timer >= 60f)
            {
                // TODO
                // spawn crates based on number of players in-game
                int crates = 0;
                foreach (var c in Scene.Components<Crate>(true)) crates++;
                if (crates <= 20)
                {
                    for (int i = 0; i < CratesToSpawnPerTick; i++)
                    {
                        ulong rng = RNG.Seed((ulong)Game.FrameNumber + (ulong)i);
                        Random lrng = new Random();
                        int childNum = lrng.Next(0, Entity.GetChildCount() - 1);
                        if (!CrateList.Contains(childNum))
                        {
                            // for now just basic crates
                            var crate = References.Instance.BaseCratePrefab.Instantiate();
                            crate.Position = Entity.TryGetChildByIndex(childNum).Position + new Vector2(RNG.RangeFloat(ref rng, -1.5f, 1.5f), RNG.RangeFloat(ref rng, -1.5f, 1.5f));
                            CrateList.Add(childNum);
                            crate.GetComponent<Crate>().Index = childNum;
                            Network.Spawn(crate);
                        }
                    }
                }
                Timer = 0;
                // Notify?
                CallClient_CrateNotify();
            }
        }
    }

    [ClientRpc]
    public void CrateNotify()
    {     
        Notifications.Show("Crates are spawning!");
    }
}