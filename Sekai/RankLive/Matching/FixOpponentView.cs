// Sekai.RankLive.Matching.FixOpponentView
namespace Sekai.RankLive.Matching;

class FixOpponentView
{
    public FixOpponentView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask SetupViewAsync(FixOpponentView.PlayerViewData myData, FixOpponentView.PlayerViewData opponentData, CancellationToken ctx)
    {
        // Async MoveNext: 1572 bytes, 82 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x2
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x2
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Canvas.set_sortingOrder x1
        // Generated implementations: 2, 1584 bytes total.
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
