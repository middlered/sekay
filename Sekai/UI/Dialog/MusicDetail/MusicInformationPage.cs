// Sekai.UI.Dialog.MusicDetail.MusicInformationPage
namespace Sekai.UI.Dialog.MusicDetail;

class MusicInformationPage
{
    public MusicInformationPage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (w8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B7:
        if (w8 == 0) goto B12;

    B8:
        if (x23 != 0) goto B13;
        goto B25;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B12:
        UnresolvedCall();
        if (x23 == 0) goto B25;

    B13:
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B25;
        UIPartsMVIconGroup.Setup(/* … */);
        if (x20 == 0) goto B25;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B25;
        _ = MasterMusicModel.Title;
        if (x21 == 0) goto B25;
        CallIndirect(x9);
        _ = MasterMusicAllModel.ArtistName;
        if (x21 == 0) goto B25;
        CallIndirect(x9);
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B25;
        _ = MasterMusicModel.Composer;
        if (x21 == 0) goto B25;
        CallIndirect(x9);
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B25;
        _ = MasterMusicModel.Lyricist;
        if (x21 == 0) goto B25;
        CallIndirect(x9);
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B25;
        _ = MasterMusicModel.Arranger;
        if (x19 == 0) goto B25;
        TailJumpIndirect(x3);

    B25:
        UnresolvedCall();
    }

}
