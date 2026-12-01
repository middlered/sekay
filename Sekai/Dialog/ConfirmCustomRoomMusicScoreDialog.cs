// Sekai.Dialog.ConfirmCustomRoomMusicScoreDialog
namespace Sekai.Dialog;

class ConfirmCustomRoomMusicScoreDialog
{
    public ConfirmCustomRoomMusicScoreDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        goto B5;

    B4:
        if (x8 == 0) goto B15;

    B5:
        // cmp x23, x9
        if (ArmCondition.GE) goto B14;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B10:
        if (x8 == 0) goto B15;
        // cmp x23, x9
        if (ArmCondition.HS) goto B16;
        if (x0 == 0) goto B15;
        Dialog.ConfirmCustomRoomMusicScoreCell.RemoveBeforeHonorImages(/* … */);
        goto B4;

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public void Setup(ConfirmCustomRoomMusicScoreCellViewData[] cellDataList)
    {
        if (x8 == 0) goto B16;
        if (x1 == 0) goto B17;
        goto B4;

    B3:
        Dialog.ConfirmCustomRoomMusicScoreCell.SetupPlayerInfo(/* … */);
        Dialog.ConfirmCustomRoomMusicScoreCell.SetupScoreInfo(/* … */);
        if (x8 == 0) goto B16;

    B4:
        // cmp x21, x9
        if (ArmCondition.GE) goto B18;
        // cmp x21, x9
        if (ArmCondition.GE) goto B13;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B16;
        // cmp x21, x9
        if (ArmCondition.HS) goto B19;
        // cmp x21, x9
        if (ArmCondition.HS) goto B19;
        if (x21 != 0) goto B3;
        goto B16;

    B13:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B4;

    B16:
        UnresolvedCall();

    B17:
        // cmp w8, #0
        if (ArmCondition.GT) goto B16;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public static ConfirmCustomRoomMusicScoreDialog Show(ConfirmCustomRoomMusicScoreCellViewData[] cellDataList)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        Dialog.ConfirmCustomRoomMusicScoreDialog.Setup(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public void UpdateScoreInfo(int cellIndex, ConfirmCustomRoomMusicScoreCellViewData viewData)
    {
        if ((w1 & (1UL << 31)) != 0) goto B10;
        if (x8 == 0) goto B11;
        // cmp w9, w1
        if (ArmCondition.LE) goto B10;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B11;
        // cmp w9, w21
        if (ArmCondition.LS) goto B12;
        if (x0 == 0) goto B11;
        TailCall(Sekai.Dialog.ConfirmCustomRoomMusicScoreCell.SetupScoreInfo);

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

}
