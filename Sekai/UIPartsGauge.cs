// Sekai.UIPartsGauge
namespace Sekai;

class UIPartsGauge
{
    public UIPartsGauge()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void ChangeGaugeColor(Color color)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B11:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(UnityEngine.Debug.LogError);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B8:
        if (x0 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

    public virtual void Setup(float now, float max)
    {
        // fcmp s1, #0.0
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B8:
        UnresolvedCall();
    }

    public virtual void Setup(float progress)
    {
        if (x0 == 0) goto B5;
        // fcmp s0, s1
        // fcmp s0, #0.0
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B5:
        UnresolvedCall();
    }

    public virtual void Setup(int now, int max)
    {
        TailJumpIndirect(x2);
    }

    public float get_Progress()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
