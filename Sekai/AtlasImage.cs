// Sekai.AtlasImage
namespace Sekai;

class AtlasImage
{
    public AtlasImage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.UI.Image..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.UI.Image..ctor);
    }

    protected override void Awake()
    {
        return;
    }

    protected override void OnEnable()
    {
        TailCall(UnityEngine.UI.Image.OnEnable);
    }

    protected override void Start()
    {
        return;
    }

    public static void UnloadSharedSprites()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.UIUtility.UnloadSharedSprites);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.UIUtility.UnloadSharedSprites);
    }

    public static void UnloadSharedSprites(string atlasName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.UIUtility.UnloadSharedSprites);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.UIUtility.UnloadSharedSprites);
    }

    public SpriteAtlas get_Atlas()
    {
        return Result();
    }

    public string get_SpriteName()
    {
        return Result();
    }

    public bool get_UseSharedSprite()
    {
        return Result();
    }

    public void set_Atlas(SpriteAtlas value)
    {
        TailCall(Unresolved);
    }

    public void set_SpriteName(string value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UIUtility.GetSharedSprite(/* … */);
        goto B12;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B9:
        return;

    B21:
        if (x0 == 0) goto B13;
        UnityEngine.U2D.SpriteAtlas.GetSprite(/* … */);

    B12:
        TailCall(UnityEngine.UI.Image.set_sprite);

    B13:
        UnresolvedCall();
    }

    public void set_UseSharedSprite(bool value)
    {
        return;
    }

}
