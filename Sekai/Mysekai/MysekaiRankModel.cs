// Sekai.Mysekai.MysekaiRankModel
namespace Sekai.Mysekai;

class MysekaiRankModel
{
    public MysekaiRankModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B6;
        if (x19 == 0) goto B7;

    B5:
        TailCall(Sekai.Mysekai.MysekaiRankModel.Setup);

    B6:
        if (x19 != 0) goto B5;

    B7:
        UnresolvedCall();
    }

    public MysekaiRankModel(int totalExp)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Sekai.Mysekai.MysekaiRankModel.Setup);
    }

    private void Setup(int totalExp)
    {
        // Generated implementations: 3, 84 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        _ = MasterDataManager.MasterMysekaiRanks;
        if (w8 == 0) goto B9;
        if (x22 == 0) goto B10;

    B5:
        if (w8 == 0) goto B13;

    B6:
        if (x23 == 0) goto B14;

    B7:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B17;
        goto B32;

    B9:
        UnresolvedCall();
        if (x22 != 0) goto B5;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        if (x23 != 0) goto B7;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B32;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x22 != 0) goto B23;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterMysekaiRank(/* … */);
        if (x0 == 0) goto B32;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        System.Math.Min(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterMysekaiRank(/* … */);
        if (x0 == 0) goto B32;
        return;

    B32:
        UnresolvedCall();
    }

    public int get_ExpToNextRank()
    {
        return Result();
    }

    public int get_MaxMysekaiRank()
    {
        return Result();
    }

    public int get_MysekaiRank()
    {
        return Result();
    }

    public int get_TotalExp()
    {
        return Result();
    }

    public Dictionary<int, int> get_TotalExpTable()
    {
        return Result();
    }

    public int get_TotalExpToCurrentRank()
    {
        return Result();
    }

    public int get_TotalExpToNextRank()
    {
        return Result();
    }

    private void set_ExpToNextRank(int value)
    {
        return;
    }

    private void set_MaxMysekaiRank(int value)
    {
        return;
    }

    private void set_MysekaiRank(int value)
    {
        return;
    }

    private void set_TotalExp(int value)
    {
        return;
    }

    private void set_TotalExpTable(Dictionary<int, int> value)
    {
        TailCall(Unresolved);
    }

    private void set_TotalExpToCurrentRank(int value)
    {
        return;
    }

    private void set_TotalExpToNextRank(int value)
    {
        return;
    }

}
