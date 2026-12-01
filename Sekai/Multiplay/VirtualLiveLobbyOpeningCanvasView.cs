// Sekai.Multiplay.VirtualLiveLobbyOpeningCanvasView
namespace Sekai.Multiplay;

class VirtualLiveLobbyOpeningCanvasView
{
    public VirtualLiveLobbyOpeningCanvasView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(VirtualLiveLobbyCamera uiCamera)
    {
        TailCall(Unresolved);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.rotation;
        if (x20 == 0) goto B10;
        TailCall(UnityEngine.Transform.set_rotation);

    B10:
        UnresolvedCall();
    }

    public void UpdateStatus(LiveScheduleStatus status)
    {
        // cmp w1, #2
        if (ArmCondition.GT) goto B21;
        if (ArmCondition.LO) goto B2;
        // cmp w1, #2
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.GameObject.SetActive);

    B21:
        // cmp w1, #3
        if (ArmCondition.EQ) goto B11;
        // cmp w1, #4
        if (ArmCondition.NE) goto B4;

    B2:
        if (x0 != 0) goto B16;
        goto B17;

    B11:
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;

    B16:
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        return;

    B17:
        UnresolvedCall();
    }

}
