// Sekai.CustomRoomCreateContent
namespace Sekai;

class CustomRoomCreateContent
{
    public CustomRoomCreateContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplyCachedRoomRuleSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B25;
        if (x0 == 0) goto B31;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x0 == 0) goto B31;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x0 == 0) goto B31;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x0 == 0) goto B31;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B31;

    B10:
        // cmp w21, w9
        if (ArmCondition.GE) goto B14;
        if (x0 == 0) goto B31;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 != 0) goto B10;
        goto B31;

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B31;
        if (x20 == 0) goto B24;
        goto B18;

    B29:
        UIPartsCheckBox.set_Check(/* … */);

    B17:
        if (x8 == 0) goto B31;

    B18:
        // cmp x21, x8
        if (ArmCondition.GE) goto B25;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (x8 == 0) goto B31;
        // cmp x21, x9
        if (ArmCondition.HS) goto B26;
        if (x0 != 0) goto B29;

    B31:
        UnresolvedCall();

    B24:
        // cmp w8, #0
        if (ArmCondition.GT) goto B31;

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    public void Cancel()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void CloseConnectingDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private MusicDifficulty[] GetSelectedDifficulties()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B17;
        if (x19 == 0) goto B10;
        goto B6;

    B5:
        if (x8 == 0) goto B17;

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;
        if (x9 == 0) goto B17;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x11 == 0) goto B17;
        if ((w11 & (1UL << 0)) != 0) goto B17;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;

    B15:
        if (x19 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    private void OnCancelConnectDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w9 == 0) goto B23;

    B21:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B12:
        if (x8 == 0) goto B18;

    B13:
        TailJumpIndirect(x2);

    B22:
        UnresolvedCall();
        if (w9 != 0) goto B21;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B16:
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        UnresolvedCall();
        if (x8 != 0) goto B13;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void OnClickCancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B12;
        TailJumpIndirect(x2);

    B12:
        return;
    }

    public void OnClickCopy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.GUIUtility.set_systemCopyBuffer(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x20 == 0) goto B12;
        TailCall(Sekai.CopyIdSubWindowDialog.Setup);

    B12:
        UnresolvedCall();
    }

    protected void OnClickCreate()
    {
        // Generated implementations: 3, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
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

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B94;
        UnresolvedCall();

    B94:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B97;
        UnresolvedCall();

    B97:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B99;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B11:
        CustomRoomCreateContent.GetSelectedDifficulties(/* … */);
        if (x0 != 0) goto B102;
        goto B92;

    B99:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B100:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();

    B101:
        UnresolvedCall();
        // cmp w21, w20
        CustomRoomCreateContent.GetSelectedDifficulties(/* … */);
        if (x0 == 0) goto B92;

    B102:
        // cmp x20, #0
        if ((w8 & (1UL << 0)) != 0) goto B37;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B92;
        ScreenManager.CreateChainDialogPlayer(/* … */);
        if (w21 == 0) goto B104;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B92;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);

    B104:
        if (x20 == 0) goto B42;
        if (x19 != 0) goto B46;
        goto B92;

    B37:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B92;
        MasterDataManager.GetMasterMultiLiveLobbyMap(/* … */);
        if (x0 == 0) goto B92;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B106;
        if (x21 != 0) goto B51;
        goto B48;

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B92;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);

    B46:
        ChainDialogPlayer.Play(/* … */);
        goto B91;

    B106:
        UnresolvedCall();
        if (x21 != 0) goto B51;

    B48:
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B51:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B108;
        if (x21 != 0) goto B58;
        goto B55;

    B108:
        UnresolvedCall();
        if (x21 != 0) goto B58;

    B55:
        if (w9 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B58:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();

    B109:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B63;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B92;
        // cmp w8, w9
        if (ArmCondition.GE) goto B64;

    B63:

    B64:
        if (x19 == 0) goto B92;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MultiLive.MultiRoomMatchingOrganizer.CreatePrivateRoomRequest>(/* … */);
        if (x8 == 0) goto B92;
        if (x20 == 0) goto B92;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CustomRoomCreateContent.GetSelectedDifficulties(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B92;
        if (x9 == 0) goto B72;

    B70:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B73;
        if (ArmCondition.NE) goto B70;

    B72:
        UnresolvedCall();
        goto B74;

    B73:

    B74:
        CallIndirect(x8);
        CustomRoomCreateContent.ShowConnectingDialog(/* … */);
        if (x8 == 0) goto B76;
        CallIndirect(x9);

    B76:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B91;
        CustomRoomCreateContent.GetSelectedDifficulties(/* … */);
        if (x0 == 0) goto B115;
        if (x1 == 0) goto B116;
        UnresolvedCall();
        // cmp w10, #1
        if (ArmCondition.LT) goto B116;
        if (x1 == 0) goto B92;
        // cmp x11, x8
        // cmp x11, #8
        if (ArmCondition.LO) goto B112;
        // cmp x12, #0x20
        if (ArmCondition.LO) goto B112;

    B84:
        if (ArmCondition.NE) goto B84;

    B112:

    B86:
        if (x8 == 0) goto B93;
        if (x10 != 0) goto B86;
        goto B116;

    B115:

    B116:
        UnresolvedCall();
        LiveSettingData.SaveToStorage(/* … */);

    B91:
        return;

    B92:
        UnresolvedCall();

    B93:
        UnresolvedCall();
    }

    private void OnEndEditTotalPowerMax(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B18;
        // cmp w9, w11
        // cmp w9, w10
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B14;
        goto B12;

    B18:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B19;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        goto B24;

    B13:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.Get(/* … */);

    B24:
        if (x20 == 0) goto B14;

    B12:
        TMPro.TMP_InputField.set_text(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void OnEndEditTotalPowerMin(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B18;
        // cmp w9, w11
        // cmp w9, w10
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B14;
        goto B12;

    B18:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B19;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        goto B24;

    B13:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.Get(/* … */);

    B24:
        if (x20 == 0) goto B14;

    B12:
        TMPro.TMP_InputField.set_text(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void OnFailedReserveRoom(ErrorReason errorReason)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B12;
        CallIndirect(x9);

    B8:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B12;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void OnJoinRoom()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B2:
        if (w8 == 0) goto B14;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B4:
        if (x8 == 0) goto B19;

    B5:
        CallIndirect(x9);

    B19:
        CustomRoomCreateContent.GetSelectedDifficulties(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B18;
        // cmp w12, w11
        if (ArmCondition.LO) goto B18;
        // cmp x10, x9
        if (ArmCondition.NE) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        MultiLive.MultiLiveRoomBase.SendCustomRoomRule(/* … */);
        return;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B15:
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        UnresolvedCall();
        if (x8 != 0) goto B5;
        goto B19;

    B18:
        UnresolvedCall();
    }

    private void OnMatchingFailed(ErrorReason reason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        // cmp w19, #0x196
        if (ArmCondition.EQ) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B13;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B11:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.ShowErrorDialogWithErrorCode(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnMusicSettingIndexChanged(int index)
    {
        return;
    }

    private void OnPlayerInfoSettingIndexChanged(int index)
    {
        // cmp w1, #0
        return;
    }

    private void OnScoreSelectTypeIndexChanged(int index)
    {
        return;
    }

    private void OnScoreTypeIndexChanged(int index)
    {
        return;
    }

    private void OnSuccessReserveRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B19;
        CallIndirect(x9);

    B5:
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B19;
        CallIndirect(x9);
        if (x8 == 0) goto B7;
        CallIndirect(x9);
        return;

    B19:
        UnresolvedCall();
    }

    public void Open()
    {
        return;
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(LiveRuleType liveRuleType, Action onStartCreateRoom, Action<ErrorReason> onFailCreate, Action onSuccessReserveRoom, Action onReserveCancel, Action onJoinReservedRoomAction, Action onClickCancel, MasterMultiLiveLobby lobbyMaster, MultiliveLobbyType multiliveLobbyType, IPrivateMatchOrganizer organizer)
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
        if (x0 == 0) goto B82;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B9;
        // cmp w10, w9
        if (ArmCondition.LO) goto B9;
        // cmp x8, x0
        if (ArmCondition.EQ) goto B26;

    B9:
        UnresolvedCall();
        CallConstructor<MultiLive.MultiRoomMatchingOrganizer>(/* … */);
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<MultiLive.MultiRoomMatchingOrganizer.CreatePrivateRoomRequest>(/* … */);
        if (x21 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B31;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        WordingManager.Get(/* … */);
        ConnectingSubWindowDialog.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B32;
        ConnectingSubWindowDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B36;
        UnresolvedCall();
        CustomRoomCreateContent.SetupDifficultyCheckBox(/* … */);
        CustomRoomCreateContent.SetupTotalPowerMaxInputField(/* … */);
        if (x0 == 0) goto B37;
        UnityEngine.UI.ScrollRect.set_verticalNormalizedPosition(/* … */);
        return;

    B26:
        UnresolvedCall();
        goto B10;

    B82:
        UnresolvedCall();
        goto B78;

    B27:
        UnresolvedCall();
        goto B78;

    B28:
        UnresolvedCall();
        goto B78;

    B29:
        UnresolvedCall();
        goto B78;

    B30:
        UnresolvedCall();
        goto B78;

    B31:
        UnresolvedCall();
        goto B78;

    B32:
        UnresolvedCall();
        goto B78;

    B33:
        UnresolvedCall();
        goto B78;

    B34:
        UnresolvedCall();
        goto B78;

    B35:
        UnresolvedCall();
        goto B78;

    B36:
        UnresolvedCall();
        goto B78;

    B37:
        UnresolvedCall();
        goto B78;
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
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B77;
        UnresolvedCall();
        if (x8 == 0) goto B74;
        CallIndirect(x9);

    B74:
        UnresolvedCall();
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        TailCall(CP.LogUtility.LogException);

    B77:
        UnresolvedCall();
        UnresolvedCall();

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupDifficultyCheckBox()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 == 0) goto B16;
        if (x20 != 0) goto B17;
        goto B8;

    B16:
        UnresolvedCall();
        if (x20 != 0) goto B17;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);
    }

    private void SetupTotalPowerMaxInputField()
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
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, w10
        // cmp w8, w9
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        if (x21 != 0) goto B11;
        goto B35;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B35;

    B11:
        TMPro.TMP_InputField.set_text(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, w10
        // cmp w8, w9
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        if (x20 != 0) goto B19;
        goto B35;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B35;

    B19:
        TMPro.TMP_InputField.set_text(/* … */);

    B20:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B35;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B35;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B35;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B35;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B35;
        TMPro.TMP_InputField.set_contentType(/* … */);
        if (x0 == 0) goto B35;
        TMPro.TMP_InputField.set_contentType(/* … */);
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B35;
        if (x20 == 0) goto B35;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B35;
        if (x20 == 0) goto B35;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        return;

    B35:
        UnresolvedCall();
    }

    private void ShowConnectingDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        ConnectingSubWindowDialog.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.ConnectingSubWindowDialog.Setup);

    B6:
        UnresolvedCall();
    }

}
