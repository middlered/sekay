// Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer
namespace Sekai.Mysekai.Multi;

class MultiRoomMatchingOrganizer
{
    public MultiRoomMatchingOrganizer()
    {
        TailCall(System.Object..ctor);
    }

    protected void CancelCore()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        CallIndirect(x9);

    B9:
        Mysekai.Multi.MultiRoomMatchingOrganizer.Destroy(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public bool CancelMatching()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = System.Threading.CancellationTokenSource.Token;
        if (w8 == 0) goto B8;
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B32;

    B6:
        // cmp w8, #3
        if (ArmCondition.NE) goto B12;
        return Result();

    B8:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B9:
        if (x0 == 0) goto B28;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B28;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B32:
        return Result();

    B12:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B34;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B16:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B34;
        // cmp w8, #5
        if (ArmCondition.NE) goto B21;
        return Result();

    B34:
        Mysekai.Multi.MultiRoomMatchingOrganizer.Destroy(/* … */);
        return Result();

    B21:
        _ = CP.Realtime.Room.IsJoining;
        if (w0 == 0) goto B26;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B28;
        // fcmp s0, s2
        if (ArmCondition.PL) goto B27;
        return Result();

    B26:
        if (x8 == 0) goto B28;

    B27:
        Mysekai.Multi.MultiRoomMatchingOrganizer.CancelCore(/* … */);
        return Result();

    B28:
        UnresolvedCall();
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B15;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B19:
        if (w8 == 0) goto B14;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x0 == 0) goto B16;
        Mysekai.Multi.MatchingController.Destroy(/* … */);
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void Disconnect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private UserMysekaiRoomRequest GetUserMysekaiRoomRequest()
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
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiRoomRequest>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.RoomProperty>(/* … */);
        CallConstructor<CP.Realtime.SyncProperty.Meta>(/* … */);
        if (x21 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x20 == 0) goto B7;
        CP.Realtime.SyncProperty.ImportKeyMap(/* … */);
        UnresolvedCall();
        CallConstructor<ApiData.DiarkisDynamicProperty>(/* … */);
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        if (x21 == 0) goto B7;
        CP.Realtime.SyncProperty.PackToObject(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B7;
        UnresolvedCall();
        Mysekai.MysekaiBGMSelectUtility.ConvertMusicPlaySettingsToFixtureSettingList(/* … */);
        CP.Realtime.SyncProperty.AddSendData<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    protected virtual void OnComplete()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected void OnFailed()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (x8 == 0) goto B15;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B3:
        if (w8 == 0) goto B17;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.LogUtility.LogError(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B11:
        if (w8 == 0) goto B23;

    B12:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B24;
        goto B38;

    B14:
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
        if (x8 != 0) goto B2;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B17:
        UnresolvedCall();
        goto B4;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B20:
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        CallIndirect(x9);
        if (w8 != 0) goto B12;

    B23:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B38;

    B24:
        ScreenManager.FadeIn(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B38;
        ScreenManager.EnableTapScreenForce(/* … */);
        // cmp w9, #0x193
        if (ArmCondition.NE) goto B33;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B38;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x8 == 0) goto B37;
        TailJumpIndirect(x2);

    B33:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B38;
        ScreenManager.Show1ButtonDialog<object>(/* … */);

    B37:
        return;

    B38:
        UnresolvedCall();
    }

    private void Setup()
    {
        Mysekai.Multi.MatchingController.GetOrCreateInstance(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        return;

    B2:
        UnresolvedCall();
    }

    public void StartRandomRoomMatching(Action onJoinComplete, Action onMatchingFailed, MultiRoomMatchingOrganizer.Mode mode = (MultiRoomMatchingOrganizer.Mode)1)
    {
        // Generated implementations: 1, 588 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.MultiRoomMatchingOrganizer.<>c__DisplayClass28_0>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        Mysekai.Multi.MatchingController.GetOrCreateInstance(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B14;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x20 == 0) goto B14;
        // cmp w23, #1
        Mysekai.Multi.MatchingController.StartSelectRoomMatching(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B8:
        if (x0 == 0) goto B14;
        _ = System.Threading.CancellationTokenSource.Token;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        Mysekai.Multi.MultiRoomMatchingOrganizer.GetUserMysekaiRoomRequest(/* … */);
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiRoomRandomVisitApi>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B14;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void StartSelectRoomMatching(long mysekaiOwnerUserId, Action onJoinComplete, Action onMatchingFailed, MultiRoomMatchingOrganizer.Mode mode = (MultiRoomMatchingOrganizer.Mode)1)
    {
        // Generated implementations: 1, 712 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.MultiRoomMatchingOrganizer.<>c__DisplayClass27_0>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        Mysekai.Multi.MatchingController.GetOrCreateInstance(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B14;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x20 == 0) goto B14;
        // cmp w23, #1
        Mysekai.Multi.MatchingController.StartSelectRoomMatching(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B8:
        if (x0 == 0) goto B14;
        _ = System.Threading.CancellationTokenSource.Token;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        Mysekai.Multi.MultiRoomMatchingOrganizer.GetUserMysekaiRoomRequest(/* … */);
        UnresolvedCall();
        CallConstructor<Api.GetUserMysekaiRoomApi>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B14;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public MultiRoomMatchingOrganizer.ErrorReasons get_ErrorReason()
    {
        return Result();
    }

    public bool get_IsJoining()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.NE) goto B4;

    B3:
        return Result();

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B8:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B6;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B3;
        TailCall(CP.Realtime.Room.get_IsJoining);

    B12:
        UnresolvedCall();
    }

    public MatchingController get_MatchingController()
    {
        return Result();
    }

    public MultiRoomMatchingOrganizer.Status get_MatchingStatus()
    {
        return Result();
    }

    public MultiRoomMatchingOrganizer.Mode get_PlayMode()
    {
        return Result();
    }

    protected void set_ErrorReason(MultiRoomMatchingOrganizer.ErrorReasons value)
    {
        return;
    }

    protected void set_MatchingController(MatchingController value)
    {
        TailCall(Unresolved);
    }

    protected void set_MatchingStatus(MultiRoomMatchingOrganizer.Status value)
    {
        return;
    }

    private void set_PlayMode(MultiRoomMatchingOrganizer.Mode value)
    {
        return;
    }

}
