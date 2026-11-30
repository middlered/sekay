// Sekai.LobbyMonitorData
namespace Sekai;

class LobbyMonitorData
{
    public LobbyMonitorData(int musicVocalId, MusicCategory category)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public MusicCategory get_Category()
    {
        return Result();
    }

    public MasterMusicVocal get_MusicVocal()
    {
        return Result();
    }

    private void set_Category(MusicCategory value)
    {
        return;
    }

    private void set_MusicVocal(MasterMusicVocal value)
    {
        TailCall(Unresolved);
    }

}
