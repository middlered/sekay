// Sekai.PlayerFrameListCell
namespace Sekai;

class PlayerFrameListCell
{
    public PlayerFrameListCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ClearAllSprites()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B5:
        if (x0 == 0) goto B13;
        PlayerFrameCombination6PartsView.GetAllImages(/* … */);
        TailCall(Sekai.PlayerFrameUtility.ClearImages);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B15:
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnityEngine.UI.Image.set_type(/* … */);
        PlayerFrameSinglePartsView.GetAllImages(/* … */);
        PlayerFrameUtility.ClearImages(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B21;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B14:
        if (w8 == 0) goto B24;

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B16:
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B26;
        PlayerFrameCombinationLoader.Dispose(/* … */);

    B26:
        PlayerFrameCombination6PartsView.GetAllImages(/* … */);
        TailCall(Sekai.PlayerFrameUtility.ClearImages);

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B22:
        if (x0 == 0) goto B10;
        PlayerFrameSinglePartsView.Dispose(/* … */);
        if (w8 != 0) goto B15;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B25:
        return;

    B10:
        UnresolvedCall();
    }

    private PlayerFrameCombination6PartsView GetCombinationPartsView(int partsCount)
    {
        // cmp w1, #6
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        return Result();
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
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();

    B70:
        if (x0 == 0) goto B96;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B96;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B96;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B96;
        UnityEngine.GameObject.SetActive(/* … */);
        PlayerFrameListCell.ClearAllSprites(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B96;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x19 == 0) goto B91;
        if (x8 == 0) goto B91;
        if (x8 == 0) goto B91;
        if (x8 == 0) goto B91;
        _ = PlayerFrameModel.IsCombination;
        if (w0 == 0) goto B81;
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();

    B78:
        if (x8 == 0) goto B91;
        if (x8 == 0) goto B91;
        // cmp w8, #1
        if (ArmCondition.LT) goto B91;

    B81:
        // cmp w21, #0
        _ = PlayerFrameModel.IsCombination;
        if (w0 == 0) goto B6;
        if (x8 == 0) goto B66;
        // cmp w8, #6
        if (ArmCondition.NE) goto B66;
        goto B89;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B96;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B96;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B96;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B96;
        PlayerFrameSinglePartsView.Setup(/* … */);
        if (x0 == 0) goto B96;
        TailCall(Sekai.PlayerFrameSinglePartsView.SetTopCenterImageX);

    B66:

    B89:
        if (w8 != 0) goto B90;
        UnresolvedCall();

    B90:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B92;

    B91:
        return;

    B92:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B96;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B96;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B96;
        UnityEngine.GameObject.SetActive(/* … */);
        PlayerFrameCombination6PartsView.Setup(/* … */);
        TailCall(Sekai.PlayerFrameCombination6PartsView.SetTopCenterImageX);

    B96:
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
