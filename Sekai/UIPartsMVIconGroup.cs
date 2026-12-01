// Sekai.UIPartsMVIconGroup
namespace Sekai;

class UIPartsMVIconGroup
{
    public UIPartsMVIconGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterMusicAllModel musicAll)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicUtility.HasMusicCategoryOf(/* … */);
        MusicUtility.HasAny2DMV(/* … */);
        MusicUtility.HasMusicCategoryOf(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    public void Setup(MasterMusicAllModel musicAll, int musicVocalId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B10;
        _ = MasterMusicModel.Id;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicUtility.HasCommonMusicCategory(/* … */);
        MusicUtility.HasWatchable2DMv(/* … */);
        MusicUtility.HasCommonMusicCategory(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

}
