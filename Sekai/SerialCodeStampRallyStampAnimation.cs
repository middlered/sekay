// Sekai.SerialCodeStampRallyStampAnimation
namespace Sekai;

class SerialCodeStampRallyStampAnimation
{
    public SerialCodeStampRallyStampAnimation()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private UniTask PlayAsync(string stateName)
    {
        // Async MoveNext: 992 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1004 bytes total.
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

    public UniTask PlayPressAnimation()
    {
        // Async MoveNext: 1096 bytes, 59 blocks, 25 conditional branches.
        // Generated implementations: 2, 1108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayReceivedAnimation()
    {
        // Async MoveNext: 1096 bytes, 59 blocks, 25 conditional branches.
        // Generated implementations: 2, 1108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
