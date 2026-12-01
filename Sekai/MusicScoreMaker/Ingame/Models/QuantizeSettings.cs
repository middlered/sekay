// Sekai.MusicScoreMaker.Ingame.Models.QuantizeSettings
namespace Sekai.MusicScoreMaker.Ingame.Models;

class QuantizeSettings
{
    public QuantizeSettings()
    {
        TailCall(System.Object..ctor);
    }

    public float GetQuantizeDivision(float timeSignature)
    {
        // cmp w8, #4
        if (ArmCondition.GT) goto B5;
        // cmp w8, #2
        if (ArmCondition.GT) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;
        // cmp w8, #2
        if (ArmCondition.NE) goto B20;
        goto B19;

    B5:
        // cmp w8, #6
        if (ArmCondition.GT) goto B12;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #6
        if (ArmCondition.NE) goto B20;
        goto B18;

    B9:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B16;
        // cmp w8, #4
        if (ArmCondition.NE) goto B20;
        goto B18;

    B12:
        // cmp w8, #7
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #8
        if (ArmCondition.NE) goto B20;

    B14:
        goto B18;

    B15:
        return Result();

    B16:
        goto B18;

    B17:

    B18:

    B19:

    B20:
        return Result();
    }

    public QuantizeSettings.QuantizeType get_CurrentQuantizeType()
    {
        return Result();
    }

    public float get_QuantizeStrength()
    {
        return Result();
    }

    public void set_CurrentQuantizeType(QuantizeSettings.QuantizeType value)
    {
        return;
    }

    public void set_QuantizeStrength(float value)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

}
