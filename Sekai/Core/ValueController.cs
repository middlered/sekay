// Sekai.Core.ValueController
namespace Sekai.Core;

class ValueController
{
    public ValueController()
    {
        TailCall(System.Object..ctor);
    }

    public void Clear()
    {
        return;
    }

    public bool IsInterpolation()
    {
        // fcmp s0, s1
        return Result();
    }

    public bool IsValid()
    {
        // fcmp s0, #0.0
        return Result();
    }

    public void Start(float start, float end, float time, EaseFunc easeFunc)
    {
        TailCall(Unresolved);
    }

    public void Update()
    {
        // fcmp s8, s0
        if (ArmCondition.PL) goto B6;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B4;
        if (x8 == 0) goto B7;
        CallIndirect(x9);
        goto B5;

    B4:

    B5:

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public float get_EndValue()
    {
        return Result();
    }

    public float get_Value()
    {
        return Result();
    }

}
