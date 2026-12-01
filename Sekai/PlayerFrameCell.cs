// Sekai.PlayerFrameCell
namespace Sekai;

class PlayerFrameCell
{
    public PlayerFrameCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AdjustFramePartsXPositionIfNeeded(PlayerFrameModel.PlayerFrameCellType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        // cmp w19, #2
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B32;
        if (x22 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B7:
        if (w8 == 0) goto B44;
        UnresolvedCall();
        if (x22 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B44;
        UnresolvedCall();
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B13:
        // cmp w8, #2
        if (ArmCondition.LS) goto B44;
        UnresolvedCall();
        if (x22 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B16:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B44;
        UnresolvedCall();
        if (x21 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B19:
        // cmp w8, #4
        if (ArmCondition.LS) goto B44;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B24;

    B41:
        // cmp w22, w8
        if (ArmCondition.GE) goto B31;

    B24:
        if (x0 == 0) goto B32;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;
        goto B42;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;

    B42:
        if (x21 == 0) goto B32;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        goto B41;

    B31:
        return;

    B32:
        UnresolvedCall();

    B44:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AssetManager.Dispose(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B11:
        return;

    B12:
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

    private void OnDestroy()
    {
        TailCall(Sekai.PlayerFrameCell.Dispose);
    }

    public void Setup(PlayerFrameModel model, PlayerFrameModel.PlayerFrameCellType type = (PlayerFrameModel.PlayerFrameCellType)1)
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
        if (x21 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B60;

    B57:
        if (x8 == 0) goto B61;

    B58:
        System.Int32.ToString(/* … */);
        goto B62;

    B10:
        if (x0 == 0) goto B45;
        UnityEngine.UI.Image.set_type(/* … */);
        if (x0 == 0) goto B45;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B45;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B45;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B45;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B45;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B60:
        if (x8 != 0) goto B58;

    B61:

    B62:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        AssetManager.Dispose(/* … */);
        goto B24;

    B23:

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();

    B26:
        if (x22 == 0) goto B45;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B45;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x22 == 0) goto B45;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B45;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x22 == 0) goto B45;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B45;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x22 == 0) goto B45;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B45;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x22 == 0) goto B45;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B45;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x22 == 0) goto B45;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B45;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B45;
        UnityEngine.UI.Image.set_type(/* … */);
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        PlayerFrameCell.AdjustFramePartsXPositionIfNeeded(/* … */);
        return;

    B45:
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
