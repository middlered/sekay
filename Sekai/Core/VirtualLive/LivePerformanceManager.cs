// Sekai.Core.VirtualLive.LivePerformanceManager
namespace Sekai.Core.VirtualLive;

class LivePerformanceManager
{
    public LivePerformanceManager()
    {
        TailCall(System.Object..ctor);
    }

    public UniTask ChangeStateAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 3876 bytes, 279 blocks, 140 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Sekai.BaseVirtualLiveData.GetCharacterIds x2
        // Async call: Sekai.Core.VirtualLive.LivePerformanceManager.GetCurrentLiveElapsedTime x2
        // Async call: Sekai.Core.VirtualLive.StateExt.CalculateCurrentStateIndex x1
        // Async call: Sekai.Core.VirtualLive.StateExt.CalculateCurrentStateTime x1
        // Generated implementations: 2, 3888 bytes total.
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

    private void CheckAndChangeState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.VirtualLive.LivePerformanceManager.GetCurrentLiveElapsedTime(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.VirtualLive.StateExt.CalculateCurrentStateIndex(/* … */);
        if (x21 == 0) goto B21;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.NE) goto B22;

    B21:
        return;

    B11:
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.EQ) goto B21;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        if (x0 == 0) goto B15;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B15:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private void CheckLiveError()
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

    B2:
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B35;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B35;
        if (x20 == 0) goto B40;
        if (x8 == 0) goto B15;
        if (w8 == 0) goto B41;
        if (x9 == 0) goto B15;
        // cmp w11, w10
        if (ArmCondition.LO) goto B15;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B21;

    B15:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        Core.VirtualLive.StateExt.CalculateLiveTime(/* … */);
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x19 == 0) goto B24;

    B20:
        _ = MasterVirtualLiveBeginnerSchedule.FirstLiveEndTimeStamp;
        _ = MasterVirtualLiveBeginnerSchedule.FirstLiveStartTimeStamp;
        goto B26;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Core.VirtualLive.StateExt.CalculateLiveTime(/* … */);
        if (x19 != 0) goto B20;

    B24:
        if (x21 == 0) goto B40;

    B26:
        System.Int64.ToString(/* … */);
        System.Int64.ToString(/* … */);
        System.String.Concat(/* … */);
        System.Int64.ToString(/* … */);
        System.Int64.ToString(/* … */);
        System.String.Concat(/* … */);
        // fcmp s0, s1
        if (ArmCondition.LT) goto B35;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B29:
        if (w8 == 0) goto B38;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CP.LogUtility.LogError(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
    }

    private long GetCurrentLiveElapsedTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B8;
        if (w9 == 0) goto B15;
        if (x9 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.LO) goto B8;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B10;

    B8:
        if (x0 == 0) goto B14;
        TailJumpIndirect(x2);

    B10:
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public LiveData GetLiveData(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;
        goto B47;

    B5:
        // cmp w25, w8
        if (ArmCondition.GE) goto B39;

    B47:
        if (x20 == 0) goto B45;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B14;
        goto B5;

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B5;

    B14:
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B23;
        goto B45;

    B22:
        CallIndirect(x8);
        if (x0 == 0) goto B45;

    B23:
        if (x8 == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        // cmp w21, w19
        if (ArmCondition.NE) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B42;
        goto B40;

    B39:

    B40:
        return Result();

    B41:
        CallIndirect(x8);
        if (x0 == 0) goto B40;

    B42:
        // cmp w10, w9
        if (ArmCondition.LO) goto B44;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B40;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
    }

    public void Load()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        SoundManager.StopBGM(/* … */);
        if (x0 == 0) goto B28;
        Core.VirtualLive.MusicVideoManager.Load(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        if (x9 == 0) goto B32;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B9;

    B32:
        UnresolvedCall();
        CallIndirect(x9);
        if (x8 != 0) goto B14;
        goto B28;

    B34:
        CallIndirect(x9);
        if (x8 == 0) goto B28;

    B14:
        goto B17;

    B15:
        UnresolvedCall();

    B16:
        CallIndirect(x8);
        if (x8 == 0) goto B28;

    B17:
        // cmp w20, w9
        if (ArmCondition.GE) goto B25;
        if (x21 == 0) goto B28;
        if (x9 == 0) goto B15;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;
        goto B15;

    B24:
        goto B16;

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        SoundManager.PlayVirtualLiveSE(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        SoundManager.PlayVirtualLiveSE(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

    public void OnPause()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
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

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        SoundManager.StopVoiceAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.SoundManager.PauseVirtualLive);

    B13:
        UnresolvedCall();
    }

    public void OnResume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        SoundManager.ResumeVirtualLive(/* … */);
        if (x8 == 0) goto B34;
        Core.VirtualLive.LivePerformanceManager.GetCurrentLiveElapsedTime(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Core.VirtualLive.StateExt.CalculateCurrentStateIndex(/* … */);
        if (x21 == 0) goto B35;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.NE) goto B21;

    B12:
        Core.VirtualLive.LivePerformanceManager.GetCurrentLiveElapsedTime(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Core.VirtualLive.StateExt.CalculateCurrentStateTime(/* … */);
        if (x19 == 0) goto B34;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B28;

    B20:
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.EQ) goto B12;

    B21:
        if (x20 == 0) goto B31;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B30;

    B27:

    B28:
        TailJumpIndirect(x3);

    B29:

    B30:
        CallIndirect(x8);

    B31:
        if (x0 == 0) goto B33;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B33:

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    public void OnTriggerTimeEvent(IPersistentEvent timeEvent, float duration)
    {
        // Generated implementations: 1, 424 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B45;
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

    B45:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B6:
        if (w8 == 0) goto B24;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B21;
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B39;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x1 == 0) goto B21;
        // cmp w9, w11
        if (ArmCondition.LO) goto B17;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B25;

    B17:
        // cmp w9, w11
        if (ArmCondition.LO) goto B19;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B28;

    B19:
        // cmp w9, w11
        if (ArmCondition.LO) goto B21;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B31;

    B21:
        return;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B24:
        UnresolvedCall();
        goto B7;

    B25:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        Core.VirtualLive.AvatarManager.StartJumpTime(/* … */);
        goto B34;

    B28:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        Core.VirtualLive.AvatarManager.StartActionTime(/* … */);
        goto B34;

    B31:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        Core.VirtualLive.AvatarManager.StartPenlightTime(/* … */);

    B34:
        UnresolvedCall();
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        ScreenLayerVirtualLiveFrontView.SetActiveTimeEventButton(/* … */);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        // fcmp s0, s1
        Cysharp.Threading.Tasks.UniTask.Delay(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.ContinueWith(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B39:
        UnresolvedCall();
    }

    public bool OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        Core.VirtualLive.LivePerformanceManager.CheckAndChangeState(/* … */);
        Core.VirtualLive.LivePerformanceManager.GetCurrentLiveElapsedTime(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Core.VirtualLive.StateExt.CalculateCurrentStateIndex(/* … */);
        if (x21 == 0) goto B12;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.EQ) goto B15;

    B12:
        return Result();

    B13:
        return Result();

    B14:
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.NE) goto B12;

    B15:
        Core.VirtualLive.LivePerformanceManager.GetCurrentLiveElapsedTime(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Core.VirtualLive.StateExt.CalculateCurrentStateTime(/* … */);
        if (x2 == 0) goto B12;
        UnresolvedCall();
        return Result();
    }

    public void Setup(VirtualLiveController controller)
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B19;
        Core.VirtualLive.MusicVideoManager.Setup(/* … */);
        if (x8 == 0) goto B19;
        if (w8 == 0) goto B29;
        if (x1 == 0) goto B12;

    B28:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B36;
        goto B38;

    B29:
        UnresolvedCall();
        if (x1 != 0) goto B28;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B38;

    B36:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.MasterOfCeremonyTimelineManager>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B19;
        Core.VirtualLive.MasterOfCeremonyTimelineManager.Setup(/* … */);

    B38:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.MasterOfCeremonyManager>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B19;
        Core.VirtualLive.MasterOfCeremonyManager.Setup(/* … */);
        Core.VirtualLive.StateFactory.Create(/* … */);
        TailCall(Unresolved);

    B19:
        UnresolvedCall();
    }

    public void StartLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B4:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void TryChangeSekai(int currentIndex, float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B46:
        if (x9 == 0) goto B44;
        // cmp w8, w10
        if (ArmCondition.GE) goto B43;
        // cmp w10, w20
        if (ArmCondition.LS) goto B45;
        // cmp w8, w10
        if (ArmCondition.HS) goto B45;
        if (x21 == 0) goto B44;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B43;
        if (x20 == 0) goto B44;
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
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B43;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w23, w8
        if (ArmCondition.EQ) goto B43;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        SoundManager.PlayVirtualLiveSE(/* … */);
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        CallIndirect(x9);

    B43:
        return;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
    }

    public void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B4:
        if (x21 == 0) goto B12;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);

    B12:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        SoundManager.StopSE(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        SoundManager.StopSE(/* … */);
        if (x0 == 0) goto B18;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.UnLoad);

    B18:
        UnresolvedCall();
    }

    public VirtualLiveController get_Controller()
    {
        return Result();
    }

    public bool get_EnableForward()
    {
        return Result();
    }

    public bool get_IsTimelineMC()
    {
        return Result();
    }

    public bool get_IsTransitionState()
    {
        return Result();
    }

    public MasterOfCeremonyManager get_MasterOfCeremonyManager()
    {
        return Result();
    }

    public MasterOfCeremonyTimelineManager get_MasterOfCeremonyTimelineManager()
    {
        return Result();
    }

    public MusicVideoManager get_MusicVideo()
    {
        return Result();
    }

    public Action<int[]> get_OnChangeAppearanceCharacters()
    {
        return Result();
    }

    public Action get_OnErrorLive()
    {
        return Result();
    }

    public Action get_OnFinishLive()
    {
        return Result();
    }

    private void set_Controller(VirtualLiveController value)
    {
        TailCall(Unresolved);
    }

    public void set_EnableForward(bool value)
    {
        return;
    }

    private void set_IsTimelineMC(bool value)
    {
        return;
    }

    public void set_IsTransitionState(bool value)
    {
        return;
    }

    private void set_MasterOfCeremonyManager(MasterOfCeremonyManager value)
    {
        TailCall(Unresolved);
    }

    private void set_MasterOfCeremonyTimelineManager(MasterOfCeremonyTimelineManager value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicVideo(MusicVideoManager value)
    {
        TailCall(Unresolved);
    }

    public void set_OnChangeAppearanceCharacters(Action<int[]> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnErrorLive(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnFinishLive(Action value)
    {
        TailCall(Unresolved);
    }

}
