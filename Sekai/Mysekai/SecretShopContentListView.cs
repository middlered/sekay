// Sekai.Mysekai.SecretShopContentListView
namespace Sekai.Mysekai;

class SecretShopContentListView
{
    public SecretShopContentListView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void BuildListContent(IEnumerable<SecretShopListItemViewModel> listItemViewModels)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B43;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        if (x20 == 0) goto B39;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B41;
        Mysekai.SecretShopListItemView.Setup(/* … */);
        goto B10;

    B29:
        if (x20 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x19 != 0) goto B44;
        return;

    B39:
        UnresolvedCall();
        goto B42;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B30;
        goto B37;

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Clear()
    {
        TailCall(Sekai.Extensions.TransformExtensions.DestroyAllChildren);
    }

    public void Dispose()
    {
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        TailCall(Sekai.Extensions.TransformExtensions.DestroyAllChildren);

    B6:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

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

    B2:
        if (x0 == 0) goto B7;
        Mysekai.SecretShopHeaderView.Setup(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B7:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
