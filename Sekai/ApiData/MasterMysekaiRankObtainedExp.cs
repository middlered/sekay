// Sekai.ApiData.MasterMysekaiRankObtainedExp
namespace Sekai.ApiData;

class MasterMysekaiRankObtainedExp
{
    public MasterMysekaiRankObtainedExp()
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

    public MysekaiRankObtainedExpType get_MysekaiRankObtainedExpType()
    {
        return Result();
    }

    private void set_MysekaiRankObtainedExpType(MysekaiRankObtainedExpType value)
    {
        return;
    }

}
