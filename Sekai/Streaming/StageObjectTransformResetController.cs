// Sekai.Streaming.StageObjectTransformResetController
namespace Sekai.Streaming;

class StageObjectTransformResetController
{
    public StageObjectTransformResetController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Reset()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localPosition(/* … */);

    B12:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localEulerAngles(/* … */);

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Transform.set_localScale);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
