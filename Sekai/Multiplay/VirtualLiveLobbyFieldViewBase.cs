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
        // cmp w1, #1
        if (ArmCondition.LE) goto B13;
        // cmp w1, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w1, #3
        if (ArmCondition.EQ) goto B4;
        // cmp w1, #4
        if (ArmCondition.EQ) goto B2;

    B7:
        return;

    B13:
        if (w1 == 0) goto B2;
        // cmp w1, #1
        if (ArmCondition.NE) goto B7;

    B2:
        if (x8 == 0) goto B8;
        return;

    B4:
        if (x8 == 0) goto B8;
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
