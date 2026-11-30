// Sekai.Multiplay.VirtualLiveLobbyFieldViewBase
namespace Sekai.Multiplay;

class VirtualLiveLobbyFieldViewBase
{
    public VirtualLiveLobbyFieldViewBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void OnExit()
    {
        TailCall(UnityEngine.AI.NavMesh.RemoveNavMeshData);
    }

    public virtual void Setup()
    {
        UnityEngine.AI.NavMesh.AddNavMeshData(/* … */);
        return;
    }

    public virtual void UpdateStatus(LiveScheduleStatus status)
    {
        // cmp w1, #4
        if (ArmCondition.HI) goto B7;
        TailJumpIndirect(x10);
        if (x8 == 0) goto B8;
        goto B6;
        if (x8 == 0) goto B8;

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public VirtualLiveLobbyEnterArea get_EnterArea()
    {
        return Result();
    }

    public float get_FocusFarMax()
    {
        return Result();
    }

    public float get_FocusLeftMax()
    {
        return Result();
    }

    public float get_FocusNearMax()
    {
        return Result();
    }

    public float get_FocusRightMax()
    {
        return Result();
    }

    public LobbyIconPositionPin[] get_IconRootPins()
    {
        return Result();
    }

    public Transform get_OpenCanvasRoot()
    {
        return Result();
    }

}
