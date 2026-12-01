// Sekai.PrivateRoomCreateDialog
namespace Sekai;

class PrivateRoomCreateDialog
{
    public PrivateRoomCreateDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        DialogBase.Close(/* … */);

    B6:
        return;
        goto B9;
        goto B9;

    B9:
        // cmp w1, #1
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B12;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CloseConnectingDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B9:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnCancelConnectDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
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
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w9 == 0) goto B22;

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;
        goto B17;

    B21:
        UnresolvedCall();
        if (w9 != 0) goto B20;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B23:
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        UnresolvedCall();

    B17:
        TailJumpIndirect(x2);

    B18:
        UnresolvedCall();
    }

    protected override void OnClickCancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B14;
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

    B14:
        TailCall(Sekai.Common2ButtonDialog.OnClickCancel);
    }

    public void OnClickCopy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        RoomIDCopyCompleteSubWindowDialog.Create(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.GUIUtility.set_systemCopyBuffer(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x20 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B4:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B12;
        if (w8 != 0) goto B24;
        UnresolvedCall();
        CallConstructor<MultiLive.MultiRoomMatchingOrganizer.CreatePrivateRoomRequest>(/* … */);
        if (x8 == 0) goto B25;
        if (x20 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B25;
        if (x9 == 0) goto B21;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B9;
        goto B21;

    B12:
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if (w0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PartyMatchingOrganizer.CreatePrivateRoomRequest>(/* … */);
        if (x8 == 0) goto B25;
        if (x20 == 0) goto B25;
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B25;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);

    B24:
        PrivateRoomCreateDialog.ShowConnectingDialog(/* … */);
        return;

    B25:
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
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B3:
        Common2ButtonDialog.OnClickOK(/* … */);
        if (x8 == 0) goto B9;

    B4:
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B11:
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        UnresolvedCall();
        Common2ButtonDialog.OnClickOK(/* … */);
        if (x8 != 0) goto B4;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnMatchingFailed(ErrorReason reason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #0x196
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B12;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B14:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.ShowErrorDialogWithErrorCode);

    B13:
        UnresolvedCall();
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
        if (x0 == 0) goto B18;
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
        if (x20 == 0) goto B18;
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
        if (x20 == 0) goto B18;
        CallIndirect(x9);
        Common2ButtonDialog.Open(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public override void Open()
    {
        return;
    }

    public void Setup(MasterMultiLiveLobby lobbyMaster, MultiliveLobbyType multiliveLobbyType, IPrivateMatchOrganizer organizer)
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

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B37;
        System.String.Format(/* … */);
        if (x23 == 0) goto B38;
        CallIndirect(x9);
        if (x21 == 0) goto B9;
        // cmp w22, #1
        if (ArmCondition.EQ) goto B19;
        if (w22 != 0) goto B33;
        // cmp w11, w10
        if (ArmCondition.HS) goto B20;
        goto B33;

    B9:
        if (w22 == 0) goto B73;
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PartyMatchingOrganizer>(/* … */);
        UnresolvedCall();
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PartyMatchingOrganizer.CreatePrivateRoomRequest>(/* … */);
        if (x8 == 0) goto B42;
        if (x21 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B44;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B32;

    B19:
        // cmp w11, w10
        if (ArmCondition.LO) goto B33;

    B20:
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        goto B33;

    B73:
        UnresolvedCall();
        CallConstructor<MultiLive.MultiRoomMatchingOrganizer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MultiLive.MultiRoomMatchingOrganizer.CreatePrivateRoomRequest>(/* … */);
        if (x21 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B41;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        goto B33;

    B31:

    B32:
        CallIndirect(x8);

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B39;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        return;

    B37:
        UnresolvedCall();
        goto B70;

    B38:
        UnresolvedCall();
        goto B70;

    B39:
        UnresolvedCall();
        goto B70;

    B40:
        UnresolvedCall();
        goto B70;

    B41:
        UnresolvedCall();
        goto B70;

    B42:
        UnresolvedCall();
        goto B70;

    B43:
        UnresolvedCall();
        goto B70;

    B44:
        UnresolvedCall();
        goto B70;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B69;
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        CP.LogUtility.LogException(/* … */);
        return;

    B69:
        UnresolvedCall();
        UnresolvedCall();

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ShowConnectingDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

}
