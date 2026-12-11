// Sekai.HomeMemberIllustEnterPreparer
namespace Sekai;

class HomeMemberIllustEnterPreparer
{
    public HomeMemberIllustEnterPreparer(ScreenLayerHome home)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public bool BeginBoot(out int generation)
    {
        return Result();
    }

    private bool CanPrepareBeforeEnter(HomeMemberIllustView view)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B10:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Transform.parent;
        if (w9 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B14:
        return Result();

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B16:
        if (x19 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        return Result();

    B19:
        // cmp w8, #2
        return Result();

    B20:
        UnresolvedCall();
    }

    public UniTask<bool> LoadCurrentIllustWithLimitAsync(CancellationToken ct)
    {
        // Async MoveNext: 1844 bytes, 105 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: Sekai.HomeBoundedWait.RunAndNotifyAsync x1
        // Async call: Sekai.HomeMemberIllustEnterPreparer.WaitUntilFinishedOrLimitAfterHoldAsync x1
        // Async call: Sekai.ScreenLayerHome.get_MemberIllustView x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 5, 2168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    public UniTask PreloadEnterAssetsAsync(CancellationToken ct)
    {
        // Async MoveNext: 3376 bytes, 214 blocks, 87 conditional branches.
        // Async call: Sekai.HomeMemberIllustView.PreloadMemorialMovieAsync x1
        // Async call: Sekai.ScreenLayerHome.PredownloadMemberIllustEffectBundleAsync x1
        // Async call: Sekai.ScreenLayerHome.get_MemberIllustView x1
        // Generated implementations: 2, 3388 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PreloadEnterResourcesOnBootAsync(int generation, CancellationToken ct)
    {
        // Async MoveNext: 2340 bytes, 142 blocks, 56 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.HomeMemberIllustEnterPreparer.PrepareMovieFirstFrameAsync x1
        // Async call: Sekai.HomeMemberIllustView.LoadSlots x1
        // Async call: Sekai.ScreenLayerHome.ShouldEnterMemberIllustMode x1
        // Async call: Sekai.ScreenLayerHome.get_MemberIllustView x1
        // Generated implementations: 2, 2352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PreloadOnBootAsync(int generation)
    {
        // Async MoveNext: 1328 bytes, 72 blocks, 27 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: Sekai.HomeBoundedWait.RunAsync x1
        // Async call: Sekai.ScreenLayerHome.get_MemberIllustView x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 3, 1552 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PrepareBeforeEnterAsync(object stackObject)
    {
        // Async MoveNext: 1812 bytes, 122 blocks, 43 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.HomeBoundedWait.RunAsync x1
        // Async call: Sekai.HomeMemberIllustEnterPreparer.CanPrepareBeforeEnter x1
        // Async call: Sekai.HomeMemberIllustView.LoadSlots x1
        // Async call: Sekai.ScreenLayerHome.ShouldEnterMemberIllustMode x1
        // Async call: Sekai.ScreenLayerHome.get_MemberIllustView x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 3, 1864 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PrepareMemorialMovieWithTimeoutAsync(HomeMemberIllustView view, int generation, CancellationToken ct)
    {
        // Async MoveNext: 3068 bytes, 184 blocks, 76 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: Sekai.HomeMemberIllustEnterPreparer.PrepareMovieFirstFrameAsync x1
        // Async call: Sekai.HomeMemberIllustView.ParkUnder x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Transform.get_parent x1
        // Generated implementations: 2, 3080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PrepareMovieFirstFrameAsync(HomeMemberIllustView view, string label, CancellationToken ct)
    {
        // Async MoveNext: 1772 bytes, 99 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: Sekai.HomeMemberIllustView.PrepareMemorialMovieFirstFrameAsync x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x2
        // Generated implementations: 2, 1784 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ReleaseUnheldMovieAndReturnViewAsync(HomeMemberIllustView view, int generation)
    {
        // Async MoveNext: 2064 bytes, 144 blocks, 60 conditional branches.
        // Async call: Sekai.HomeMemberIllustView.ReturnFromParking x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Generated implementations: 2, 2076 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<bool> TryStartMovieWithLimitAsync(CancellationToken ct)
    {
        // Async MoveNext: 1292 bytes, 64 blocks, 22 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: Sekai.HomeBoundedWait.RunAsync x1
        // Async call: Sekai.ScreenLayerHome.get_MemberIllustView x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 3, 1572 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    private UniTask WaitUntilFinishedOrLimitAfterHoldAsync(Func<bool> isFinished, float limitSeconds, CancellationToken ct)
    {
        // Async MoveNext: 1108 bytes, 60 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1308 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    // Generated implementations without a unique parent method: 4.
}
