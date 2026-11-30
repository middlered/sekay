// Sekai.SuperVirtualLive.LobbyFloatPoint
namespace Sekai.SuperVirtualLive;

class LobbyFloatPoint
{
    public LobbyFloatPoint()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        _ = UnityEngine.Transform.position;
        return;

    B2:
        UnresolvedCall();
    }

    public bool IsOn(Vector3 playerPosition)
    {
        // fcmp s0, s4
        return Result();
    }

    private void OnDrawGizmosSelected()
    {
        UnityEngine.Gizmos.set_color(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        _ = UnityEngine.Transform.position;
        TailCall(UnityEngine.Gizmos.DrawSphere);

    B2:
        UnresolvedCall();
    }

    private void OnValidate()
    {
        return;
    }

}
