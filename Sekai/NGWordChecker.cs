// Sekai.NGWordChecker
namespace Sekai;

class NGWordChecker
{
    public static string ChangeNGWords(string str)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetNGWordsArray(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B24:
        if (x0 == 0) goto B21;
        System.String.Replace(/* … */);
        // cmp x19, x8
        if (ArmCondition.LT) goto B24;

    B26:
        return Result();

    B9:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    public static bool CheckNGWords(string str)
    {
        TailCall(Sekai.NGWordChecker.CheckNgWordsByConcurrent);
    }

    private static bool CheckNgWordsByConcurrent(string str)
    {
        // Generated implementations: 1, 88 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetNGWordsArray(/* … */);
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        System.Threading.Tasks.Parallel.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B9:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        goto B12;

    B20:
        UnresolvedCall();
    }

    public static void ShowNGWordSubWindow(Action onClickOk)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (w8 == 0) goto B11;
        WordingManager.Get(/* … */);
        if (w8 == 0) goto B12;

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B7:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B11:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B7;

    B8:
        UnresolvedCall();
    }

}
