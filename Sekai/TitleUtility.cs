// Sekai.TitleUtility
namespace Sekai;

class TitleUtility
{
    public static MasterLimitedTitleScreen GetDisplayLimitedTitle(long timestamp)
    {
        // Generated implementations: 3, 488 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B23;
        LimitedTitleLocalCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B23;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B9:
        goto B22;

    B6:
        if (w8 == 0) goto B10;
        if (x20 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B17;
        if (x20 != 0) goto B21;
        goto B18;

    B17:
        UnresolvedCall();
        if (x20 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Last<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    public static List<MasterLimitedTitleScreen> GetDownloadRequireLimitedTitles(long timestamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterLimitedTitles(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        if (x21 == 0) goto B38;
        goto B9;

    B7:
        UnresolvedCall();

    B37:
        // cmp w24, w8
        if (ArmCondition.GE) goto B31;

    B9:
        if (x22 == 0) goto B34;
        if (w8 == 0) goto B15;
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B16;

    B12:
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        // cmp x8, x19
        if (ArmCondition.LE) goto B7;
        goto B37;

    B15:
        UnresolvedCall();
        System.Int64.Equals(/* … */);
        if (w0 != 0) goto B12;

    B16:
        // cmp x27, x19
        if (ArmCondition.GT) goto B37;
        // cmp x8, x19
        if (ArmCondition.GT) goto B7;
        goto B37;

    B38:
        goto B21;

    B20:
        // cmp w22, w8
        if (ArmCondition.GE) goto B31;

    B21:
        if (x8 == 0) goto B34;
        if (w8 == 0) goto B27;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;

    B24:
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        // cmp x8, x19
        if (ArmCondition.GT) goto B20;
        goto B34;

    B27:
        UnresolvedCall();
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B28:
        // cmp x25, x19
        if (ArmCondition.GT) goto B20;
        // cmp x8, x19
        if (ArmCondition.LE) goto B20;
        goto B34;

    B31:
        if (x21 == 0) goto B34;
        // cmp w8, #0

    B33:
        return Result();

    B34:
        UnresolvedCall();
    }

    public static void ShowBanInfoDialog(UserBanInfo userBanInfo)
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B49;

    B4:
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B49;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x21 == 0) goto B10;
        if (w8 == 0) goto B11;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B55;

    B10:
        UnresolvedCall();
        CallConstructor<UserBanInfo>(/* … */);
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B55;

    B12:
        if (x21 == 0) goto B49;
        if (w8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B15:
        if (w8 == 0) goto B20;

    B16:
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (x0 != 0) goto B21;
        goto B49;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B20:
        UnresolvedCall();
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (x0 == 0) goto B49;

    B21:
        System.String.Replace(/* … */);
        if (x9 == 0) goto B46;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x23 == 0) goto B49;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B29:
        if (w8 == 0) goto B56;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B32:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B56;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B35:
        // cmp w8, #2
        if (ArmCondition.LS) goto B56;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B38:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B56;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B41;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B41:
        // cmp w8, #4
        if (ArmCondition.LS) goto B56;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B49;

    B43:
        Common1ButtonDialog.SetMessageBodyText(/* … */);
        if (w8 == 0) goto B50;
        if (x20 != 0) goto B54;
        goto B51;

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        if (x19 != 0) goto B43;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        if (x20 != 0) goto B54;

    B51:
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B54:
        DialogBase.add_OnClose(/* … */);

    B55:
        return;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
    }

}
