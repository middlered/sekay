// Sekai.Core.KeyboardAdjuster
namespace Sekai.Core;

class KeyboardAdjuster
{
    public KeyboardAdjuster()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AdjustHeelOffset(float heelOffset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B10;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B7;
        UnresolvedCall();
        goto B8;

    B7:

    B8:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Transform.set_localPosition);

    B10:
        UnresolvedCall();
    }

}
