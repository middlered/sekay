// Sekai.Mysekai.LayoutedPutCostData
namespace Sekai.Mysekai;

class LayoutedPutCostData
{
    public LayoutedPutCostData(int fixtureId, int colorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public void AddUniqueID(string uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B9;
        if (ArmCondition.LT) goto B8;
        return;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void CalculatePutCost()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (ArmCondition.LT) goto B5;
        return;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void RemoveUniqueID(string uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B9;
        if (ArmCondition.LT) goto B8;
        return;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public int get_ColorId()
    {
        return Result();
    }

    public int get_FixtureId()
    {
        return Result();
    }

    public int get_LayoutedDataIndex()
    {
        return Result();
    }

    public int get_PutCost()
    {
        return Result();
    }

    public HashSet<string> get_UniqueIDList()
    {
        return Result();
    }

}
