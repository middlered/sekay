// Sekai.MysekaiOptionSettingData
namespace Sekai;

class MysekaiOptionSettingData
{
    public MysekaiOptionSettingData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public Dictionary<int, List<int>> get_BulkHarvestCheckedTargetIds()
    {
        return Result();
    }

    public MysekaiConvertFxitureNotificationType get_MysekaiConvertFixtureNotificationType()
    {
        return Result();
    }

    public MysekaiFpsQualityType get_MysekaiFpsQualityType()
    {
        return Result();
    }

    public MysekaiImageQualityType get_MysekaiImageQualityType()
    {
        return Result();
    }

    public void set_BulkHarvestCheckedTargetIds(Dictionary<int, List<int>> value)
    {
        TailCall(Unresolved);
    }

    public void set_MysekaiConvertFixtureNotificationType(MysekaiConvertFxitureNotificationType value)
    {
        return;
    }

    public void set_MysekaiFpsQualityType(MysekaiFpsQualityType value)
    {
        return;
    }

    public void set_MysekaiImageQualityType(MysekaiImageQualityType value)
    {
        return;
    }

}
