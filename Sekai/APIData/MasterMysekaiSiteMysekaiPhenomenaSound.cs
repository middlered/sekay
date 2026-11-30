// Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound
namespace Sekai.ApiData;

class MasterMysekaiSiteMysekaiPhenomenaSound
{
    public MasterMysekaiSiteMysekaiPhenomenaSound()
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

    public MysekaiPhenomenaSoundConditionType get_MysekaiPhenomenaSoundConditionType()
    {
        return Result();
    }

    private void set_MysekaiPhenomenaSoundConditionType(MysekaiPhenomenaSoundConditionType value)
    {
        return;
    }

}
