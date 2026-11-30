// Sekai.Mysekai.ClockGimmick
namespace Sekai.Mysekai;

class ClockGimmick
{
    public ClockGimmick()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.Mysekai.ClockGimmick.SetupClockTime);
    }

    private void SetupClockTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = System.DateTime.Now;
        _ = System.DateTime.Hour;
        _ = System.DateTime.Minute;
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.set_localEulerAngles(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void Update()
    {
        TailCall(Sekai.Mysekai.ClockGimmick.SetupClockTime);
    }

}
