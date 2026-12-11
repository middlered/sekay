// Sekai.RankLive.Matching.AnnounceMusicState
namespace Sekai.RankLive.Matching;

class AnnounceMusicState
{
    public AnnounceMusicState(MatchingState parent)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void OnDisconnected(MatchMakeDefine.DisconnectReason reason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.MusicUtility.SafeRemoveScreenLayerMusicSelectBackground);

    B5:
        UnresolvedCall();
        TailCall(Sekai.MusicUtility.SafeRemoveScreenLayerMusicSelectBackground);

    B6:
        UnresolvedCall();
    }

    public void OnDissolution()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.MusicUtility.SafeRemoveScreenLayerMusicSelectBackground);

    B5:
        UnresolvedCall();
        TailCall(Sekai.MusicUtility.SafeRemoveScreenLayerMusicSelectBackground);

    B6:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x8 == 0) goto B40;
        CallConstructor<RankLive.Matching.AnnounceMusicView.ViewData>(/* … */);
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B40;
        RankLive.Matching.MatchingView.ShowAnnounceMusicViewAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterMusicDifficulty(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B40;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x21 == 0) goto B40;
        _ = MasterMusicAllModel.Id;
        if (w9 == 0) goto B48;
        MusicUtility.GetMasterMusicVocal(/* … */);
        if (w8 == 0) goto B49;

    B46:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B17;
        goto B40;

    B48:
        UnresolvedCall();
        MusicUtility.GetMasterMusicVocal(/* … */);
        if (w8 != 0) goto B46;

    B49:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;

    B17:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B40;
        ScreenLayerHeader.HideBackUIScreen(/* … */);
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x22 == 0) goto B40;
        if (x0 == 0) goto B40;
        ScreenLayerRankLiveCellPhone.SetUpFinalConfirm(/* … */);
        if (x8 == 0) goto B40;
        if (x9 == 0) goto B40;
        if (x9 == 0) goto B40;
        if (x0 == 0) goto B40;
        RankLive.Matching.FinalConfirmationView.ShowAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x22 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B86;

    B84:
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B84;

    B86:
        MusicUtility.SafeAddScreenLayerMusicSelectBackground(/* … */);
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        RankLive.Matching.FinalConfirmationView.set_InteractableOpenStampButton(/* … */);
        return;

    B40:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        RankLive.Matching.FinalConfirmationView.set_InteractableOpenStampButton(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

}
