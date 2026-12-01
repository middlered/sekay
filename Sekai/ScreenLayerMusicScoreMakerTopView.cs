// Sekai.ScreenLayerMusicScoreMakerTopView
namespace Sekai;

class ScreenLayerMusicScoreMakerTopView
{
    public ScreenLayerMusicScoreMakerTopView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);
    }

    public void PlayCellPhoneSlideUp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPosY(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B4:
        UnresolvedCall();
    }

    public UniTask PlayInTransitionAsync(bool isSkip = false)
    {
        // Async MoveNext: 1060 bytes, 64 blocks, 26 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Extensions.AnimatorExtensions.Skip x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayIntoMusicScoreMakerTransitionAsync(bool isSkip = false)
    {
        // Async MoveNext: 1060 bytes, 64 blocks, 26 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Extensions.AnimatorExtensions.Skip x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayOutTransitionAsync(bool isSkip = false)
    {
        // Async MoveNext: 1060 bytes, 64 blocks, 26 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Extensions.AnimatorExtensions.Skip x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(Action onSearchButtonClicked, Action onCreateButtonClicked, Action onCreatedButtonClicked)
    {
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

}
