// Sekai.UI.MusicSelectGridCell
namespace Sekai.UI;

class MusicSelectGridCell
{
    public MusicSelectGridCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void EnableView(bool enable, bool skipAnim = false)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w21 == 0) goto B8;
        if ((w20 & (1UL << 0)) == 0) goto B11;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B8:
        return;

    B11:
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public UniTask LoadJacket(Action<Texture2D> onFinish)
    {
        // Async MoveNext: 1568 bytes, 93 blocks, 33 conditional branches.
        // Async call: Sekai.LruAssetCache<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHandle x2
        // Async call: Sekai.LruAssetCacheHandle<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: Sekai.LruAssetCacheHandle<__Il2CppFullySharedGenericType>.GetResultAsync x1
        // Async call: Sekai.MusicUtility.GetJacketResourceInfo x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.UI.RawImage.set_texture x2
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void LoadJacket()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    protected override void OnClick()
    {
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B14;
        CallIndirect(x9);
        if ((w20 & (1UL << 0)) != 0) goto B15;
        goto B6;

    B14:
        if (w20 == 0) goto B6;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B17:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;
        goto B6;

    B19:
        UI.MusicSelectGridCell.ShowReleaseConditionsBalloon(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B20:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B3:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        MusicUtility.RequiresAnotherVocalPurchaseForMv(/* … */);
        if (w0 == 0) goto B6;
        TailCall(Sekai.UI.MusicSelectGridCell.ShowAnotherVocalShopBalloon);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnClickCheckCell(bool isCheck)
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B5;
        CallIndirect(x9);

    B3:
        if (x0 == 0) goto B5;
        UIPartsCheckBox.set_CheckDefaultValue(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.LruAssetCacheHandle<__Il2CppFullySharedGenericType>.Dispose);
    }

    public void SelectCell()
    {
        TailJumpIndirect(x2);
    }

    private void SetJacketTitle()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterMysekaiMusicRecord(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B24;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterMusicSoundTrack(/* … */);
        if (x8 == 0) goto B20;
        if (x0 != 0) goto B21;
        goto B24;

    B20:
        if (x0 == 0) goto B24;

    B21:
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        TailCall(UnityEngine.GameObject.SetActive);

    B24:
        UnresolvedCall();
    }

    public void SetMysekaiSettingBGM()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x8 == 0) goto B23;
        if (x20 == 0) goto B13;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B24;

    B13:
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;

    B15:
        TailCall(UnityEngine.GameObject.SetActive);

    B24:
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B15;
        goto B23;

    B20:
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.GameObject.SetActive);

    B23:
        UnresolvedCall();
    }

    public override void Setup(MusicSelectCellBase.ViewData viewData, MusicDifficulty difficulty, MusicSelect.CellViewMode cellViewMode, Action<bool, int> onCheckCellEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B60;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B60;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        UI.MusicSelectGridCell.LoadJacket(/* … */);

    B8:
        if (x8 == 0) goto B60;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B60;
        UI.CustomButton.SetActive(/* … */);
        if (x23 == 0) goto B60;
        if (x8 == 0) goto B14;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B38;

    B14:
        if (x8 == 0) goto B60;
        if (x9 == 0) goto B60;
        if (x0 == 0) goto B60;
        UIPartsGroupMusicDifficultyClearStatus.Setup(/* … */);
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        MusicViewDataBase.IsReleased(/* … */);
        if (x8 == 0) goto B60;
        if (x8 == 0) goto B60;
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        MusicUtility.HasAny2DMV(/* … */);
        if (x8 == 0) goto B60;
        if (x8 == 0) goto B60;
        MusicUtility.HasMusicCategoryOf(/* … */);
        if (x8 == 0) goto B60;
        MusicUtility.HasMusicCategoryOf(/* … */);
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B60;
        _ = MasterMusicModel.IsFullLength;
        if (x0 == 0) goto B60;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B60;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B60;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B60;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B60;
        goto B69;

    B37:
        return;

    B38:
        if (x0 == 0) goto B60;
        UIPartsGroupMusicDifficultyClearStatus.Hide(/* … */);
        if (x0 == 0) goto B60;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B60;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B60;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B60;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B60;

    B69:
        UnityEngine.GameObject.SetActive(/* … */);
        UI.MusicSelectGridCell.UpdatePlayLv(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        // cmp w8, #1
        if (ArmCondition.NE) goto B80;
        if (x8 == 0) goto B60;
        if (x8 == 0) goto B60;
        if (x22 == 0) goto B81;
        // cmp w8, #1
        if (ArmCondition.NE) goto B92;
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        MusicUtility.RequiresAnotherVocalPurchaseForMv(/* … */);
        if (x0 != 0) goto B49;
        goto B60;

    B80:

    B81:
        if (x0 == 0) goto B60;

    B49:
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B85;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B86;
        goto B88;

    B85:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B88;

    B86:
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);

    B88:
        if (x0 == 0) goto B60;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UI.MusicSelectGridCell.SetupCellViewMode(/* … */);
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B60;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B60;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B59;
        if ((w21 & (1UL << 0)) != 0) goto B59;
        if (x0 == 0) goto B60;
        UI.UIPartsCommonBalloon.Hide(/* … */);

    B59:
        UI.MusicSelectGridCell.SetJacketTitle(/* … */);
        TailCall(Sekai.UI.MusicSelectGridCell.SetMysekaiSettingBGM);

    B92:
        if (x0 != 0) goto B49;

    B60:
        UnresolvedCall();
    }

    private void SetupCellViewMode(MusicSelect.CellViewMode cellViewMode, bool enableCheck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();

    B39:
        // cmp w21, #1
        if (ArmCondition.GT) goto B47;
        if (w21 == 0) goto B4;
        // cmp w21, #1
        if (ArmCondition.NE) goto B36;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        goto B57;

    B47:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w21, #3
        if (ArmCondition.NE) goto B36;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B38;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        UIPartsCheckBox.set_CheckDefaultValue(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        goto B21;

    B4:
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        UI.MusicSelectGridCell.SetupPreliminaryTournamentBadgeObj(/* … */);
        goto B36;

    B11:
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;

    B57:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;

    B21:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);

    B36:
        if (x0 == 0) goto B38;
        TailCall(Sekai.UIPartsCheckBox.SetEnableToggle);

    B38:
        UnresolvedCall();
    }

    public void SetupEmpty()
    {
        if (x0 == 0) goto B5;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Hide);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void SetupPreliminaryTournamentBadgeObj()
    {
        if (x9 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (w10 == 0) goto B12;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        // cmp w9, #1
        if (ArmCondition.NE) goto B14;
        _ = MusicViewDataBase.MusicId;
        PreliminaryTournamentUtility.IsSpecifiedMusic(/* … */);
        goto B15;

    B14:

    B15:
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    private bool ShouldShowVocalLockObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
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

    private void ShowAnotherVocalShopBalloon()
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        if (w9 == 0) goto B11;
        MusicUtility.TryGetRequiredAnotherVocalForMv(/* … */);
        if (w0 == 0) goto B12;

    B7:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = MusicViewDataBase.MusicId;
        _ = MusicSelect.AnotherVocalShopTransitionDescription;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.UIPartsReleaseConditionsBalloon.Setup);

    B11:
        UnresolvedCall();
        MusicUtility.TryGetRequiredAnotherVocalForMv(/* … */);
        if (w0 != 0) goto B7;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void ShowReleaseConditionsBalloon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MusicViewDataBase.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        goto B19;

    B10:
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Hide);

    B20:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        _ = MasterMusicAllModel.Id;
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);

    B19:
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.UIPartsReleaseConditionsBalloon.Setup);

    B14:
        UnresolvedCall();
    }

    public void UpdateDifficulty(MusicDifficulty difficulty)
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        UI.MusicSelectGridCell.UpdatePlayLv(/* … */);
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        if (x0 == 0) goto B6;
        UIPartsGroupMusicDifficultyClearStatus.Setup(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        MusicViewDataBase.IsReleased(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void UpdatePlayLv(MusicDifficulty difficultyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B63;
        if (w20 == 0) goto B25;
        if (x8 == 0) goto B31;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        if (x22 == 0) goto B71;
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x8 != 0) goto B52;

    B7:
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        MasterMusicAllModel.GetDefaultDifficulty(/* … */);

    B52:
        if (x22 == 0) goto B71;
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if (x0 == 0) goto B61;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (x0 != 0) goto B69;
        goto B71;

    B15:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B17:
        if (w8 == 0) goto B29;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:

    B59:
        TailCall(CP.LogUtility.LogError);

    B25:
        if (x0 == 0) goto B71;
        TailJumpIndirect(x2);

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B61:
        if (x0 == 0) goto B68;
        MusicViewDataBase.GetPlayLevel(/* … */);
        if (x0 != 0) goto B69;
        goto B71;

    B31:
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B33:
        if (w8 == 0) goto B41;

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        goto B59;

    B68:
        if (x0 == 0) goto B71;

    B69:
        UI.MusicSelectCellBase.ViewData.GetIsPlus(/* … */);
        if (x0 == 0) goto B71;
        UIPartsMusicDifficultyPlayLevel.Setup(/* … */);

    B63:
        return;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B71:
        UnresolvedCall();
    }

    public void UpdateTournamentBadgeActive()
    {
        if (x8 == 0) goto B6;
        // cmp w9, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B6;
        _ = MusicViewDataBase.MusicId;
        PreliminaryTournamentUtility.IsSpecifiedMusic(/* … */);
        goto B10;

    B9:

    B10:
        if (x19 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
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

    public bool get_Select()
    {
        if (x8 == 0) goto B2;

    B2:
        return Result();
    }

    public bool get_ShowJacket()
    {
        return Result();
    }

    public MusicSelectCellBase.ViewData get_ViewData()
    {
        return Result();
    }

    public void set_Select(bool value)
    {
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B3;
        if ((w20 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B6:
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Hide);

    B4:
        UnresolvedCall();
    }

    public void set_ShowJacket(bool value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 3.
}
