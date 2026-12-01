// Sekai.MusicScoreMaker.OutGame.MusicScoreMakerMusicSelectConfirmDialog
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreMakerMusicSelectConfirmDialog
{
    public MusicScoreMakerMusicSelectConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        if (x0 == 0) goto B4;
        UI.UITextureLoader.Unload(/* … */);
        if (x0 == 0) goto B3;
        Sound.MusicShortBGMPlayer.Dispose(/* … */);

    B3:
        TailCall(Sekai.DialogBase.Close);

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B4;
        UI.UITextureLoader.Unload(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Sound.MusicShortBGMPlayer.Dispose);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);
    }

    private void Setup(MasterMusicAll masterMusicAll, Action<MusicShortBGMPlayer> onClickOk)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        _ = MasterMusicAll.ArtistName;
        if (x21 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (x0 == 0) goto B12;
        UI.UITextureLoader.Load(/* … */);
        if (x0 != 0) goto B11;
        UnresolvedCall();
        CallConstructor<Sound.MusicShortBGMPlayer>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B11:
        TailCall(Sekai.Sound.MusicShortBGMPlayer.Load);

    B12:
        UnresolvedCall();
    }

    public static void Show(int musicId, string messageBodyKey, Action<MusicShortBGMPlayer> onClickOk, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreMakerMusicSelectConfirmDialog.Setup);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
