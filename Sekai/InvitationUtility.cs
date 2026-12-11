// Sekai.InvitationUtility
namespace Sekai;

class InvitationUtility
{
    public static void CancelNoticeView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B15;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x19 == 0) goto B16;
        TailCall(Sekai.ScreenLayerInsertNoti.CancelFriendInvite);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public static void Delete(string invitationId, bool isApprove, APICore<A, B>.OnAPIEventHandler onFinish, bool showIndicator = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<DeleteUserInvitationAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public static T DeserializeInviteOptionData<T>(string optionData)
    {
        if (x8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CP.JsonSerializer.FromJson<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public static int GetReceivedCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B5;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static List<UserInvitation> GetReceivedList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static void RequestList(APICoreParam.AfterErrorDetectionType detectionType, APICore<A, B>.OnAPIEventHandler onFinish, Action onInterruption)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<GetUserInvitationAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B4;
        // cmp w20, #2
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public static void Send(long opponentUserId, InvitationType invitationType, string roomId, string optionalData, APICore<A, B>.OnAPIEventHandler onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<PostUserInvitationAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public static string SerializeInviteOptionData<T>(T option)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        CP.JsonSerializer.ToJson(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public static void ShowInviteJoinFailedDialog(InvitationType invitationType, InvitationJoinOrganizer.ErrorReason reason, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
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

    B31:
        // cmp w20, #4
        // cmp w21, #3
        if (ArmCondition.GT) goto B39;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B4;
        // cmp w21, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w21, #3
        if (ArmCondition.NE) goto B23;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        goto B46;

    B39:
        // cmp w21, #4
        if (ArmCondition.EQ) goto B6;
        // cmp w21, #5
        if (ArmCondition.EQ) goto B14;
        // cmp w21, #6
        if (ArmCondition.NE) goto B23;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = UserDataManager.MultiLivePenaltyEndAt;
        if (x19 == 0) goto B19;

    B23:
        return;

    B4:
        if (x19 == 0) goto B23;
        TailJumpIndirect(x2);

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        goto B46;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        goto B46;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;

    B46:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    public static void TransitionInviteContent(UserInvitation userInvitation)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B30;

    B4:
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
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;

    B12:
        if (w8 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;
        ScreenManager.CloseDialogs(/* … */);
        if (x19 == 0) goto B30;
        _ = UserInvitation.InvitationType;
        // cmp w8, #2
        if (ArmCondition.LO) goto B20;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B24;
        if (w0 != 0) goto B25;
        Multiplay.MultiLiveUtility.GetMultiRoomSelectScreenType(/* … */);
        TailCall(Sekai.Multiplay.MultiLiveUtility.TransitionMatchingRoom);

    B20:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TailCall(Sekai.VirtualLiveUtility.TransitionLobby);

    B24:
        TailCall(Sekai.Multiplay.MultiLiveUtility.TransitionMatchingRoom);

    B25:
        return;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B27:
        if (x20 == 0) goto B30;
        ScreenLayerScenario.ForceFinishAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w8 != 0) goto B14;
        goto B13;

    B30:
        UnresolvedCall();
    }

}
