// Sekai.Core.VirtualLive.Tutorial.SwipeTrail
namespace Sekai.Core.VirtualLive.Tutorial;

class SwipeTrail
{
    public SwipeTrail()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Start()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.Transform.position;
        return;

    B2:
        UnresolvedCall();
    }

    private void Update()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_position);

    B2:
        UnresolvedCall();
    }

}
