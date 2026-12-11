// Sekai.UI.MusicSelectListCellContentsBase
namespace Sekai.UI;

class MusicSelectListCellContentsBase
{
    public MusicSelectListCellContentsBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Check(bool isCheck)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCheckBox.set_Check);

    B5:
        UnresolvedCall();
    }

    public void CheckDefault(bool isCheck)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCheckBox.set_CheckDefaultValue);

    B5:
        UnresolvedCall();
    }

    protected virtual Vector2 GetCheckBoxOffSetMax()
    {
        return Result();
    }

    private void OnClickCheckCell(bool isCheck)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x0 == 0) goto B4;
        UIPartsCheckBox.set_Check(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void SetActive(bool active)
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        // cmp w19, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    private void SetActiveClearStatus(bool isActive)
    {
        if (w1 == 0) goto B3;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsGroupMusicDifficultyClearStatus.Show);

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsGroupMusicDifficultyClearStatus.Hide);

    B5:
        UnresolvedCall();
    }

    public void SetActiveInFade(bool active)
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B12:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        // tst w8, #1

    B10:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public virtual void Setup(MusicSelectCellBase.ViewData data, MusicDifficulty difficulty, MusicSelect.CellViewMode cellViewMode = (MusicSelect.CellViewMode)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B109:
        UnresolvedCall();
        // cmp w21, #1
        if (ArmCondition.GT) goto B112;
        if (w21 == 0) goto B11;
        // cmp w21, #1
        if (ArmCondition.NE) goto B24;
        if (x0 == 0) goto B140;
        UIPartsGroupMusicDifficultyClearStatus.Hide(/* … */);
        if (x0 == 0) goto B140;
        CallIndirect(x9);
        goto B22;

    B112:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B16;
        // cmp w21, #3
        if (ArmCondition.NE) goto B24;
        if (x0 == 0) goto B140;
        UIPartsGroupMusicDifficultyClearStatus.Show(/* … */);
        if (x8 == 0) goto B140;
        if (x9 == 0) goto B140;
        if (x0 == 0) goto B140;
        UIPartsGroupMusicDifficultyClearStatus.Setup(/* … */);
        UI.MusicSelectListCellContentsBase.SetupPlayLevel(/* … */);
        if (x0 == 0) goto B140;
        goto B21;

    B11:
        if (x0 == 0) goto B140;
        UIPartsGroupMusicDifficultyClearStatus.Show(/* … */);
        if (x8 == 0) goto B140;
        if (x9 == 0) goto B140;
        if (x0 == 0) goto B140;
        UIPartsGroupMusicDifficultyClearStatus.Setup(/* … */);
        UI.MusicSelectListCellContentsBase.SetupPlayLevel(/* … */);
        UI.MusicSelectListCellContentsBase.SetupPreliminaryTournamentBadgeObj(/* … */);
        goto B24;

    B16:
        if (x0 == 0) goto B140;
        UIPartsGroupMusicDifficultyClearStatus.Show(/* … */);
        if (x8 == 0) goto B140;
        if (x9 == 0) goto B140;
        if (x0 == 0) goto B140;
        UIPartsGroupMusicDifficultyClearStatus.Setup(/* … */);
        UI.MusicSelectListCellContentsBase.SetupPlayLevel(/* … */);
        if (x0 == 0) goto B140;

    B21:
        UnityEngine.RectTransform.set_offsetMax(/* … */);

    B22:
        if (x0 == 0) goto B140;
        UnityEngine.GameObject.SetActive(/* … */);

    B24:
        if (x19 == 0) goto B140;
        if (x24 == 0) goto B27;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B51;

    B27:
        if (x8 == 0) goto B140;
        if (x0 == 0) goto B140;
        MusicViewDataBase.IsReleased(/* … */);
        if (x8 == 0) goto B140;
        if (x8 == 0) goto B140;
        if (w8 != 0) goto B116;
        UnresolvedCall();

    B116:
        MusicUtility.HasAny2DMV(/* … */);
        if (x8 == 0) goto B140;
        if (x8 == 0) goto B140;
        MusicUtility.HasMusicCategoryOf(/* … */);
        if (x8 == 0) goto B140;
        if (x8 == 0) goto B140;
        MusicUtility.HasMusicCategoryOf(/* … */);
        if (x8 == 0) goto B140;
        if (x8 == 0) goto B140;
        if (x0 == 0) goto B140;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B140;
        _ = MasterMusicModel.IsFullLength;
        if (x0 == 0) goto B140;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B140;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B140;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B140;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B140;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B140;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B140;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B140;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B60;
        goto B140;

    B51:
        if (x0 == 0) goto B140;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B140;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B140;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B140;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B140;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B140;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B140;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B140;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B140;

    B60:
        if (x8 == 0) goto B140;
        if (x0 == 0) goto B119;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B140;
        _ = MasterMusicModel.Title;
        if (x23 == 0) goto B140;
        goto B122;

    B119:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w23 != 0) goto B140;
        if (x0 == 0) goto B140;
        MasterDataManager.GetMasterMysekaiMusicRecord(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B140;
        if (x0 == 0) goto B140;
        MasterDataManager.GetMasterMusicSoundTrack(/* … */);
        if (x8 == 0) goto B73;
        if (x0 != 0) goto B121;
        goto B140;

    B73:
        if (x0 == 0) goto B140;

    B121:

    B122:
        CallIndirect(x9);
        if (w9 == 0) goto B125;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B126;
        goto B138;

    B125:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B138;

    B126:
        if ((w8 & (1UL << 0)) != 0) goto B128;
        UnresolvedCall();

    B128:
        // cmp w21, #1
        if (ArmCondition.NE) goto B135;
        if (x8 == 0) goto B140;
        if (x8 == 0) goto B140;
        if (x21 == 0) goto B135;
        // cmp w8, #1
        if (ArmCondition.NE) goto B135;
        if (w8 != 0) goto B134;
        UnresolvedCall();

    B134:
        MusicUtility.RequiresAnotherVocalPurchaseForMv(/* … */);
        goto B136;

    B135:

    B136:
        if (x23 == 0) goto B140;
        UnityEngine.GameObject.SetActive(/* … */);

    B138:
        UI.MusicSelectListCellContentsBase.SetupCheckBox(/* … */);
        if (x0 == 0) goto B140;
        TailCall(Sekai.UIPartsCheckBox.set_CheckDefaultValue);

    B140:
        UnresolvedCall();
    }

    private void SetupCheckBox()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        TailCall(Sekai.UIPartsCheckBox.SetEnableToggle);

    B8:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    private void SetupClearStatus()
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsGroupMusicDifficultyClearStatus.Setup);

    B3:
        UnresolvedCall();
    }

    private void SetupPlayLevel(MusicDifficulty difficultyType)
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
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B24;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        if (x22 == 0) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x8 != 0) goto B66;

    B6:
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        MasterMusicAllModel.GetDefaultDifficulty(/* … */);

    B66:
        if (x22 == 0) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        if (x0 == 0) goto B74;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B74;
        if (x8 == 0) goto B74;
        if (x0 != 0) goto B88;
        goto B55;

    B16:
        if (x8 == 0) goto B83;
        if ((w8 & (1UL << 0)) == 0) goto B84;

    B18:
        if (w8 == 0) goto B85;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        goto B77;

    B74:
        if (x0 == 0) goto B87;
        MusicViewDataBase.GetPlayLevel(/* … */);
        if (x0 != 0) goto B88;
        goto B55;

    B24:
        if (x8 == 0) goto B47;
        if ((w8 & (1UL << 0)) == 0) goto B48;

    B26:
        if (w8 == 0) goto B49;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:

    B77:
        TailCall(CP.LogUtility.LogError);

    B83:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B84:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B85:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B87:
        if (x0 == 0) goto B55;

    B88:
        UI.MusicSelectCellBase.ViewData.GetIsPlus(/* … */);
        // cmp w21, #1
        if (ArmCondition.LT) goto B33;
        if (x0 == 0) goto B55;
        UIPartsMusicDifficultyPlayLevel.Setup(/* … */);
        if (x0 == 0) goto B55;
        goto B79;

    B33:
        UnresolvedCall();
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        _ = MasterMusicAllModel.Id;
        UnresolvedCall();
        if (x21 == 0) goto B55;
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B39:
        if (w8 == 0) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B42:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B56;
        UnresolvedCall();
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B55;

    B79:
        CallIndirect(x9);
        return;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupPreliminaryTournamentBadgeObj()
    {
        if (x9 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (w10 == 0) goto B20;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B20:
        // cmp w9, #1
        if (ArmCondition.NE) goto B22;
        _ = MusicViewDataBase.MusicId;
        PreliminaryTournamentUtility.IsSpecifiedMusic(/* … */);
        goto B23;

    B22:

    B23:
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    protected bool ShouldShowVocalLockObject(MusicSelect.CellViewMode cellViewMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 == 0) goto B10;
        TailCall(Sekai.MusicUtility.RequiresAnotherVocalPurchaseForMv);

    B9:
        return Result();

    B10:
        UnresolvedCall();
        TailCall(Sekai.MusicUtility.RequiresAnotherVocalPurchaseForMv);

    B11:
        UnresolvedCall();
    }

    public void UpdateTournamentBadgeActive()
    {
        if (x8 == 0) goto B6;
        // cmp w9, #1
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B6;
        _ = MusicViewDataBase.MusicId;
        PreliminaryTournamentUtility.IsSpecifiedMusic(/* … */);
        goto B15;

    B14:

    B15:
        if (x19 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    protected bool get_IsEnabledCheckBox()
    {
        return Result();
    }

    private void set_IsEnabledCheckBox(bool value)
    {
        return;
    }

}
