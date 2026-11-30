// Sekai.Mysekai.MysekaiGateLevelUpEffect
namespace Sekai.Mysekai;

class MysekaiGateLevelUpEffect
{
    public MysekaiGateLevelUpEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask PlayAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 736 bytes, 35 blocks, 13 conditional branches.
        // Async call: Sekai.Extensions.UIParticleExtensions.PlayAsync x1
        // Generated implementations: 2, 748 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup()
    {
        return;
    }

    public void Stop()
    {
        if (x0 == 0) goto B2;
        TailCall(Coffee.UIExtensions.UIParticle.Stop);

    B2:
        UnresolvedCall();
    }

}
