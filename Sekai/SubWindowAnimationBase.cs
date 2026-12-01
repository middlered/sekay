// Sekai.SubWindowAnimationBase
namespace Sekai;

class SubWindowAnimationBase
{
    protected SubWindowAnimationBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual UniTask CloseAnimation(CancellationToken ct)
    {
        // Async MoveNext: 200 bytes, 10 blocks, 5 conditional branches.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask CloseAnimation(float duration, CancellationToken ct)
    {
        // Async MoveNext: 200 bytes, 10 blocks, 5 conditional branches.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual void CloseImmediately()
    {
        return;
    }

    public virtual void Complete()
    {
        return;
    }

    public virtual void InitializeAnimation()
    {
        return;
    }

    public virtual UniTask OpenAnimation(CancellationToken ct)
    {
        // Async MoveNext: 200 bytes, 10 blocks, 5 conditional branches.
        // Generated implementations: 2, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual void OpenImmediately()
    {
        return;
    }

    // Generated implementations without a unique parent method: 4.
}
