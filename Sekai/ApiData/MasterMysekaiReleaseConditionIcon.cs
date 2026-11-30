// Sekai.ApiData.MasterMysekaiReleaseConditionIcon
namespace Sekai.ApiData;

class MasterMysekaiReleaseConditionIcon
{
    public MasterMysekaiReleaseConditionIcon()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MysekaiReleaseConditionType get_ConditionType()
    {
        return Result();
    }

    private void set_ConditionType(MysekaiReleaseConditionType value)
    {
        return;
    }

}
