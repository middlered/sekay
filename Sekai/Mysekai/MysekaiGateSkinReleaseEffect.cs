// Sekai.Mysekai.MysekaiGateSkinReleaseEffect
namespace Sekai.Mysekai;

class MysekaiGateSkinReleaseEffect
{
    public MysekaiGateSkinReleaseEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public UniTask PlayAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 972 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Generated implementations: 2, 984 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
