// Sekai.Utility.ScreenUtility
namespace Sekai.Utility;

class ScreenUtility
{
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
        // Generated implementations: 2, 288 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B25;
        if (w9 == 0) goto B39;
        if (x19 != 0) goto B43;
        goto B40;

    B39:
        UnresolvedCall();
        if (x19 != 0) goto B43;

    B40:
        if (w10 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        if (x20 != 0) goto B18;
        goto B15;

    B14:
        UnresolvedCall();
        if (x20 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B25;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.ChangeUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B36;
        ScreenLayerHome.ChangeAreaAndFocusShop(/* … */);
        return;

    B25:
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B27:
        if (w8 == 0) goto B35;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogError(/* … */);
        return;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B35:
        UnresolvedCall();
        goto B28;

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
