// Sekai.ApiData.MasterMysekaiMusicRecordCategory
namespace Sekai.ApiData;

class MasterMysekaiMusicRecordCategory
{
    public MasterMysekaiMusicRecordCategory()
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
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MysekaiMusicTrackType get_MusicTrackType()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    private void set_MusicTrackType(MysekaiMusicTrackType value)
    {
        return;
    }

    private void set_UnitType(UnitType value)
    {
        return;
    }

}
