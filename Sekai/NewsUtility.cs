// Sekai.NewsUtility
namespace Sekai;

class NewsUtility
{
    public static bool ExistUnreads()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x8 != 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        ReadHistoryData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B27;
        if (x20 == 0) goto B27;
        // cmp w8, #1
        if (x19 == 0) goto B18;
        if (ArmCondition.LT) goto B24;
        goto B14;

    B12:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;

    B13:
        // cmp w21, w8
        if (ArmCondition.GE) goto B24;

    B14:
        if (x26 == 0) goto B27;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B12;
        goto B13;

    B18:
        if (ArmCondition.LT) goto B24;

    B20:
        if (x24 == 0) goto B27;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        // cmp w19, w8
        if (ArmCondition.LT) goto B20;

    B24:

    B25:
        return Result();

    B26:
        goto B25;

    B27:
        UnresolvedCall();
    }

    public static bool HasQueryString(string url)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(System.String.Contains);

    B4:
        UnresolvedCall();
    }

    private static UniTask<bool> SyncTimeAsyncInternal()
    {
        // Async MoveNext: 1372 bytes, 68 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.GetSystemAPI..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1488 bytes total.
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
        return Result();
    }

    public static UniTask<bool> UpdateAsync(Object lockObject)
    {
        // Async MoveNext: 1384 bytes, 72 blocks, 23 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.NewsUtility.SyncTimeAsyncInternal x1
        // Async call: Sekai.NewsUtility.UpdateAsyncInternal x1
        // Async call: Sekai.ScreenLayerNetworkIndicator.Release x1
        // Async call: Sekai.ScreenManager.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: UnityEngine.Object.op_Inequality x3
        // Generated implementations: 2, 1476 bytes total.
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
        return Result();
    }

    private static UniTask<bool> UpdateAsyncInternal()
    {
        // Async MoveNext: 2428 bytes, 124 blocks, 43 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.GetInformationAPI..ctor x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestampForNews x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x3
        // Async call: System.Object..ctor x2
        // Generated implementations: 8, 3032 bytes total.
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
        return Result();
    }

    public static UserNews[] get_ValidateData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

}
