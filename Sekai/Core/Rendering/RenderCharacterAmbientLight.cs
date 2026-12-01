// Sekai.Core.Rendering.RenderCharacterAmbientLight
namespace Sekai.Core.Rendering;

class RenderCharacterAmbientLight
{
    public RenderCharacterAmbientLight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Awake()
    {
        return;
    }

    private void LateUpdate()
    {
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B2;
        // fcmp s0, s1

    B2:
        return;
    }

    public void Reset()
    {
        return;
    }

    public void ResetRate(float rate)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B2;

    B2:
        return;
    }

    public void SetSwitchPreParameter()
    {
        return;
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B28;

    B27:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x9 != 0) goto B10;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x9 == 0) goto B5;

    B10:
        // cmp w12, w11
        if (ArmCondition.LO) goto B5;
        // cmp x10, x8
        if (ArmCondition.NE) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        // cmp w8, #0xa
        if (ArmCondition.GE) goto B22;
        // cmp w10, #0
        if (x9 == 0) goto B25;
        // fcmp s3, s2
        // fcmp s3, #0.0
        if (x10 == 0) goto B25;
        // cmp w8, w11
        if (ArmCondition.HS) goto B26;
        // fcmp s2, s3
        // fcmp s2, #0.0
        if (x10 == 0) goto B25;
        // cmp w8, w11
        if (ArmCondition.HS) goto B26;
        // fcmp s1, s2
        // fcmp s1, #0.0
        if (x9 == 0) goto B25;
        // cmp w8, w10
        if (ArmCondition.HS) goto B26;
        return;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        TailCall(UnityEngine.Debug.LogError);

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    public float get_Brightness()
    {
        return Result();
    }

    public Color get_Color()
    {
        return Result();
    }

    public int get_FormationId()
    {
        return Result();
    }

    public float get_Intensity()
    {
        return Result();
    }

    public bool get_IsSpotlightTarget()
    {
        return Result();
    }

    public float get_SpotlightIntensity()
    {
        return Result();
    }

    public void set_Brightness(float value)
    {
        return;
    }

    public void set_Color(Color value)
    {
        return;
    }

    public void set_FormationId(int value)
    {
        return;
    }

    public void set_Intensity(float value)
    {
        return;
    }

    public void set_IsSpotlightTarget(bool value)
    {
        return;
    }

    public void set_SpotlightIntensity(float value)
    {
        return;
    }

}
