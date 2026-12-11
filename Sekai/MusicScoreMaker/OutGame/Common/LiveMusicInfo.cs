// Sekai.MusicScoreMaker.OutGame.Common.LiveMusicInfo
namespace Sekai.MusicScoreMaker.OutGame.Common;

class LiveMusicInfo
{
    public LiveMusicInfo()
    {
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ApplyFromMusicScoreData(MusicScoreData musicScoreData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x20 == 0) goto B15;
        _ = MasterMusicAllModel.FillerSec;
        _ = MasterMusicAllModel.Id;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicUtility.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B15;
        _ = MasterMusicVocalModel.AssetBundleName;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetLiveMusicName(/* … */);
        UnresolvedCall();
        _ = MasterMusicVocalModel.AssetBundleName;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        AssetBundleManager.CheckNeedsDownloadWithDependencies(/* … */);
        return;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        return;

    B15:
        UnresolvedCall();
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    public float GetCurrentLiveMusicTime(float currentMusicTime)
    {
        return Result();
    }

    public string get_BundleName()
    {
        return Result();
    }

    public string get_CueName()
    {
        return Result();
    }

    public float get_FillerSec()
    {
        return Result();
    }

    public bool get_IsDownloaded()
    {
        return Result();
    }

    private void set_BundleName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_CueName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_FillerSec(float value)
    {
        return;
    }

    private void set_IsDownloaded(bool value)
    {
        return;
    }

}
