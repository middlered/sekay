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
        // Async MoveNext: 208 bytes, 10 blocks, 6 conditional branches.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask CloseAnimation(float duration, CancellationToken ct)
    {
        // Async MoveNext: 208 bytes, 10 blocks, 6 conditional branches.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        // Async MoveNext: 208 bytes, 10 blocks, 6 conditional branches.
        // Generated implementations: 2, 220 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
