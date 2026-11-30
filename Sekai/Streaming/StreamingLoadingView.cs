// Sekai.Streaming.StreamingLoadingView
namespace Sekai.Streaming;

class StreamingLoadingView
{
    public StreamingLoadingView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void UpdateLoading(bool isLoading, bool activeLoadingImage = true)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (x0 == 0) goto B7;
        // cmp w22, #0
        _ = UnityEngine.CanvasGroup.alpha;
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

}
