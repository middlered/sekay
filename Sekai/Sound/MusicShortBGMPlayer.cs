// Sekai.Sound.MusicShortBGMPlayer
namespace Sekai.Sound;

class MusicShortBGMPlayer
{
    public MusicShortBGMPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        if (x19 == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
        TailCall(Sekai.Sound.GenericBGMPlayer.Unload);

    B4:
        UnresolvedCall();
    }

    public void DisposeWithoutPopBGM()
    {
        if (x19 == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
        TailCall(Sekai.Sound.GenericBGMPlayer.Unload);

    B4:
        UnresolvedCall();
    }

    public void Load(MasterMusicAll masterMusicAll, bool isFadeLoop = false, float loopFadeTime = 0.5)
    {
        Sound.MusicShortBGMPlayer.TryGetSoundInfo(/* … */);
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B4;
        Sound.GenericBGMPlayer.Load(/* … */);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void Reload(MasterMusicAll masterMusicAll, bool isFadeLoop = false, float loopFadeTime = 0.5)
    {
        Sound.MusicShortBGMPlayer.TryGetSoundInfo(/* … */);
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B4;
        Sound.GenericBGMPlayer.Reload(/* … */);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private bool TryGetSoundInfo(MasterMusicAll masterMusicAll, out MusicShortBGMPlayer.SoundInfo soundInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x21 == 0) goto B23;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B23;
        _ = MasterMusicModel.Id;
        if (w9 == 0) goto B9;
        MusicUtility.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B10;

    B6:
        _ = MasterMusicVocalModel.AssetBundleName;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetMusicShortName(/* … */);
        _ = MasterMusicVocalModel.AssetBundleName;
        AssetBundleNames.GetMusicShortFileName(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B18;

    B9:
        UnresolvedCall();
        MusicUtility.GetMasterMusicVocal(/* … */);
        if (x0 != 0) goto B6;

    B10:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B12:
        if (w8 == 0) goto B21;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);

    B18:
        // cmp x20, #0
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B23:
        UnresolvedCall();
    }

    public void Unload()
    {
        if (x0 == 0) goto B5;
        Sound.GenericBGMPlayer.Unload(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.OutGameController.SetupBeatSync);

    B5:
        UnresolvedCall();
    }

}
