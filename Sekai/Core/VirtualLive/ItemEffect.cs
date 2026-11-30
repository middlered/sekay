// Sekai.Core.VirtualLive.ItemEffect
namespace Sekai.Core.VirtualLive;

class ItemEffect
{
    public ItemEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private IEnumerator ParticleWorking()
    {
        // Generated implementations: 7, 584 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

}
