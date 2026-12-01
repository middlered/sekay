// Sekai.CustomProfile.ScreenLayerCustomProfileSelect
namespace Sekai.CustomProfile;

class ScreenLayerCustomProfileSelect
{
    public ScreenLayerCustomProfileSelect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private List<UserCustomProfileCardOrder> BuildProfileCardOrders(int profileId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B9;
        if (x21 == 0) goto B10;

    B6:
        // cmp w22, w8
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<CustomProfile.UserCustomProfileCardOrder>(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B6;

    B9:
        UnresolvedCall();

    B10:
        // cmp w8, #1
        if (ArmCondition.GE) goto B12;

    B11:
        return Result();

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<CustomProfile.UserCustomProfileCardOrder>(/* … */);
        UnresolvedCall();
    }

    private void ChangeSetProfileRequest()
    {
        // Async MoveNext: 2032 bytes, 116 blocks, 39 conditional branches.
        // Async call: Sekai.CustomProfile.CustomProfileUtility.ExistProfileOf x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.SaveProfileAPI x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.SetProfileAPI x2
        // Async call: Sekai.CustomProfile.CustomProfileUtility.get_SettingProfileId x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.BuildProfileCardOrders x2
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.OnUpdateTabList x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.ReorderCardIfNeedAsync x1
        // Generated implementations: 2, 2044 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private bool CheckAllProfileCardFull()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (x0 != 0) goto B6;
        goto B54;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (x0 == 0) goto B54;

    B6:
        if (x8 == 0) goto B55;
        // cmp w8, #0xa
        if (ArmCondition.LT) goto B55;
        if (w8 == 0) goto B11;
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (x0 != 0) goto B12;
        goto B54;

    B11:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (x0 == 0) goto B54;

    B12:
        if (x8 == 0) goto B55;
        // cmp w8, #0xa
        if (ArmCondition.LT) goto B55;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B55;
        // cmp w8, #0xa
        if (ArmCondition.LT) goto B55;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B55;
        // cmp w8, #0xa
        if (ArmCondition.LT) goto B55;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B55;
        // cmp w8, #0xa
        if (ArmCondition.LT) goto B55;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B55;
        // cmp w8, #0xa
        if (ArmCondition.LT) goto B55;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B55;
        // cmp w8, #0xa
        if (ArmCondition.LT) goto B55;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B55;
        // cmp w8, #0xa
        if (ArmCondition.LT) goto B55;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B55;
        // cmp w8, #0xa
        if (ArmCondition.LT) goto B55;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B55;
        // cmp w8, #9
        return Result();

    B54:
        return Result();

    B55:
        return Result();
    }

    private int GetSelectedCardId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        _ = CustomProfile.ProfileSelectCell.IsSelect;
        if (w0 != 0) goto B10;
        if (x0 != 0) goto B4;

    B13:
        UnresolvedCall();

    B9:
        return Result();

    B10:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        return Result();
    }

    private int GetSelectedCardSeq()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        _ = CustomProfile.ProfileSelectCell.IsSelect;
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        return Result();

    B10:
        return Result();
    }

    private int GetUnuseCardId()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w8 & (1UL << 31)) != 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 != 0) goto B5;

    B7:
        UnresolvedCall();

    B8:
        return Result();
    }

    private void OnBeginOrder(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CustomProfile.ScreenLayerCustomProfileSelect.OnSelectedProfileCardCell(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        if (x21 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B5:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B11:
        // cmp w8, #2
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void OnChangeProfileName(string changedName)
    {
        // Async MoveNext: 768 bytes, 39 blocks, 13 conditional branches.
        // Async call: Sekai.CustomProfile.CustomProfileUtility.ChangeProfileNameAPI x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetProfileName x1
        // Async call: TMPro.TMP_InputField.set_text x1
        // Generated implementations: 2, 780 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickCheckProfile()
    {
        // Generated implementations: 1, 140 bytes total.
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
        CustomProfile.ScreenLayerCustomProfileSelect.GetSelectedCardSeq(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CustomProfile.CustomProfileUtility.GetClientUserProfileData(/* … */);
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        CustomProfile.ScreenLayerCustomProfileSelect.BuildProfileCardOrders(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B15;
        if (x21 == 0) goto B15;
        if (x24 == 0) goto B16;

    B10:
        // cmp w9, w8
        if (ArmCondition.GE) goto B35;
        if (x26 != 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        if (x25 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B10;

    B15:
        UnresolvedCall();

    B16:
        // cmp w8, #1
        if (ArmCondition.GE) goto B36;

    B35:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<ScreenLayerPlayerProfile.BootArgs>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B36:
        if (x21 != 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        if (x19 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        UnresolvedCall();
    }

    private UniTask OnClickCopy()
    {
        // Async MoveNext: 2472 bytes, 131 blocks, 47 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetCacheOrDownloadProfileThumbnailTexture x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetCardData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetCardGroupData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.OpenCantCopyCardSetDialog x1
        // Async call: Sekai.CustomProfile.ProfileSelectCell.SetActiveLoadIndicator x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.CheckAllProfileCardFull x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.GetSelectedCardId x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.SetCopyButtons x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.UpdateCellsDisplayState x1
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x2
        // Async call: Sekai.HeaderUtility.HideMenuButton x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find x2
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.String.Format x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 7, 2664 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnClickDecide(ProfileCardData cardData)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B8;
        CustomProfile.CustomProfileUtility.IsCollectionSufficientForSave(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CustomProfile.CustomProfileUtility.GetProfileName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.CustomProfile.CustomProfileUtility.OpenCopyProfileCardDialog);

    B8:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.IsCollectionSufficientForSave(/* … */);
        if (w0 != 0) goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnClickDelete()
    {
        // Async MoveNext: 2852 bytes, 162 blocks, 57 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.DeleteCardAPI x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.OpenCheckDeleteCardDialog x1
        // Async call: Sekai.CustomProfile.ProfileSelectCell.SetSelect x1
        // Async call: Sekai.CustomProfile.ProfileSelectCell.get_Texture x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.BuildProfileCardOrders x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.GetSelectedCardId x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.OnUpdateTabList x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.ReorderCardIfNeedAsync x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 5, 2948 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickEdit()
    {
        // Async MoveNext: 1212 bytes, 66 blocks, 20 conditional branches.
        // Async call: Sekai.CustomProfile.CustomProfileUtility.ExistProfileOf x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.SaveProfileAPI x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.GetSelectedCardId x2
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.GetSelectedCardSeq x2
        // Async call: Sekai.ScreenManager.PushUIScreen x2
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 2, 1224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickLeftArrow()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        // cmp w10, #0
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        UI.UIPartsTabGroup.SetSelectedIndex(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void OnClickRightArrow()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        // cmp w10, #0xb
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        UI.UIPartsTabGroup.SetSelectedIndex(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void OnClickSelectCell(int cardId)
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B3;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        if (w8 != 0) goto B5;

    B3:
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileSelect.OnSelectedProfileCardCell);

    B4:
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileSelect.OnSelectedProfileCardCellSwap);

    B5:
        return;
    }

    private void OnClickSwapButton(bool onCheck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B39;
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B40;
        CustomProfile.ProfileSelectCell.SetSelect(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x21 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B17:
        if (x0 == 0) goto B39;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B17;

    B19:
        if ((w19 & (1UL << 0)) == 0) goto B23;
        if (x0 == 0) goto B39;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B39;
        goto B31;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (x0 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        // cmp w8, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        // cmp w8, #0

    B31:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B39;
        UI.UIPartsTabGroup.ShowCover(/* … */);
        if (x9 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B37;

    B35:
        if (x11 == 0) goto B39;
        if (ArmCondition.NE) goto B35;

    B37:
        if (x0 == 0) goto B39;
        UI.UIPartsTabGroup.Refresh(/* … */);
        CustomProfile.ScreenLayerCustomProfileSelect.SetArrowInteractive(/* … */);
        return;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnCopyCancel(bool isWaitExitAnimation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        CustomProfile.ScreenLayerCustomProfileSelect.SetCopyButtons(/* … */);
        CustomProfile.ScreenLayerCustomProfileSelect.UpdateCellsDisplayState(/* … */);
        if (x20 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B9:
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B9;

    B17:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CustomProfile.CustomProfileUtility.DeleteThumbnailCache(/* … */);
        TailCall(Sekai.HeaderUtility.ShowMenuButton);

    B16:
        UnresolvedCall();
    }

    private void OnCreateNewCard(ProfileCardData templateData)
    {
        // Async MoveNext: 1348 bytes, 76 blocks, 24 conditional branches.
        // Async call: Sekai.CustomProfile.CustomProfileUtility.ExistProfileOf x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.SaveProfileAPI x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.GetUnuseCardId x2
        // Async call: Sekai.ScreenManager.PushUIScreen x2
        // Async call: Sekai.ScreenManager.get_Instance x6
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 2, 1360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private IEnumerator OnDownloadThumbnailTextureCoroutine(ProfileSelectCell cell, string imagePath)
    {
        // Generated implementations: 7, 600 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTaskVoid OnEndOrder(ProfileSelectCell selectCell)
    {
        // Async MoveNext: 2852 bytes, 177 blocks, 61 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.ReorderCardAPI x1
        // Async call: Sekai.CustomProfile.ProfileSelectCell.SetSelect x3
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.BuildProfileCardOrders x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_transform x4
        // Async call: UnityEngine.Transform.GetSiblingIndex x2
        // Async call: UnityEngine.Transform.SetSiblingIndex x2
        // Generated implementations: 3, 3184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 2, 304 bytes total.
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
        if (w8 != 0) goto B66;
        if (w8 == 0) goto B8;
        _ = CustomProfile.CustomProfileUtility.IsSetToCustomProfile;
        if (w0 == 0) goto B9;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = CustomProfile.CustomProfileUtility.SettingProfileId;
        goto B10;

    B8:
        UnresolvedCall();
        _ = CustomProfile.CustomProfileUtility.IsSetToCustomProfile;
        if (w0 != 0) goto B5;

    B9:

    B10:

    B66:
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x2 == 0) goto B23;

    B68:
        // cmp x20, x8
        if (ArmCondition.GE) goto B24;
        UnresolvedCall();
        CallConstructor<UIPartsSelectorCell.ViewData>(/* … */);
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        _ = CustomProfile.CustomProfileUtility.SettingProfileId;
        if (x21 == 0) goto B23;
        // cmp x20, x8
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x28 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B64;
        // cmp x20, x8
        if (ArmCondition.HS) goto B76;
        UnresolvedCall();
        if (x2 != 0) goto B68;

    B23:
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B23;
        UI.UIPartsTabGroup.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        CustomProfile.ScreenLayerCustomProfileSelect.OnUpdateTabList(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        TMPro.TMP_InputField.set_text(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();

    B75:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B53;
        _ = UnityEngine.Application.internetReachability;
        if (w0 == 0) goto B54;

    B51:
        CustomProfile.ScreenLayerCustomProfileSelect.SetCopyButtons(/* … */);
        if (x0 != 0) goto B58;
        goto B23;

    B53:
        UnresolvedCall();
        _ = UnityEngine.Application.internetReachability;
        if (w0 != 0) goto B51;

    B54:
        if (w8 == 0) goto B59;
        if (x20 == 0) goto B60;

    B56:
        if (w8 == 0) goto B63;

    B57:
        CustomProfile.CustomProfileUtility.OpenConnectionErrorDialog(/* … */);
        CustomProfile.ScreenLayerCustomProfileSelect.SetCopyButtons(/* … */);
        if (x0 == 0) goto B23;

    B58:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B59:
        UnresolvedCall();
        if (x20 != 0) goto B56;

    B60:
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B57;

    B63:
        UnresolvedCall();
        goto B57;

    B76:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask OnSaveCard(Texture2D texture, ProfileCardData cardData)
    {
        // Async MoveNext: 1376 bytes, 73 blocks, 25 conditional branches.
        // Async call: Sekai.CustomProfile.CustomProfileUtility.DeleteThumbnailCache x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.EncodeCardTexture x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.SaveCardAPI x1
        // Async call: Sekai.CustomProfile.ProfileSelectCell.SetSelect x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.GetUnuseCardId x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.OnUpdateTabList x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.SetCopyButtons x1
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllListeners x2
        // Async call: Sekai.HeaderUtility.ShowMenuButton x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1388 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSelectTabList(int selectTab)
    {
        // cmp w8, w20
        if (ArmCondition.EQ) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);

    B7:
        return;
    }

    private void OnSelectedProfileCardCell(int cardId)
    {
        // Generated implementations: 1, 36 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B52;
        // cmp w8, #9
        if (ArmCondition.LE) goto B14;
        if (x20 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B53;
        CustomProfile.ProfileSelectCell.SetSelect(/* … */);
        goto B6;

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B81:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (x20 == 0) goto B54;
        _ = CustomProfile.ProfileSelectCell.IsSelect;
        if ((w0 & (1UL << 0)) == 0) goto B32;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if (x21 == 0) goto B55;
        CustomProfile.ProfileSelectCell.SetSelect(/* … */);
        goto B16;

    B32:
        if (x21 == 0) goto B56;
        CustomProfile.ProfileSelectCell.SetSelect(/* … */);
        goto B16;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        if (x20 == 0) goto B52;
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;

    B38:
        if (x0 == 0) goto B52;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B38;

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CustomProfile.CustomProfileUtility.ReadTemplateLayoutData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CustomProfile.CustomProfileUtility.AddScreenSelectTemplate(/* … */);
        goto B50;

    B43:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B44:
        // cmp w8, #2
        if (ArmCondition.NE) goto B50;
        if (x19 == 0) goto B52;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;

    B48:
        if (x0 == 0) goto B52;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B48;

    B50:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        goto B57;

    B54:
        UnresolvedCall();
        goto B57;

    B55:
        UnresolvedCall();
        goto B57;

    B56:
        UnresolvedCall();

    B57:
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B75;
        goto B70;
        goto B75;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B44;
        goto B77;

    B74:
        UnresolvedCall();
        goto B79;

    B75:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B35;

    B77:
        UnresolvedCall();

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnSelectedProfileCardCellSwap(int cardId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        // cmp w8, #9
        if (ArmCondition.GT) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B10:
        return;

    B11:
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileSelect.OnBeginOrder);

    B12:
        UnresolvedCall();
    }

    private void OnUpdateReorderableList(int profileId, bool useReorderApi)
    {
        // Async MoveNext: 3412 bytes, 215 blocks, 75 conditional branches.
        // Async call: SRF.SRFTransformExtensions.DestroyChildren x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetCardGroupData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetProfileName x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.get_SettingProfileId x1
        // Async call: Sekai.CustomProfile.ProfileSelectCell.ClearCache x1
        // Async call: Sekai.CustomProfile.ProfileSelectCell.SetActiveLoadIndicator x1
        // Async call: Sekai.CustomProfile.ProfileSelectCell.Setup x2
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.BuildProfileCardOrders x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.ReorderCardIfNeedAsync x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.SetCopyButtons x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.UpdateCellsDisplayState x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x1
        // Async call: Sekai.UI.CustomTextMesh.SetWordingText x1
        // Async call: Sekai.WordingManager.Get x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Array.Clear x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x2
        // Async call: System.Object..ctor x1
        // Async call: TMPro.TMP_InputField.set_text x1
        // Async call: UnityEngine.Behaviour.set_enabled x3
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.MonoBehaviour.StartCoroutine x1
        // Async call: UnityEngine.Object.Destroy x1
        // Async call: UnityEngine.Object.Instantiate<object> x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate x1
        // Generated implementations: 2, 3424 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnUpdateTabList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B56;
        if (w9 == 0) goto B57;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = CustomProfile.CustomProfileUtility.SettingProfileId;
        if (x21 == 0) goto B56;
        // cmp w0, #1
        if (x8 == 0) goto B56;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B57;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = CustomProfile.CustomProfileUtility.SettingProfileId;
        if (x21 == 0) goto B56;
        // cmp w0, #2
        if (x8 == 0) goto B56;
        // cmp x9, #3
        if (ArmCondition.LO) goto B57;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = CustomProfile.CustomProfileUtility.SettingProfileId;
        if (x21 == 0) goto B56;
        // cmp w0, #3
        if (x8 == 0) goto B56;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B57;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = CustomProfile.CustomProfileUtility.SettingProfileId;
        if (x21 == 0) goto B56;
        // cmp w0, #4
        if (x8 == 0) goto B56;
        // cmp x9, #5
        if (ArmCondition.LO) goto B57;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = CustomProfile.CustomProfileUtility.SettingProfileId;
        if (x21 == 0) goto B56;
        // cmp w0, #5
        if (x8 == 0) goto B56;
        // cmp x9, #6
        if (ArmCondition.LO) goto B57;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = CustomProfile.CustomProfileUtility.SettingProfileId;
        if (x21 == 0) goto B56;
        // cmp w0, #6
        if (x8 == 0) goto B56;
        // cmp x9, #7
        if (ArmCondition.LO) goto B57;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = CustomProfile.CustomProfileUtility.SettingProfileId;
        if (x21 == 0) goto B56;
        // cmp w0, #7
        if (x8 == 0) goto B56;
        // tst w9, #0xfffffff8
        if (ArmCondition.EQ) goto B57;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        _ = CustomProfile.CustomProfileUtility.SettingProfileId;
        if (x21 == 0) goto B56;
        // cmp w0, #8
        if (x8 == 0) goto B56;
        // cmp x9, #9
        if (ArmCondition.LO) goto B57;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        _ = CustomProfile.CustomProfileUtility.SettingProfileId;
        if (x21 == 0) goto B56;
        // cmp w0, #9
        if (x8 == 0) goto B56;
        // cmp x9, #0xa
        if (ArmCondition.LO) goto B57;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        _ = CustomProfile.CustomProfileUtility.SettingProfileId;
        if (x21 == 0) goto B56;
        // cmp w0, #0xa
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        CallIndirect(x9);
        if (x0 == 0) goto B56;
        UI.UIPartsTabGroup.SetSelectedIndex(/* … */);
        return;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        // Async MoveNext: 1284 bytes, 100 blocks, 33 conditional branches.
        // Async call: Sekai.CustomProfile.ProfileSelectCell.ClearCache x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.BuildProfileCardOrders x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileSelect.ReorderCardIfNeedAsync x1
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x1
        // Async call: Sekai.UIPartsCheckBox.set_Check x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: UnityEngine.Events.UnityEventBase.RemoveAllListeners x9
        // Generated implementations: 2, 1296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private UniTask<bool> ReorderCardIfNeedAsync(int profileId, List<UserCustomProfileCardOrder> newOrders)
    {
        // Async MoveNext: 1020 bytes, 58 blocks, 19 conditional branches.
        // Async call: Sekai.CustomProfile.CustomProfileUtility.ExistProfileOf x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetCardOrdersFrom x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.ReorderCardAPI x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x2
        // Generated implementations: 2, 1112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ResetCopyIds()
    {
        return;
    }

    private void SetArrowInteractive(bool onCheck)
    {
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (w20 == 0) goto B8;
        if (x0 == 0) goto B11;
        UI.CustomButton.ShowCover(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B8:
        if (x0 == 0) goto B11;
        UI.CustomButton.HideCover(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.CustomButton.HideCover);

    B11:
        UnresolvedCall();
    }

    private void SetControllableCardButtonsEnabled(bool flag)
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetCopyButtons(bool flag)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UI.CustomButton.SetActive(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B25;
        if (x0 == 0) goto B22;
        goto B17;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        // cmp w8, #0

    B17:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.GameObject.SetActive);

    B22:
        UnresolvedCall();
    }

    private void UpdateCellsDisplayState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B19;

    B6:
        // cmp w20, w8
        if (ArmCondition.GE) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B51;
        // cmp w8, w9
        CustomProfile.ProfileSelectCell.SetCopy(/* … */);
        if (x0 != 0) goto B6;
        goto B51;

    B10:
        if (x0 == 0) goto B51;

    B12:
        // cmp w20, w8
        if (ArmCondition.GE) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B51;
        CustomProfile.ProfileSelectCell.SetNonCopy(/* … */);
        if (x0 != 0) goto B12;
        goto B51;

    B52:
        if (w9 == 0) goto B56;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B28;
        goto B32;

    B19:

    B20:
        // cmp w20, w8
        if (ArmCondition.GE) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B51;
        CustomProfile.ProfileSelectCell.SetCopy(/* … */);
        if (x0 != 0) goto B20;

    B51:
        UnresolvedCall();

    B54:
        if (w9 == 0) goto B57;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B36;
        goto B38;

    B56:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B28:
        if (x0 == 0) goto B51;
        CustomProfile.ProfileSelectCell.SetNonCopy(/* … */);
        if (x0 == 0) goto B51;
        CustomProfile.ProfileSelectCell.ClearCache(/* … */);
        if (x0 == 0) goto B51;
        CustomProfile.ProfileSelectCell.SetTexture(/* … */);

    B32:
        if (x0 == 0) goto B51;
        UI.CustomImage.SetActive(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x19 == 0) goto B51;
        CallIndirect(x9);
        return;

    B57:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;

    B36:
        if (x0 == 0) goto B51;
        CustomProfile.ProfileSelectCell.SetEmptyCopy(/* … */);

    B38:
        if (x8 == 0) goto B51;
        // cmp w8, #9
        if (ArmCondition.LE) goto B44;
        if (x0 == 0) goto B51;
        UI.CustomImage.SetActive(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B51;
        CallIndirect(x9);
        if (x0 == 0) goto B51;
        goto B48;

    B44:
        if (x0 == 0) goto B51;
        UI.CustomImage.SetActive(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B51;
        CallIndirect(x9);
        if (x0 == 0) goto B51;

    B48:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask UpdateScrollRectPositionAsync(float targetPos)
    {
        // Async MoveNext: 1268 bytes, 96 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.UI.ScrollRect.set_verticalNormalizedPosition x2
        // Generated implementations: 2, 1280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
