// Sekai.ChallengeLiveMusicSelectSortFilterConfig
namespace Sekai;

class ChallengeLiveMusicSelectSortFilterConfig
{
    public ChallengeLiveMusicSelectSortFilterConfig()
    {
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        TailCall(Sekai.MusicSelectSortFilterConfigBase.OnLoaded);
    }

    protected sealed override void Load()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        ApplicationLocalSettings.SetupMusicSelectSortFilterSettingData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B4;

    B3:
        // cmp w9, #5
        return;

    B4:
        UnresolvedCall();
    }

    public override void Save()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        UnresolvedCall();
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B4:
        UnresolvedCall();
    }

}
