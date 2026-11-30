// Sekai.OptionSystemSettingModel
namespace Sekai;

class OptionSystemSettingModel
{
    public OptionSystemSettingModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<ClientConfigMusicCacheNumModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicCacheSettingDataModel>(/* … */);
        TailCall(Unresolved);
    }

    public void SaveMusicCacheSettingData(MusicCacheNumType musicCacheNumType, int[] musicIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MusicCacheSettingData.SaveToStorage(/* … */);
        UnresolvedCall();
        CallConstructor<MusicCacheSettingDataModel>(/* … */);
        TailCall(Unresolved);
    }

    public ClientConfigMusicCacheNumModel get_ClientConfigMusicCacheNumModel()
    {
        return Result();
    }

    public MusicCacheSettingDataModel get_MusicCacheSetting()
    {
        return Result();
    }

    private void set_MusicCacheSetting(MusicCacheSettingDataModel value)
    {
        TailCall(Unresolved);
    }

}
