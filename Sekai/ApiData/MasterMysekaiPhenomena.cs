// Sekai.ApiData.MasterMysekaiPhenomena
namespace Sekai.ApiData;

class MasterMysekaiPhenomena
{
    public MasterMysekaiPhenomena()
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

    public MysekaiPhenomenaBrightnessType get_PhenomenaBrightnessType()
    {
        return Result();
    }

    private void set_PhenomenaBrightnessType(MysekaiPhenomenaBrightnessType value)
    {
        return;
    }

}
