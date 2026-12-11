// Sekai.Utility.ScreenUtility
namespace Sekai.Utility;

class ScreenUtility
{
    private static bool IsHomeActive(ScreenLayerHome home)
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
        if (x19 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.get_activeInHierarchy);

    B9:
        UnresolvedCall();
    }

    private static bool IsHomeActiveOrWaitOver(ScreenLayerHome home, float deadline)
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
        if (x19 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B10:
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s8
        return Result();

    B11:
        UnresolvedCall();
    }

    public static UniTask RunWhenHomeActiveAsync(ScreenLayerHome home, Action onHomeActive)
    {
        // Async MoveNext: 1672 bytes, 110 blocks, 43 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Utility.ScreenUtility.IsHomeActive x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.get_activeInHierarchy x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Generated implementations: 3, 1700 bytes total.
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

    public static void ToAnotherVocalShop(int targetMusicId = 0, int targetMusicVocalId = 0)
    {
        // Generated implementations: 2, 288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B49;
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

    B49:
        if (w20 == 0) goto B54;
        UnresolvedCall();
        CallConstructor<ScreenLayerAnotherVocalShop.BootArg>(/* … */);
        if (w8 != 0) goto B52;

    B51:
        UnresolvedCall();

    B52:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return;

    B54:
        if (w8 != 0) goto B52;
        goto B51;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B9;
        if (w9 == 0) goto B35;
        if (x1 != 0) goto B39;
        goto B36;

    B35:
        UnresolvedCall();
        if (x1 != 0) goto B39;

    B36:
        if (w10 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B41;
        if (x1 != 0) goto B45;
        goto B42;

    B41:
        UnresolvedCall();
        if (x1 != 0) goto B45;

    B42:
        if (w10 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x19 == 0) goto B32;
        CallIndirect(x9);
        return;

    B32:
        UnresolvedCall();
    }

    public static void ToCostumeShop()
    {
        // Generated implementations: 3, 348 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B46;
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

    B46:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B47;
        if (w9 == 0) goto B48;
        if (x20 != 0) goto B43;
        goto B40;

    B47:
        goto B52;

    B48:
        UnresolvedCall();
        if (x20 != 0) goto B43;

    B40:
        if (w10 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B50;
        if (x21 != 0) goto B51;
        goto B15;

    B50:
        UnresolvedCall();
        if (x21 != 0) goto B51;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B51:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B52:
        if (x19 == 0) goto B36;
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.ChangeUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B25:
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B27:
        if (w8 == 0) goto B59;

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        CP.LogUtility.LogError(/* … */);
        return;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B57;

    B59:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B36:
        UnresolvedCall();
    }

    public static void ToMusicShop(int targetMusicId = 0)
    {
        // Generated implementations: 2, 288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B49;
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

    B49:
        if (w20 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<ScreenLayerMusicShop.BootArg>(/* … */);
        if (w8 != 0) goto B52;

    B51:
        UnresolvedCall();

    B52:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        ScreenManager.IsInstantiatedScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B58;
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        ScreenManager.PreloadUIScreen(/* … */);

    B58:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return;

    B62:
        if (w8 != 0) goto B52;
        goto B51;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B9;
        if (w9 == 0) goto B35;
        if (x1 != 0) goto B39;
        goto B36;

    B35:
        UnresolvedCall();
        if (x1 != 0) goto B39;

    B36:
        if (w10 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B41;
        if (x1 != 0) goto B45;
        goto B42;

    B41:
        UnresolvedCall();
        if (x1 != 0) goto B45;

    B42:
        if (w10 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x19 == 0) goto B32;
        CallIndirect(x9);
        return;

    B32:
        UnresolvedCall();
    }

}
