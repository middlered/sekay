// Sekai.Mysekai.MysekaiPlayerRankUpData
namespace Sekai.Mysekai;

class MysekaiPlayerRankUpData
{
    public MysekaiPlayerRankUpData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void AddRankUpReward(List<UserResource> userResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B4:
        UnresolvedCall();
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        TailCall(System.Array.Clear);

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public static void ClearData()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B11;
        if (x19 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        goto B9;

    B8:

    B9:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B11:
        UnresolvedCall();
    }

    public void Initialize(int rank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        TailCall(System.Array.Clear);

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public static void InitializeData(int rank)
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B11;
        if (x19 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        goto B9;

    B8:

    B9:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B11:
        UnresolvedCall();
    }

    public static MysekaiPlayerRankUpData LoadFromStorage()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;

    B2:
        return Result();
    }

    public static void SaveToStorage(MysekaiPlayerRankUpData data)
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        UnresolvedCall();
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    public static void UpdateData(int rank, List<UserResource> playerRankRewards)
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B7:
        UnresolvedCall();
    }

    public void UpdateRank(int rank)
    {
        return;
    }

    public int get_AfterRank()
    {
        return Result();
    }

    public int get_BeforeRank()
    {
        return Result();
    }

    public bool get_IsRankUp()
    {
        // cmp w8, w9
        return Result();
    }

    public void set_AfterRank(int value)
    {
        return;
    }

    public void set_BeforeRank(int value)
    {
        return;
    }

}
