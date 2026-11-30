// Sekai.RankLive.Matching.MatchingView
namespace Sekai.RankLive.Matching;

class MatchingView
{
    public MatchingView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void HideAllView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = System.Environment.CurrentManagedThreadId;
        UnresolvedCall();
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);

    B11:
        if (x19 == 0) goto B38;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if (x19 == 0) goto B39;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B11;

    B28:
        if (x20 == 0) goto B36;

    B29:
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);

    B36:
        if (x19 != 0) goto B42;
        return;

    B38:
        UnresolvedCall();
        goto B41;

    B39:
        UnresolvedCall();
        goto B41;

    B40:
        UnresolvedCall();

    B41:

    B42:
        UnresolvedCall();
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B29;
        goto B36;

    B50:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void HideAnnounceMusicView()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void HideFinalConfirmationView()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void HideFindOpponentView()
    {
        if (x0 == 0) goto B4;
        RankLive.Matching.FindOpponentView.HideRelatedView(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void HideFixOpponentView()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void HideSearchView(CancellationToken ctx)
    {
        if (x20 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public UniTask ShowAnnounceMusicViewAsync(AnnounceMusicView.ViewData viewData, Action onFinishedAnimation, CancellationToken ctx)
    {
        // Async MoveNext: 1736 bytes, 110 blocks, 49 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.RankLive.Matching.AnnounceMusicView.SetupViewAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 3, 1892 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ShowFinalConfirmationView(MasterMusicDifficulty masterMusicDifficulty, MasterMusicAll masterMusicAll, MasterMusicVocal masterMusicVocal, in RankLivePlayerInfoPayload myInfo, in RankLivePlayerInfoPayload opponentInfo)
    {
        if (x0 == 0) goto B2;
        RankLive.Matching.FinalConfirmationView.ShowAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B2:
        UnresolvedCall();
    }

    public UniTask ShowFindOpponentView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        RankLive.Matching.FindOpponentView.Show(/* … */);
        if (w8 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public UniTask ShowFixOpponentViewAsync(FixOpponentView.PlayerViewData myPlayerData, FixOpponentView.PlayerViewData opponentPlayerData, Action onFinishedAnimation, CancellationToken ctx)
    {
        // Async MoveNext: 1856 bytes, 115 blocks, 52 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ClientConfig.RankLive.get_FinalConfirmationTimer x1
        // Async call: Sekai.RankLive.Matching.FixOpponentView.SetupViewAsync x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Int32.ToString x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.UI.Image.set_fillAmount x1
        // Generated implementations: 3, 2012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ShowSearchView(CancellationToken ctx)
    {
        if (x21 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public UniTask StepFindOpponentViewAnimation()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.RankLive.Matching.FindOpponentView.ChangeToNextAnimation);

    B2:
        UnresolvedCall();
    }

    public void UpdateAnnounceMusicView()
    {
        return;
    }

    public void UpdateFinalConfirmationView()
    {
        return;
    }

    public void UpdateFindOpponentView()
    {
        return;
    }

    public void UpdateFixOpponentView()
    {
        return;
    }

    public void UpdateSearchTime(float deltaTime)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.RankLive.Matching.SearchOpponentView.UpdateView);

    B2:
        UnresolvedCall();
    }

    private IEnumerable<GameObject> get_AllView()
    {
        // Generated implementations: 8, 664 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = System.Environment.CurrentManagedThreadId;
        UnresolvedCall();
        return Result();
    }

    public FinalConfirmationView get_FinalConfirmationView()
    {
        return Result();
    }

    public FindOpponentView get_FindOpponentView()
    {
        return Result();
    }

    public FixOpponentView get_FixOpponentView()
    {
        return Result();
    }

    public Button.ButtonClickedEvent get_OnCancelSearch()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

}
