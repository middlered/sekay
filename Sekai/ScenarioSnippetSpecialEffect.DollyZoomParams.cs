// Sekai.ScenarioSnippetSpecialEffect.DollyZoomParams
namespace Sekai;

class ScenarioSnippetSpecialEffect.DollyZoomParams
{
    public DollyZoomParams(string stringVal)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B20;
        System.String.Split(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B9;

    B7:
        System.Single.TryParse(/* … */);

    B8:
        // cmp w23, w8
        if (ArmCondition.GE) goto B19;

    B9:
        if (x0 == 0) goto B20;
        System.String.Split(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #2
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B20;
        System.String.Trim(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B21;
        if (x0 == 0) goto B20;
        System.String.Trim(/* … */);
        System.String.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        System.String.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        System.String.Equals(/* … */);
        if (w0 != 0) goto B7;
        goto B8;

    B19:
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public float CalcDistortionStrength()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;

    B3:
        return Result();
    }

    public bool ShouldClearBlur(float distortionStrength)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        // fcmp s0, s1
        // cmp w10, #1
        if (ArmCondition.EQ) goto B6;

    B4:
        return Result();

    B5:
        // cmp w10, #1
        if (ArmCondition.NE) goto B4;

    B6:
        // fcmp s0, s1
        return Result();
    }

}
