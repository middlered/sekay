// Sekai.PlayerFrameCell
namespace Sekai;

class PlayerFrameCell
{
    public PlayerFrameCell()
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
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B16:
        if (w8 == 0) goto B26;

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B18:
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B28;
        PlayerFrameCombinationLoader.Dispose(/* … */);

    B28:
        PlayerFrameCombination6PartsView.GetAllImages(/* … */);
        TailCall(Sekai.PlayerFrameUtility.ClearImages);

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B24:
        if (x0 == 0) goto B12;
        PlayerFrameSinglePartsView.Dispose(/* … */);
        if (w8 != 0) goto B17;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B27:
        return;

    B12:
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

    public void HideTopCenterImage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B15;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B11:
        if (w8 == 0) goto B18;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B13:
        if (x0 == 0) goto B9;
        TailCall(Sekai.PlayerFrameCombination6PartsView.HideTopCenterImage);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B16:
        if (x0 == 0) goto B9;
        PlayerFrameSinglePartsView.HideTopCenterImage(/* … */);
        if (w8 != 0) goto B12;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B3:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.PlayerFrameCell.Dispose);
    }

    public void Setup(PlayerFrameModel model, PlayerFrameModel.PlayerFrameCellType type = (PlayerFrameModel.PlayerFrameCellType)1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();

    B66:
        if (x0 == 0) goto B85;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B85;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B85;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B85;
        UnityEngine.GameObject.SetActive(/* … */);
        PlayerFrameCell.ClearAllSprites(/* … */);
        if (x20 == 0) goto B83;
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B83;
        _ = PlayerFrameModel.IsCombination;
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B61;
        // cmp w8, #6
        if (ArmCondition.NE) goto B61;
        goto B76;

    B10:
        if (x0 == 0) goto B85;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B85;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B85;
        TailCall(Sekai.PlayerFrameSinglePartsView.Setup);

    B61:

    B76:
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();

    B78:
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B83;
        // cmp w8, #1
        if (ArmCondition.LT) goto B83;
        if (w8 != 0) goto B82;
        UnresolvedCall();

    B82:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;

    B83:
        return;

    B2:
        if (x21 == 0) goto B85;
        PlayerFrameCombination6PartsView.Show(/* … */);
        TailCall(Sekai.PlayerFrameCombination6PartsView.Setup);

    B85:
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
