// Sekai.PlayerFrameCombination6PartsView
namespace Sekai;

class PlayerFrameCombination6PartsView
{
    public PlayerFrameCombination6PartsView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClearSprites()
    {
        PlayerFrameCombination6PartsView.GetAllImages(/* … */);
        TailCall(Sekai.PlayerFrameUtility.ClearImages);
    }

    public void Dispose()
    {
        if (x8 == 0) goto B3;
        PlayerFrameCombinationLoader.Dispose(/* … */);

    B3:
        PlayerFrameCombination6PartsView.GetAllImages(/* … */);
        TailCall(Sekai.PlayerFrameUtility.ClearImages);
    }

    private CustomImage[] GetAllImages()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        return Result();

    B4:
        PlayerFrameCombination6PartsView.GetPartImages(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B10;
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B8:
        if (w8 == 0) goto B11;
        UnresolvedCall();
        System.Array.CopyTo(/* … */);
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

    private CustomImage[] GetPartImages()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B35;
        if (x22 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B7:
        if (w8 == 0) goto B33;
        UnresolvedCall();
        if (x22 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B33;
        UnresolvedCall();
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B13:
        // cmp w8, #2
        if (ArmCondition.LS) goto B33;
        UnresolvedCall();
        if (x22 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B16:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B33;
        UnresolvedCall();
        if (x22 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B19:
        // cmp w8, #4
        if (ArmCondition.LS) goto B33;
        UnresolvedCall();
        if (x22 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B22:
        // cmp w8, #5
        if (ArmCondition.LS) goto B33;
        UnresolvedCall();
        if (x22 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B25:
        // cmp w8, #6
        if (ArmCondition.LS) goto B33;
        UnresolvedCall();
        if (x22 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B28:
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B33;
        UnresolvedCall();
        if (x21 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B31:
        // cmp w8, #8
        if (ArmCondition.LS) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();

    B35:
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

    private void LoadPartSprites(PlayerFramePartPosition partPosition, AssetBundleLoader partLoader, PlayerFrameModel.PlayerFrameCellType type)
    {
        if (w3 == 0) goto B2;
        TailCall(Sekai.PlayerFrameCombination6PartsView.LoadPartSpritesVertical);

    B2:
        TailCall(Sekai.PlayerFrameCombination6PartsView.LoadPartSpritesHorizontal);
    }

    private void LoadPartSpritesHorizontal(PlayerFramePartPosition partPosition, AssetBundleLoader partLoader)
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
        UnresolvedCall();

    B2:
        // cmp w21, #2
        if (ArmCondition.GT) goto B8;
        if (w21 == 0) goto B14;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B24;
        // cmp w21, #2
        if (ArmCondition.NE) goto B23;
        if (x19 == 0) goto B31;
        goto B28;

    B8:
        // cmp w21, #3
        if (ArmCondition.EQ) goto B21;
        // cmp w21, #4
        if (ArmCondition.EQ) goto B26;
        // cmp w21, #5
        if (ArmCondition.NE) goto B23;
        if (x19 == 0) goto B31;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B31;
        UnityEngine.UI.Image.set_sprite(/* … */);
        goto B20;

    B14:
        if (x19 == 0) goto B31;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B31;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.UI.Image.set_type(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B31;
        UnityEngine.UI.Image.set_sprite(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B31;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B20:
        goto B29;

    B21:
        if (x19 == 0) goto B31;
        goto B28;

    B23:
        return;

    B24:
        if (x19 == 0) goto B31;
        goto B28;

    B26:
        if (x19 == 0) goto B31;

    B28:

    B29:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B31;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B31:
        UnresolvedCall();
    }

    private void LoadPartSpritesVertical(PlayerFramePartPosition partPosition, AssetBundleLoader partLoader)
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
        UnresolvedCall();

    B2:
        // cmp w21, #2
        if (ArmCondition.GT) goto B8;
        if (w21 == 0) goto B14;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B24;
        // cmp w21, #2
        if (ArmCondition.NE) goto B23;
        if (x19 == 0) goto B31;
        goto B28;

    B8:
        // cmp w21, #3
        if (ArmCondition.EQ) goto B21;
        // cmp w21, #4
        if (ArmCondition.EQ) goto B26;
        // cmp w21, #5
        if (ArmCondition.NE) goto B23;
        if (x19 == 0) goto B31;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B31;
        UnityEngine.UI.Image.set_sprite(/* … */);
        goto B20;

    B14:
        if (x19 == 0) goto B31;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B31;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.UI.Image.set_type(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B31;
        UnityEngine.UI.Image.set_sprite(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B31;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B20:
        goto B29;

    B21:
        if (x19 == 0) goto B31;
        goto B28;

    B23:
        return;

    B24:
        if (x19 == 0) goto B31;
        goto B28;

    B26:
        if (x19 == 0) goto B31;

    B28:

    B29:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B31;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B31:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x8 == 0) goto B3;
        PlayerFrameCombinationLoader.Dispose(/* … */);

    B3:
        PlayerFrameCombination6PartsView.GetAllImages(/* … */);
        TailCall(Sekai.PlayerFrameUtility.ClearImages);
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
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        PlayerFrameCombination6PartsView.GetAllImages(/* … */);
        PlayerFrameUtility.ClearImages(/* … */);
        if (x23 != 0) goto B7;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B23;
        PlayerFrameCombinationLoader.Load(/* … */);
        PlayerFrameCombination6PartsView.GetAllImages(/* … */);
        PlayerFrameUtility.RefreshImagesVisibility(/* … */);
        PlayerFrameCombination6PartsView.GetPartImages(/* … */);
        if (x0 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B12;

    B11:
        // cmp x22, x8
        if (ArmCondition.GE) goto B22;

    B12:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        goto B16;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B16:
        if (x20 == 0) goto B23;
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        goto B21;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B21:
        CallIndirect(x9);
        goto B11;

    B22:
        return;

    B23:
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
