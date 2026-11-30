// Sekai.ApiData.MasterMysekaiItemTab
namespace Sekai.ApiData;

class MasterMysekaiItemTab
{
    public MasterMysekaiItemTab()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;

    B5:
        // cmp x21, x8
        if (ArmCondition.GE) goto B17;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.Enum.Parse(/* … */);
        if (x24 == 0) goto B16;
        if (x0 == 0) goto B16;
        // cmp x8, x9
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.HS) goto B18;
        if (x8 != 0) goto B5;

    B16:
        UnresolvedCall();

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MysekaiItemType[] get_MysekaiItemTypes()
    {
        return Result();
    }

    private void set_MysekaiItemTypes(MysekaiItemType[] value)
    {
        TailCall(Unresolved);
    }

}
