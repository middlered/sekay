// Sekai.Core.HoldPosition
namespace Sekai.Core;

class HoldPosition
{
    public HoldPosition()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localPosition;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Transform.set_localPosition);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void Setup(CharacterModel characterModel)
    {
        TailCall(Unresolved);
    }

}
