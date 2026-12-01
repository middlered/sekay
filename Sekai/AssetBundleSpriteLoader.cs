// Sekai.AssetBundleSpriteLoader
namespace Sekai;

class AssetBundleSpriteLoader
{
    public AssetBundleSpriteLoader()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (w8 == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.AssetBundleSpriteLoader.Load);
    }

    private void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.Dispose(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B5;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void Load()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B10;
        UnityEngine.UI.Image.set_sprite(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (w8 == 0) goto B11;

    B1:
        return;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B1;
        // cmp w8, #1
        if (ArmCondition.LT) goto B1;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        AssetManager.Dispose(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B7;
        goto B1;

    B10:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        AssetManager.Dispose(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B6;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.AssetBundleSpriteLoader.Load);

    B2:
        return;
    }

}
