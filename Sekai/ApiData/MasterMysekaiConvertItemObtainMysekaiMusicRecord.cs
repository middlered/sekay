// Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord
namespace Sekai.ApiData;

class MasterMysekaiConvertItemObtainMysekaiMusicRecord
{
    public MasterMysekaiConvertItemObtainMysekaiMusicRecord()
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

    public MysekaiConvertItemObtainMysekaiMusicRecordType get_ObtainMysekaiMusicRecordType()
    {
        return Result();
    }

    private void set_ObtainMysekaiMusicRecordType(MysekaiConvertItemObtainMysekaiMusicRecordType value)
    {
        return;
    }

}
