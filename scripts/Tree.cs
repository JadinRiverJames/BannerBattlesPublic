using AO;

public partial class Tree : Component
{
    public enum TreeType
    {
        Large = 0,
        Med1 = 1,
        Med2 = 2,
    }

    [Serialized] public TreeType TType;
    public Texture DefaultSprite;
    public Sprite_Renderer Sprite;

    public Texture DeadSprite;

    public override void Awake()
    {
        base.Awake();
        Sprite = GetComponent<Sprite_Renderer>();
        Sprite.Awaken();
        DefaultSprite = Sprite.Texture;

        switch (TType)
        {
            case TreeType.Large:
                DeadSprite = Assets.GetAsset<Texture>("large_tree_dead.png");
                break;

            case TreeType.Med1:
                DeadSprite = Assets.GetAsset<Texture>("medium_tree_dead.png");
                break;

            case TreeType.Med2:
                DeadSprite = Assets.GetAsset<Texture>("medium_tree_02_dead.png");
                break;
        }
    }

    public void Nuke(bool nuked)
    {
        if (nuked)
        {
            Sprite.Sprite = DeadSprite;
        }
        else
        {
            Sprite.Sprite = DefaultSprite;
        }
    }

}