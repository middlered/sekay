// Sekai.MusicScoreMaker.Outgame.MusicScoreInfoCellCommonView
namespace Sekai.MusicScoreMaker.Outgame;

class MusicScoreInfoCellCommonView
{
    public MusicScoreInfoCellCommonView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LoadJacket(MusicScoreInfoCellCommonData cellData)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        UI.UITextureLoader.Unload(/* … */);
        if (x20 == 0) goto B21;
        if (x0 == 0) goto B10;
        _ = MasterMusicAllModel.Id;
        // cmp w0, #0
        if (ArmCondition.LE) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicUtility.GetJacketResourceInfo(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B21;
        TailCall(Sekai.UI.UITextureLoader.LoadSync);

    B10:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogError);

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        goto B13;

    B21:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B2:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicScoreInfoCellCommonView.LoadJacket);

    B2:
        return;
    }

    private void SetAllMusicData(string titleName, MusicDifficulty difficulty, int difficultyLevelName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (x0 == 0) goto B10;
        CallIndirect(x9);

    B8:
        if (x0 == 0) goto B10;
        TailCall(Sekai.UIPartsMusicDifficultyPlayLevel.Setup);

    B10:
        UnresolvedCall();
    }

    private void SetEnableView(bool enable, bool skipAnim = false)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w21 == 0) goto B7;
        if ((w20 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B7:
        return;

    B8:
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private void SetUpTitleText(string titleName)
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
        if (x0 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        UnresolvedCall();
    }

    public void Setup(MusicScoreInfoCellCommonData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B36;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B23;
        _ = MasterMusicAllModel.Id;
        // cmp w0, #0
        if (ArmCondition.LE) goto B23;
        MusicScoreMaker.Outgame.MusicScoreInfoCellCommonView.LoadJacket(/* … */);
        if (x20 == 0) goto B36;
        MusicScoreMaker.Outgame.MusicScoreInfoCellCommonView.SetAllMusicData(/* … */);
        if (x8 == 0) goto B36;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B36;
        UI.CustomTextMesh.SetText(/* … */);
        if (x21 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x9 == 0) goto B34;
        if (w9 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        System.Math.Min(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B36;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        UIPartsMusicDifficultyClearStatus.Setup(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        MusicScoreMaker.Outgame.Common.BookmarkTag.Initialize(/* … */);
        return;

    B23:
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B25:
        if (w8 == 0) goto B33;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        TailCall(CP.LogUtility.LogError);

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B33:
        UnresolvedCall();
        goto B26;

    B34:
        if (w9 != 0) goto B17;
        goto B16;

    B36:
        UnresolvedCall();
    }

    public void UpdateBookmarkState(bool isBookmarked)
    {
        if (x19 == 0) goto B15;
        if (w8 == 0) goto B6;
        // cmp w1, #0
        // cmp w8, w21
        if (ArmCondition.EQ) goto B14;
        if (w1 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        // cmp w20, #0
        goto B13;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:

    B13:
        MusicScoreMaker.Outgame.Common.BookmarkTag.PlayAnimation(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

}
