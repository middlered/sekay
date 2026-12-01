// Sekai.Core.VirtualLive.ItemBall
namespace Sekai.Core.VirtualLive;

class ItemBall
{
    static ItemBall()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public ItemBall()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(Action onFinish)
    {
        TailCall(Unresolved);
    }

    public void Setup(MasterVirtualItem virtualItem, Action<MasterVirtualItem, Vector3, bool> onSpawn)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private IEnumerator Simulate(Vector3 startPosition, Vector3 endPosition, float angle, bool applyDuration = false, float duration = 0)
    {
        // Generated implementations: 6, 880 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator SimulateItem(Vector3 startPosition, Vector3 endPosition, float angle, bool isMine, bool applyDuration = false, float duration = 0)
    {
        // Generated implementations: 6, 576 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator SimulateMessage(Vector3 startPosition, Vector3 endPosition, float angle, bool applyDuration = false, float duration = 0)
    {
        // Generated implementations: 6, 540 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void ThrowItem(Vector3 startPosition, Vector3 endPosition, float angle, bool isMine, bool applyDuration = false, float duration = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void ThrowMessage(Vector3 startPosition, Vector3 endPosition, float angle, bool applyDuration = false, float duration = 0)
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
