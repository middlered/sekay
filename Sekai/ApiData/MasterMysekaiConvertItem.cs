// Sekai.ApiData.MasterMysekaiConvertItem
namespace Sekai.ApiData;

class MasterMysekaiConvertItem
{
    public MasterMysekaiConvertItem()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #0
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MysekaiConvertItemObtainType get_ConvertItemObtainType()
    {
        return Result();
    }

    public bool get_HasConvertLimit()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_IsResetItem()
    {
        return Result();
    }

    public RefreshType get_RefreshType()
    {
        return Result();
    }

    private void set_ConvertItemObtainType(MysekaiConvertItemObtainType value)
    {
        return;
    }

    private void set_IsResetItem(bool value)
    {
        return;
    }

    private void set_RefreshType(RefreshType value)
    {
        return;
    }

}
