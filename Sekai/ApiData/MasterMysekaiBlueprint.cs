// Sekai.ApiData.MasterMysekaiBlueprint
namespace Sekai.ApiData;

class MasterMysekaiBlueprint
{
    public MasterMysekaiBlueprint()
    {
        TailCall(System.Object..ctor);
    }

    public bool IsFixtureType()
    {
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #0
        return Result();
    }

    public MysekaiCraftType get_MysekaiCraftType()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B8;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B8:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return Result();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;
    }

}
