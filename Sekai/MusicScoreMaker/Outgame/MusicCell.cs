// Sekai.MusicScoreMaker.Outgame.MusicCell
namespace Sekai.MusicScoreMaker.Outgame;

class MusicCell
{
    public MusicCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void LoadJacket(MusicCellData cellData)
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
        if (x0 == 0) goto B20;
        UI.UITextureLoader.Unload(/* … */);
        if (x20 == 0) goto B9;
        if (x20 == 0) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicUtility.GetJacketResourceInfo(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B20;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B9:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        goto B12;

    B20:
        UnresolvedCall();
    }

    private void OnClickLock()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B14;
        _ = MasterMusicModel.ReleaseConditionId;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B14;
        _ = MasterMusicModel.Id;
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.UIPartsReleaseConditionsBalloon.Setup);

    B13:
        return;

    B14:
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
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicCell.LoadJacket);

    B2:
        return;
    }

    private void SetAllMusicData(string musicName)
    {
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicCell.SetUpJacketTitle);
    }

    private void SetEnableView(bool enable, bool skipAnim = false)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Debug.Log);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w21 == 0) goto B14;
        if ((w20 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B14:
        return;

    B15:
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

    private void SetInfoView(bool isReleased)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B5;
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.UIPartsIconInfoView.Hide);

    B5:
        UnresolvedCall();
        CallConstructor<UI.UIPartsIconInfoView.ViewData>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UI.UIPartsIconInfoView.Setup(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.UIPartsIconInfoView.Show);

    B9:
        UnresolvedCall();
    }

    private void SetUpJacketTitle(string soucndName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (w8 == 0) goto B11;
        TailCall(UnityEngine.Debug.LogWarning);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.LogWarning);

    B12:
        UnresolvedCall();
    }

    public void Setup(MusicCellData cellData, Action<MusicCellData> onClick)
    {
        // Generated implementations: 1, 32 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        MusicScoreMaker.Outgame.MusicCell.SetEnableView(/* … */);
        MusicScoreMaker.Outgame.MusicCell.LoadJacket(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B10;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B45;
        _ = MasterMusicModel.Title;
        MusicScoreMaker.Outgame.MusicCell.SetUpJacketTitle(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B45;
        UI.CustomButton.SetActive(/* … */);
        if (w9 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        goto B28;

    B10:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B12:
        if (w8 == 0) goto B22;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B14:
        if (w8 == 0) goto B24;

    B15:
        goto B36;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B17:
        if (w9 == 0) goto B25;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        goto B28;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B24:
        UnresolvedCall();
        goto B15;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B26:
        if (w9 == 0) goto B41;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B42;

    B28:
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B30:
        if (w8 == 0) goto B39;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:

    B36:
        TailCall(CP.LogUtility.LogError);

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B28;

    B42:
        if (x0 == 0) goto B45;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        if (x8 == 0) goto B45;
        MusicScoreMaker.Outgame.MusicCell.SetInfoView(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B45:
        UnresolvedCall();
    }

    public void SetupEmpty()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B2:
        UnresolvedCall();
    }

    private bool get_IsEmptyCell()
    {
        if (x8 == 0) goto B2;
        // cmp x8, #0
        return Result();

    B2:
        return Result();
    }

}
