// Sekai.PlayerFrameListCell
namespace Sekai;

class PlayerFrameListCell
{
    public PlayerFrameListCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        AssetManager.Dispose(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B10:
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

    private void OnDestroy()
    {
        TailCall(Sekai.PlayerFrameListCell.Dispose);
    }

    public void Setup(PlayerFrameModel model, PlayerFrameListCell.PlayerFrameListCellType type)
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
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B54;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();

    B62:
        if (x9 == 0) goto B65;
        if (x8 == 0) goto B66;

    B64:
        System.Int32.ToString(/* … */);
        goto B67;

    B12:
        if (x0 == 0) goto B54;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.UI.Image.set_sprite(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B54;
        TailCall(UnityEngine.GameObject.SetActive);

    B65:
        if (x8 != 0) goto B64;

    B66:

    B67:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B26;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        AssetManager.Dispose(/* … */);
        goto B27;

    B26:

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B54;
        UnityEngine.UI.Image.set_type(/* … */);
        if (x22 == 0) goto B54;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B54;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x22 == 0) goto B54;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B54;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x22 == 0) goto B54;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B54;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x22 == 0) goto B54;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B54;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x22 == 0) goto B54;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B54;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x22 == 0) goto B54;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B54;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B54;
        CallIndirect(x9);
        if (x0 == 0) goto B54;
        CallIndirect(x9);
        if (x0 == 0) goto B54;
        CallIndirect(x9);
        if (x0 == 0) goto B54;
        CallIndirect(x9);
        if (x0 == 0) goto B54;
        CallIndirect(x9);
        if (x0 == 0) goto B54;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B51;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B52;

    B50:
        return;

    B51:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B50;

    B52:
        if (x21 == 0) goto B54;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // cmp w20, #0
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B54:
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
