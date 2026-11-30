// Sekai.Mysekai.MysekaiMissionPage
namespace Sekai.Mysekai;

class MysekaiMissionPage
{
    public MysekaiMissionPage()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        AssetManager.DisposeImmediate(/* … */);
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        AssetManager.DisposeImmediate(/* … */);
        TailCall(CP.GameObjectUtility.DestroyInTransform);

    B5:
        UnresolvedCall();
    }

    public void SetX(float x)
    {
        if (x19 == 0) goto B2;
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B2:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B6:
        System.String.Format(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B8:
        if (w8 == 0) goto B31;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B16:
        if (w8 == 0) goto B27;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TailCall(CP.LogUtility.LogError);

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B23:
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        TailCall(CP.GameObjectUtility.Instantiate);

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B33:
        UnresolvedCall();
    }

}
