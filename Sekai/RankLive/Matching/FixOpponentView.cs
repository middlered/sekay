// Sekai.RankLive.Matching.FixOpponentView
namespace Sekai.RankLive.Matching;

class FixOpponentView
{
    public FixOpponentView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private CardMemorialImageCoverMoviePlayer CreateMoviePlayer(CustomRawImage rawImage, CriMoviePlayer criMoviePlayer, CardMemorialMoviePlayerData moviePlayerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B22;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B7:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B24;

    B9:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B15:
        if (w8 == 0) goto B12;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);
        if (x19 == 0) goto B22;
        CriMoviePlayer.Deactivate(/* … */);
        return Result();

    B22:
        return Result();

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B24:
        UnresolvedCall();
        CallConstructor<CardMemorialImageCoverMoviePlayer>(/* … */);
        if (x21 == 0) goto B26;
        CardMemorialImageCoverMoviePlayer.SetMoviePlayer(/* … */);
        return Result();

    B26:
        UnresolvedCall();
    }

    public UniTask HideAsync()
    {
        // Async MoveNext: 1192 bytes, 74 blocks, 30 conditional branches.
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayMemorialAnimationAsync(FixOpponentView.PlayerViewData myData, FixOpponentView.PlayerViewData opponentData, CancellationToken ctx)
    {
        // Async MoveNext: 2096 bytes, 125 blocks, 51 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.PlayAsync x2
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.RankLive.Matching.FixOpponentView.CreateMoviePlayer x2
        // Async call: Sekai.UI.UITextureLoader.get_RawImage x2
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 2108 bytes total.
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

    public UniTask SetupViewAsync(FixOpponentView.PlayerViewData myData, FixOpponentView.PlayerViewData opponentData, CancellationToken ctx)
    {
        // Async MoveNext: 1704 bytes, 90 blocks, 42 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.RankLive.Matching.FixOpponentView.PlayMemorialAnimationAsync x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x2
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x2
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Canvas.set_sortingOrder x1
        // Generated implementations: 2, 1716 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Show()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private UniTask StopMemorialAnimationAsync()
    {
        // Async MoveNext: 1768 bytes, 109 blocks, 48 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.StopAsync x2
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1780 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public FixOpponentAlphaClipController get_AlphaClipController()
    {
        return Result();
    }

    public bool get_AnimationFinished()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        UnityEngine.AnimatorStateInfo.IsName(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

}
