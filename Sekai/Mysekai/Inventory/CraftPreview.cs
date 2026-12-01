// Sekai.Mysekai.Inventory.CraftPreview
namespace Sekai.Mysekai.Inventory;

class CraftPreview
{
    static CraftPreview()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        if (w8 == 0) goto B6;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public CraftPreview()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ChangeColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.Inventory.CraftPreview.GenerateCells(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.MysekaiBlueprint3DPreview.GetColorCount(/* … */);
        // cmp w0, #2
        if (ArmCondition.LT) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B5:
        if (x0 == 0) goto B9;
        TailCall(Sekai.FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.SetActive);

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.SetActive);

    B9:
        UnresolvedCall();
    }

    private void ColorSelectorSetup()
    {
        TailCall(Sekai.Mysekai.Inventory.CraftPreview.GenerateCells);
    }

    private void GenerateCells()
    {
        // Generated implementations: 1, 8 bytes total.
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
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B30;
        Mysekai.MysekaiBlueprint3DPreview.GetColors(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B30;
        if (w8 == 0) goto B7;
        // cmp w8, w9
        if (ArmCondition.GT) goto B41;
        goto B20;

    B7:
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.LE) goto B20;

    B41:
        if (x20 == 0) goto B30;
        // cmp w8, #2
        if (ArmCondition.LT) goto B20;
        if (w8 != 0) goto B32;
        UnresolvedCall();
        if (x20 == 0) goto B30;

    B32:
        System.Linq.Enumerable.Repeat<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B34;
        if (x1 != 0) goto B38;
        goto B35;

    B34:
        UnresolvedCall();
        if (x1 != 0) goto B38;

    B35:
        if (w10 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B30;
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.UpdateData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        Mysekai.Inventory.CraftPreview.SetupApplyButton(/* … */);
        if (x8 == 0) goto B30;
        if (x9 == 0) goto B44;
        if (w9 == 0) goto B31;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        TailCall(Sekai.Mysekai.MysekaiBlueprint3DPreview.SetColorId);

    B44:
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    private Nullable<int> GetBlueprintCraftRemaining()
    {
        if (x0 == 0) goto B2;
        TailCall(MysekaiUserDataUtility.GetBlueprintCraftRemaining);

    B2:
        return Result();
    }

    private string GetNameText()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    private Texture GetPreviewTexture()
    {
        if (x0 == 0) goto B3;
        Mysekai.MysekaiBlueprint3DPreview.ResetRotation(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiBlueprint3DPreview.GetPreviewTexture);

    B3:
        UnresolvedCall();
    }

    private Nullable<int> GetSelectedMysekaiColorId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B14;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B15;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B15;
        if (x8 == 0) goto B17;
        // cmp w9, w10
        if (ArmCondition.GE) goto B15;
        // cmp w9, w10
        if (ArmCondition.HS) goto B18;
        if (x8 == 0) goto B17;
        goto B16;

    B14:
        return Result();

    B15:

    B16:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    private Nullable<int> GetSelectedTextureId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 31)) != 0) goto B7;
        if (x10 == 0) goto B9;
        // cmp w9, w11
        if (ArmCondition.GE) goto B7;
        if (x9 == 0) goto B9;
        goto B8;

    B7:

    B8:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool GetShouldHideColorSelector()
    {
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B30:
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;

    B3:
        if (x0 == 0) goto B9;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        if (w0 == 0) goto B10;

    B9:
        return Result();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B32:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B33:
        return Result();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #2
        return Result();

    B14:
        if (x8 == 0) goto B27;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B17:
        if (w8 == 0) goto B25;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B27:
        UnresolvedCall();
    }

    private bool IsBirthdayCutScene(MasterMysekaiBlueprint blueprint, MasterMysekaiBlueprintTerm blueprintTerm)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        if (w0 == 0) goto B9;

    B7:
        return Result();

    B8:
        return Result();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.MysekaiFixtureUtility.IsBirthDayCutSceneFixture(/* … */);
        if (w0 == 0) goto B7;
        Mysekai.MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(/* … */);
        return Result();
    }

    private void OnClickApplyButton()
    {
        if (x8 == 0) goto B35;
        Mysekai.Inventory.CraftPreview.ShowTermLimitDialogIfNotCraftable(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B35:
        return;

    B11:
        if (x0 == 0) goto B24;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B37;
        TailCall(Sekai.Mysekai.Inventory.CraftPreview.OnClickMemberSelectButton);

    B37:
        TailCall(Sekai.Mysekai.Inventory.CraftPreview.OpenCraftConfirmDialog);

    B24:
        UnresolvedCall();
    }

    private void OnClickMemberSelectButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B20;
        _ = UIPartsNumericInputSelector.Value;
        // fcmp s0, s1
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiCanvas.BootArg>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B8:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
    }

    private void OnCloseCreateResponseDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        Mysekai.Inventory.CraftPreview.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateHarvestUserEventData>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private UniTask OnCraftExecuted(int beforeMysekaiRankTotalExp, bool isFirstCraft, CraftFixtureBonusViewData fixtureBonusViewData)
    {
        // Async MoveNext: 5216 bytes, 337 blocks, 125 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x13
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x4
        // Async call: Sekai.HeaderUtility.ShowBackUIScreen x1
        // Async call: Sekai.Mysekai.CraftFixtureBonusViewData.get_Exist x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.FieldCamera.ChangeState x2
        // Async call: Sekai.Mysekai.FieldCamera.get_CurrentState x1
        // Async call: Sekai.Mysekai.FixtureEffectEventData..ctor x1
        // Async call: Sekai.Mysekai.MysekaiMissionUtility.SetNoticeWait x1
        // Async call: Sekai.Mysekai.MysekaiRankUtility.OpenMysekaiRankDialogIfNeededAsync x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x3
        // Async call: Sekai.Mysekai.PlayerAvatarView.ClearAvatarItem x2
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x3
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: Sekai.SoundManager.StopSE x1
        // Async call: Sekai.UI.CustomButton.SetActive x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.TimeSpan.FromSeconds x2
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x2
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 3, 5236 bytes total.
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

    private void OnCraftingTapScreen()
    {
        return;
    }

    private void OnSelectCell(int index)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B11;
        return;

    B11:
        if (x8 == 0) goto B15;
        // cmp w9, w1
        if (ArmCondition.LE) goto B15;
        if (ArmCondition.LS) goto B10;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.MysekaiBlueprint3DPreview.SetColorId(/* … */);

    B15:
        Mysekai.Inventory.CraftPreview.SetupApplyButton(/* … */);
        TailCall(Sekai.Mysekai.Inventory.CraftPreview.SetupPurchaseLimitText);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private void OpenCraftConfirmDialog()
    {
        // Generated implementations: 1, 172 bytes total.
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
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B28;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B28;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B12;
        if (w0 != 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x0 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        if (x22 == 0) goto B48;
        if (x26 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.NE) goto B48;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        if (w0 != 0) goto B48;
        if (w9 == 0) goto B46;
        Mysekai.MysekaiFixtureUtility.IsBirthDayCutSceneFixture(/* … */);
        if (w0 != 0) goto B47;
        goto B48;

    B46:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsBirthDayCutSceneFixture(/* … */);
        if (w0 == 0) goto B48;

    B47:
        Mysekai.MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B54;

    B48:
        UnresolvedCall();
        if (x0 == 0) goto B28;
        if (x21 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B19:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B28;
        _ = UIPartsNumericInputSelector.Value;
        // fcmp s0, s1
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B23:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        WordingManager.GetFormat(/* … */);
        if (x19 == 0) goto B28;

    B53:
        Common2ButtonDialog.SetMessageBodyText(/* … */);
        return;

    B54:
        UnresolvedCall();
        if (x0 == 0) goto B28;
        if (x21 == 0) goto B57;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B57:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B28;
        _ = UIPartsNumericInputSelector.Value;
        // fcmp s0, s1
        UnresolvedCall();
        if (x0 == 0) goto B61;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B61:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        WordingManager.GetFormat(/* … */);
        if (x19 != 0) goto B53;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.NotImplementedException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask OpenCreateResponseDialogAsync(int beforeMysekaiRankTotalExp, int afterMysekaiRankTotalExp, bool isFirstCraft)
    {
        // Async MoveNext: 1676 bytes, 89 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.CraftResultSubWindowDialog.Setup x1
        // Async call: Sekai.Mysekai.CraftResultSubWindowDialog.CraftResultData..ctor x1
        // Async call: Sekai.Mysekai.Inventory.CraftPreview.OnCloseCreateResponseDialog x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.GetPreviewTexture x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.ResetRotation x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UIPartsNumericInputSelector.get_Value x1
        // Async call: Sekai.WordingManager.Get x2
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 4, 1708 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Refresh()
    {
        Mysekai.Inventory.CraftPreview.Setup(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    public void Release()
    {
        if (x0 == 0) goto B3;
        Mysekai.MysekaiBlueprint3DPreview.Dispose(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiCharacterReactionCountView.Dispose);

    B3:
        UnresolvedCall();
    }

    private void ResetRotation()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiBlueprint3DPreview.ResetRotation);

    B5:
        UnresolvedCall();
    }

    private UniTask SendCraftApiAsync()
    {
        // Async MoveNext: 3020 bytes, 184 blocks, 70 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: MysekaiUserDataUtility.IsFirstCraft x1
        // Async call: Sekai.ApiData.MasterMysekaiBlueprint.get_MysekaiCraftType x1
        // Async call: Sekai.HeaderUtility.HideBackUIScreen x1
        // Async call: Sekai.HeaderUtility.ShowBackUIScreen x1
        // Async call: Sekai.MasterDataManager.HasMysekaiBlueprintTerm x1
        // Async call: Sekai.Mysekai.CraftFixtureBonusViewData..ctor x1
        // Async call: Sekai.Mysekai.Inventory.CraftPreview.GetSelectedMysekaiColorId x1
        // Async call: Sekai.Mysekai.Inventory.CraftPreview.ShowTermLimitDialogIfNotCraftable x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.HasFixtureBonus x1
        // Async call: Sekai.Mysekai.MysekaiMissionUtility.SetNoticeWait x2
        // Async call: Sekai.Mysekai.Service.MysekaiCraftService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiCraftService.Execute x1
        // Async call: Sekai.UIPartsNumericInputSelector.get_Value x1
        // Async call: System.Action..ctor x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x3
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Generated implementations: 3, 3268 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetActiveScreenButton(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B5:
        UnresolvedCall();
    }

    private void SetCantCraftBalloon(string key)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x21 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B8;

    B6:
        UIPartsBalloon.set_MessageText(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B8:
        UnresolvedCall();
    }

    private void SetCanvasQuantityText(MasterMysekaiBlueprint selectedBlueprint)
    {
        // Generated implementations: 2, 72 bytes total.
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
        if (x21 == 0) goto B14;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Sum(/* … */);
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void SetFixture(int textureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B17;
        Mysekai.SystemFixtureIcon.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        Mysekai.Inventory.CraftPreview.ChangeColor(/* … */);
        if (x0 == 0) goto B17;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B20;
        // cmp w0, #2
        if (ArmCondition.NE) goto B21;
        Mysekai.Inventory.CraftPreview.SetCanvasQuantityText(/* … */);
        goto B15;

    B12:
        return;

    B20:
        Mysekai.Inventory.CraftPreview.SetToolQuantityText(/* … */);
        goto B15;

    B21:
        Mysekai.Inventory.CraftPreview.SetFixtureQuantityText(/* … */);

    B15:
        Mysekai.Inventory.CraftPreview.SetSizeText(/* … */);
        Mysekai.Inventory.CraftPreview.SetLayoutCost(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        TailCall(Sekai.Mysekai.MysekaiCharacterReactionCountView.Setup);

    B17:
        UnresolvedCall();
    }

    private void SetFixtureQuantityText(MasterMysekaiBlueprint selectedBlueprint, int textureId)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;

    B6:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void SetLayoutCost()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B17;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B12;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B12;
        if (w9 == 0) goto B20;
        Mysekai.MysekaiFixtureUtility.GetLayoutCostText(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B14;

    B12:
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.GameObject.SetActive);

    B20:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.GetLayoutCostText(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B12;

    B14:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.GameObject.SetActive);

    B17:
        UnresolvedCall();
    }

    private void SetQuantityText(int textureId)
    {
        if (x0 == 0) goto B6;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B9;
        // cmp w0, #2
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.Mysekai.Inventory.CraftPreview.SetCanvasQuantityText);

    B9:
        TailCall(Sekai.Mysekai.Inventory.CraftPreview.SetToolQuantityText);

    B10:
        TailCall(Sekai.Mysekai.Inventory.CraftPreview.SetFixtureQuantityText);

    B6:
        UnresolvedCall();
    }

    private void SetSizeText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B17;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B15;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B15;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        Mysekai.MysekaiFixtureUtility.GetGridSizeText(/* … */);
        if (x20 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B17;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.GameObject.SetActive);

    B17:
        UnresolvedCall();
    }

    private void SetTool(MasterMysekaiBlueprint selectedBlueprint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x0 == 0) goto B12;
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.SetActive(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.SystemFixtureIcon.SetActive(/* … */);
        if (x20 == 0) goto B9;
        if (x0 != 0) goto B10;
        goto B12;

    B9:
        if (x0 == 0) goto B12;

    B10:
        CallIndirect(x9);
        Mysekai.Inventory.CraftPreview.SetToolQuantityText(/* … */);
        Mysekai.Inventory.CraftPreview.SetSizeText(/* … */);
        Mysekai.Inventory.CraftPreview.SetLayoutCost(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.MysekaiCharacterReactionCountView.SetActive);

    B12:
        UnresolvedCall();
    }

    private void SetToolQuantityText(MasterMysekaiBlueprint selectedBlueprint)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;

    B6:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public UniTask Setup(MasterMysekaiBlueprint masterMysekaiBlueprint, MasterMysekaiBlueprintTerm blueprintTerm, Action onCrafted, ContentListType contentListType, CancellationToken token)
    {
        // Async MoveNext: 1756 bytes, 114 blocks, 40 conditional branches.
        // Async call: Sekai.ApiData.MasterMysekaiBlueprint.get_MysekaiCraftType x1
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x1
        // Async call: Sekai.Mysekai.Inventory.CraftPreview.ChangeColor x1
        // Async call: Sekai.Mysekai.Inventory.CraftPreview.GetSelectedMysekaiColorId x1
        // Async call: Sekai.Mysekai.Inventory.CraftPreview.GetShouldHideColorSelector x1
        // Async call: Sekai.Mysekai.Inventory.CraftPreview.SetFixture x1
        // Async call: Sekai.Mysekai.Inventory.CraftPreview.SetTool x1
        // Async call: Sekai.Mysekai.Inventory.CraftPreview.SetupCraftCountInputSelector x1
        // Async call: Sekai.Mysekai.Inventory.CraftPreview.SetupCraftTermText x1
        // Async call: Sekai.Mysekai.Inventory.CraftPreview.SetupEmpty x1
        // Async call: Sekai.Mysekai.Inventory.CraftPreview.SetupFixtureBonusView x1
        // Async call: Sekai.Mysekai.Inventory.CraftPreview.SetupMaterialCostList x1
        // Async call: Sekai.Mysekai.Inventory.CraftPreview.SetupPurchaseLimitText x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.CancelSetupAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupAsync x1
        // Async call: Sekai.UI.CustomButton.SetActive x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 2, 1768 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupApplyButton()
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B9;
        goto B8;

    B6:

    B7:
        if (w8 != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B59;
        UI.UIPartsCommonButton.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B59;
        UI.UIPartsCommonButton.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B16;
        MysekaiUserDataUtility.IsTutorialCreateCountLimit(/* … */);
        if (w0 == 0) goto B17;
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B58:
        TailCall(Sekai.Mysekai.Inventory.CraftPreview.SetCantCraftBalloon);

    B16:
        return;

    B17:
        if (x0 == 0) goto B59;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B74;
        MysekaiUserDataUtility.IsTotalFixtureCreateCountLimit(/* … */);
        if (w0 == 0) goto B74;
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B58;

    B74:
        if (x0 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B83;
        MysekaiUserDataUtility.IsTermCraftCountLimit(/* … */);
        if (w0 != 0) goto B49;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B69;
        goto B26;

    B23:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B84;

    B79:
        MysekaiUserDataUtility.IsCreateCountLimit(/* … */);
        if (w0 == 0) goto B69;
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        UnityEngine.Behaviour.set_enabled(/* … */);
        MysekaiUserDataUtility.IsAcrossColorCreateCountLimit(/* … */);
        // cmp w0, #0
        goto B58;

    B83:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B79;

    B84:

    B26:
        if (x8 == 0) goto B59;
        // cmp w9, w10
        if (ArmCondition.HS) goto B60;
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B86;
        // cmp w0, #2
        if (ArmCondition.NE) goto B88;
        Mysekai.Inventory.CraftPreview.SetCanvasQuantityText(/* … */);
        if (w23 != 0) goto B89;
        goto B35;

    B86:
        Mysekai.Inventory.CraftPreview.SetToolQuantityText(/* … */);
        if (w23 != 0) goto B89;
        goto B35;

    B88:
        Mysekai.Inventory.CraftPreview.SetFixtureQuantityText(/* … */);
        if (w23 == 0) goto B35;

    B89:
        MysekaiUserDataUtility.IsCreateCountLimit(/* … */);
        if (w0 == 0) goto B35;
        MysekaiUserDataUtility.IsAcrossColorCreateCountLimit(/* … */);
        if (w0 == 0) goto B55;

    B49:
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B58;

    B35:
        MysekaiUserDataUtility.IsReachedPossessionLimitToCraft(/* … */);
        if (w0 == 0) goto B69;
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B58;

    B69:
        if (x8 == 0) goto B59;
        if ((w9 & (1UL << 0)) == 0) goto B52;
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B59;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B52:
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B58;

    B55:
        if (x8 == 0) goto B59;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B91;
        MysekaiUserDataUtility.IsAllColorCreated(/* … */);
        if (w0 == 0) goto B93;

    B91:
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B58;

    B93:
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B58;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
    }

    private void SetupCraftCountInputSelector()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMysekaiBlueprintMysekaiMaterialCost(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B25;
        if (x0 == 0) goto B22;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B8:
        if (w8 == 0) goto B20;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        TailCall(CP.LogUtility.LogError);

    B25:
        MysekaiUserDataUtility.GetCanCraftCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.HasMysekaiBlueprintTerm(/* … */);
        if (w0 == 0) goto B30;
        if (x21 == 0) goto B30;
        MysekaiUserDataUtility.GetCanCraftCountByTerm(/* … */);
        MysekaiUserDataUtility.GetTermCraftRemaining(/* … */);
        // cmp w20, w0

    B30:
        // cmp w20, #1
        // cmp w8, #0x3e7
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        UIPartsNumericInputSelector.Setup(/* … */);
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B22:
        UnresolvedCall();
    }

    private void SetupCraftTermText()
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

    B2:
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        MasterDataManager.HasMysekaiBlueprintTerm(/* … */);
        if (w0 == 0) goto B33;
        if (x20 == 0) goto B57;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        TimeUtility.TimestampToDateTime(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x20 == 0) goto B47;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B18:
        if (w8 == 0) goto B48;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B21:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B24:
        // cmp w8, #2
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B27:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B30:
        // cmp w8, #4
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        if (x19 == 0) goto B47;
        UI.CustomTextMesh.SetWordingText(/* … */);

    B33:
        return;

    B57:
        // cmp w8, #1
        if (ArmCondition.HI) goto B33;
        if (x8 == 0) goto B47;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B37:
        if (w8 == 0) goto B45;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        CP.LogUtility.LogError(/* … */);
        return;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupEmpty()
    {
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B9;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.MysekaiCharacterReactionCountView.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        CraftFixtureBonusView.SetActive(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B9:
        UnresolvedCall();
    }

    private void SetupFixtureBonusView()
    {
        // Generated implementations: 1, 48 bytes total.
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
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B31;
        if (w8 == 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMysekaiFixtureSubGenre(/* … */);
        if (x0 == 0) goto B19;
        // cmp w8, #8
        if (ArmCondition.NE) goto B19;
        if (x0 == 0) goto B41;
        CraftFixtureBonusView.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId(/* … */);
        if (x0 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel>(/* … */);
        if (x20 == 0) goto B32;
        _ = MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel.Exist;
        if (w0 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        UnresolvedCall();
        CallConstructor<GameCharacterIconConfiguration>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        if (x22 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        goto B39;

    B19:
        if (x0 == 0) goto B41;
        TailCall(Sekai.CraftFixtureBonusView.SetActive);

    B21:
        if (x8 == 0) goto B41;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B24:
        if (w8 == 0) goto B36;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B41;
        CraftFixtureBonusView.SetActive(/* … */);

    B31:
        return;

    B32:
        if (x0 == 0) goto B41;
        TailCall(Sekai.CraftFixtureBonusView.SetupEmpty);

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B38:

    B39:
        if (x0 == 0) goto B41;
        TailCall(Sekai.CraftFixtureBonusView.Setup);

    B41:
        UnresolvedCall();
    }

    private void SetupMaterialCostList(MasterMysekaiBlueprint selectedBlueprint)
    {
        // Generated implementations: 2, 96 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B26;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        if (w0 == 0) goto B6;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B6;
        // cmp w0, #2
        if (ArmCondition.NE) goto B27;

    B6:
        if (x20 == 0) goto B26;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMysekaiBlueprints(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B26;
        _ = UIPartsNumericInputSelector.Value;
        if (x0 == 0) goto B26;
        _ = UIPartsNumericInputSelector.Value;
        if (x20 == 0) goto B26;
        // fcmp s0, s1
        Mysekai.Inventory.MaterialCostList.Setup(/* … */);
        goto B25;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B19:
        if (w8 == 0) goto B16;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogError(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupPurchaseLimitText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B35;
        // cmp w8, #0x15
        if (ArmCondition.NE) goto B35;
        MysekaiUserDataUtility.GetBlueprintCraftRemaining(/* … */);
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        MysekaiUserDataUtility.GetTermCraftRemaining(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B9;

    B8:

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B15:
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B29;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w22, w8

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B43;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B45;

    B32:
        if (w8 == 0) goto B44;
        UnresolvedCall();
        if (x19 == 0) goto B43;
        UI.CustomTextMesh.SetWordingText(/* … */);

    B35:
        return;

    B36:
        if (x20 == 0) goto B35;
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask ShowFixtureBonusDialog(CraftFixtureBonusViewData fixtureBonusViewData)
    {
        // Async MoveNext: 1668 bytes, 79 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.CardUtility.GetFixtureBonusRateSum x1
        // Async call: Sekai.Character2DModel..ctor x1
        // Async call: Sekai.Extensions.FloatExtensions.ConvertStringWithTruncating x1
        // Async call: Sekai.FixtureBonusSubWindowDialog.Setup x1
        // Async call: Sekai.GameCharacterIconConfiguration..ctor x1
        // Async call: Sekai.Mysekai.CraftFixtureBonusViewData.get_TargetCharacter2dId x1
        // Async call: Sekai.Mysekai.CraftFixtureBonusViewData.get_TargetGameCharacterId x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Single.ToString x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 4, 1700 bytes total.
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

    private bool ShowTermLimitDialogIfNotCraftable()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.HI) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        MasterDataManager.HasMysekaiBlueprintTerm(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B14;
        if (w8 == 0) goto B13;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B10:

    B11:
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x21 != 0) goto B20;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B20:
        DialogUtility.ShowCommon1ButtonDialog(/* … */);
        return Result();

    B21:
        UnresolvedCall();
    }

    private void UpdateMaterialCostList(int value)
    {
        if (x0 == 0) goto B3;
        _ = UIPartsNumericInputSelector.Value;
        if (x19 == 0) goto B3;
        // fcmp s0, s1
        TailCall(Sekai.Mysekai.Inventory.MaterialCostList.Setup);

    B3:
        UnresolvedCall();
    }

    public MasterMysekaiBlueprint get_Blueprint()
    {
        return Result();
    }

    private int get_CraftCount()
    {
        if (x0 == 0) goto B2;
        _ = UIPartsNumericInputSelector.Value;
        // fcmp s0, s1
        return Result();

    B2:
        UnresolvedCall();
    }

    public MasterMysekaiBlueprintTerm get_CurrentTerm()
    {
        return Result();
    }

    private bool get_IsEnoughMaterialToCraft()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool get_IsTermContentListType()
    {
        // cmp w8, #2
        return Result();
    }

}
