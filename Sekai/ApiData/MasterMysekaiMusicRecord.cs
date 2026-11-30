// Sekai.ApiData.MasterMysekaiMusicRecord
namespace Sekai.ApiData;

class MasterMysekaiMusicRecord
{
    public MasterMysekaiMusicRecord()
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

    public MysekaiMusicTrackType get_MusicTrackType()
    {
        return Result();
    }

    private void set_MusicTrackType(MysekaiMusicTrackType value)
    {
        return;
    }

}
