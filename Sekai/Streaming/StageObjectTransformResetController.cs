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
        if (w8 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localPosition(/* … */);

    B3:
        if (w8 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localEulerAngles(/* … */);

    B6:
        if (w8 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Transform.set_localScale);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
