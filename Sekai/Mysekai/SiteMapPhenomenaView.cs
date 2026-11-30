// Sekai.Mysekai.SiteMapPhenomenaView
namespace Sekai.Mysekai;

class SiteMapPhenomenaView
{
    public SiteMapPhenomenaView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x20 == 0) goto B7;
        TailCall(Sekai.AssetManager.DisposeImmediate);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x20 == 0) goto B7;
        TailCall(Sekai.AssetManager.DisposeImmediate);

    B6:
        return;

    B7:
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B17;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B6:
        if (x0 == 0) goto B17;

    B7:
        TailCall(UnityEngine.UI.Image.set_sprite);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B9:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B11:
        if (w8 == 0) goto B20;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        if (x0 != 0) goto B7;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;
    }

    public void UpdatePhenomena(MasterMysekaiPhenomena currentPhenomena)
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

    B2:
        if (x20 == 0) goto B27;
        System.String.Concat(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B6:
        if (x0 != 0) goto B17;
        goto B27;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B9:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B11:
        if (w8 == 0) goto B25;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B27;

    B17:
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B27;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B27;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        return;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B27:
        UnresolvedCall();
    }

    private void UpdatePhenomenaENName(string phenomenaENName)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B2:
        UnresolvedCall();
    }

    private void UpdatePhenomenaIcon(Sprite phenomenaIcon)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B2:
        UnresolvedCall();
    }

    private void UpdatePhenomenaJPName(string phenomenaJPName)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B2:
        UnresolvedCall();
    }

}
