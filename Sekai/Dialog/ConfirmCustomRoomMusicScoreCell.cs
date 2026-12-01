// Sekai.Dialog.ConfirmCustomRoomMusicScoreCell
namespace Sekai.Dialog;

class ConfirmCustomRoomMusicScoreCell
{
    public ConfirmCustomRoomMusicScoreCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        TailCall(Sekai.Dialog.ConfirmCustomRoomMusicScoreCell.RemoveBeforeHonorImages);
    }

    private void RemoveBeforeHonorImages()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        goto B5;

    B4:
        if (x8 == 0) goto B26;

    B5:
        // cmp x21, x9
        if (ArmCondition.GE) goto B25;
        if (x20 == 0) goto B4;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B14;
        goto B26;

    B13:
        CallIndirect(x8);
        if (x8 == 0) goto B26;

    B14:
        // cmp x21, x9
        if (ArmCondition.HS) goto B27;
        if (x20 == 0) goto B26;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B23;
        goto B26;

    B22:
        CallIndirect(x8);
        if (x8 == 0) goto B26;

    B23:
        // cmp x21, x9
        if (ArmCondition.HS) goto B27;
        UnresolvedCall();
        goto B4;

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public void Setup(ConfirmCustomRoomMusicScoreCellViewData viewData)
    {
        Dialog.ConfirmCustomRoomMusicScoreCell.SetupPlayerInfo(/* … */);
        TailCall(Sekai.Dialog.ConfirmCustomRoomMusicScoreCell.SetupScoreInfo);
    }

    private void SetupHonors(HonorInfo[] infos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B8;

    B5:
        // cmp w28, w8
        if (ArmCondition.HS) goto B40;
        UnresolvedCall();

    B7:
        // cmp w26, w8
        if (ArmCondition.GE) goto B24;

    B8:
        if (x23 == 0) goto B39;
        _ = Honor.HonorInfo.IsValid;
        if (w0 == 0) goto B7;
        if (x21 == 0) goto B39;
        if (ArmCondition.MI) goto B7;
        if (x25 == 0) goto B39;
        // cmp w28, w8
        if (ArmCondition.GE) goto B7;
        if (x8 == 0) goto B39;
        // cmp w28, w9
        if (ArmCondition.GE) goto B7;
        if (x9 == 0) goto B18;
        goto B19;

    B18:

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        HonorUtility.Instantiate(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 != 0) goto B5;
        goto B37;

    B24:
        if (x23 == 0) goto B39;
        goto B29;

    B26:
        // cmp x24, x8
        if (ArmCondition.HS) goto B40;
        UnresolvedCall();

    B28:
        if (x23 == 0) goto B39;

    B29:
        // cmp x20, x8
        if (ArmCondition.GE) goto B38;
        if (x8 != 0) goto B28;
        if (x8 == 0) goto B39;
        // cmp x24, x9
        if (ArmCondition.HS) goto B40;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        HonorUtility.InstantiateEmpty(/* … */);
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 != 0) goto B26;

    B37:
        UnresolvedCall();
        UnresolvedCall();

    B38:
        return;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
    }

    private void SetupPlayerInfo(ConfirmCustomRoomMusicScoreCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x21 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x1 == 0) goto B10;
        if (x0 == 0) goto B14;
        CallIndirect(x9);

    B10:
        if (x8 != 0) goto B13;
        if (x8 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        Dialog.ConfirmCustomRoomMusicScoreCell.RemoveBeforeHonorImages(/* … */);
        TailCall(Sekai.Dialog.ConfirmCustomRoomMusicScoreCell.SetupHonors);

    B14:
        UnresolvedCall();
    }

    public void SetupScoreInfo(ConfirmCustomRoomMusicScoreCellViewData viewData)
    {
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (x0 == 0) goto B29;
        UIPartsMusicDifficultyPlayLevel.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        if (x0 == 0) goto B29;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B29;
        UI.CustomTextMesh.SetText(/* … */);

    B11:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        goto B15;

    B14:

    B15:
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);

    B21:
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        TailJumpIndirect(x2);

    B25:
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        TailJumpIndirect(x2);

    B29:
        UnresolvedCall();
    }

}
