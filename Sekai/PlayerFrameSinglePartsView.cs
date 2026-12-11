// Sekai.PlayerFrameSinglePartsView
namespace Sekai;

class PlayerFrameSinglePartsView
{
    public PlayerFrameSinglePartsView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClearSprites()
    {
        if (x0 == 0) goto B2;
        UnityEngine.UI.Image.set_type(/* … */);
        PlayerFrameSinglePartsView.GetAllImages(/* … */);
        TailCall(Sekai.PlayerFrameUtility.ClearImages);

    B2:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetManager.Dispose(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnityEngine.UI.Image.set_type(/* … */);
        PlayerFrameSinglePartsView.GetAllImages(/* … */);
        TailCall(Sekai.PlayerFrameUtility.ClearImages);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private CustomImage[] GetAllImages()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B26;
        if (x22 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B7:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        if (x22 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B13:
        // cmp w8, #2
        if (ArmCondition.LS) goto B24;
        UnresolvedCall();
        if (x22 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B16:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        if (x22 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B19:
        // cmp w8, #4
        if (ArmCondition.LS) goto B24;
        UnresolvedCall();
        if (x21 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B22:
        // cmp w8, #5
        if (ArmCondition.LS) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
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

    public void HideTopCenterImage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    private static AssetBundleLoader LoadFrameAssetBundle(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B7;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.Dispose(/* … */);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.PlayerFrameSinglePartsView.Dispose);
    }

    public void SetTopCenterImageX(float x)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x19 == 0) goto B9;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(PlayerFrameModel model, PlayerFrameModel.PlayerFrameCellType type)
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
        if (x21 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();

    B33:
        if (x9 == 0) goto B36;
        if (x8 == 0) goto B37;

    B35:
        System.Int32.ToString(/* … */);
        goto B38;

    B36:
        if (x8 != 0) goto B35;

    B37:

    B38:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B8;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        AssetManager.Dispose(/* … */);
        UnresolvedCall();

    B7:
        if (x22 != 0) goto B9;

    B8:
        PlayerFrameSinglePartsView.LoadFrameAssetBundle(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B27;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B29;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.UI.Image.set_type(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B29;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B29;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B29;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B29;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B29;
        UnityEngine.UI.Image.set_sprite(/* … */);
        PlayerFrameSinglePartsView.GetAllImages(/* … */);
        PlayerFrameUtility.RefreshImagesVisibility(/* … */);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        return;

    B27:
        if (x0 == 0) goto B29;
        UnityEngine.UI.Image.set_type(/* … */);
        PlayerFrameSinglePartsView.GetAllImages(/* … */);
        PlayerFrameUtility.ClearImages(/* … */);
        return;

    B29:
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
