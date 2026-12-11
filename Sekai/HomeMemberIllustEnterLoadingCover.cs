// Sekai.HomeMemberIllustEnterLoadingCover
namespace Sekai;

class HomeMemberIllustEnterLoadingCover
{
    private static GameObject GetHolder()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnityEngine.Object.set_hideFlags(/* … */);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private static bool HasAnyDisplaySlot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x19 == 0) goto B22;

    B5:
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.LT) goto B12;
        goto B21;

    B11:
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.GE) goto B21;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B19;
        goto B23;

    B18:
        CallIndirect(x8);
        if (x0 == 0) goto B23;

    B19:
        // cmp w8, #0
        if (ArmCondition.LE) goto B5;

    B21:
        return Result();

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    private static bool IsLoadingShownOrWaitedEnough(ScreenLayerLoading loading, float startTime)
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
        if (x19 == 0) goto B10;
        // cmp w8, #4
        if (ArmCondition.NE) goto B9;
        return Result();

    B9:
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        return Result();

    B10:
        UnresolvedCall();
    }

    public static void Release()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w9, #1
        if (ArmCondition.NE) goto B15;

    B6:
        if ((w9 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B8:
        _ = ScreenManager.ExistsInstance;
        if (w0 == 0) goto B15;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.ScreenManager.ReleaseLoadingScreen);

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B14:
        UnresolvedCall();
        _ = ScreenManager.ExistsInstance;
        if (w0 != 0) goto B9;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private static UniTask ReleaseAfterLimitAsync(int generation)
    {
        // Async MoveNext: 1312 bytes, 74 blocks, 33 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.HomeMemberIllustEnterLoadingCover.Release x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask ShowIfEnterMemberIllustAsync()
    {
        // Async MoveNext: 1216 bytes, 66 blocks, 27 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.HomeMemberIllustEnterLoadingCover.Release x1
        // Generated implementations: 2, 1228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask ShowIfEnterMemberIllustCoreAsync()
    {
        // Async MoveNext: 1548 bytes, 83 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.HomeMemberIllustEnterLoadingCover.GetHolder x1
        // Async call: Sekai.HomeMemberIllustEnterLoadingCover.HasAnyDisplaySlot x1
        // Async call: Sekai.ScreenLayerLoading.SetupLoading x1
        // Async call: Sekai.ScreenManager.IsActiveScreen x1
        // Async call: Sekai.ScreenManager.ShowLoadingScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1560 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask WaitUntilLoadingShownAsync(ScreenLayerLoading loading)
    {
        // Async MoveNext: 1084 bytes, 60 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.HomeMemberIllustEnterLoadingCover.<>c__DisplayClass12_0..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Generated implementations: 3, 1344 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static bool WillEnterMemberIllust()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.HomeMemberIllustEnterLoadingCover.HasAnyDisplaySlot);

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool get_IsShown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private static void set_IsShown(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

}
