// Sekai.AntiAliasingUtility
namespace Sekai;

class AntiAliasingUtility
{
    public static AntialiasingMode GetAntialiasingMode(MVQualityType quality, LivePlayMode liveMode)
    {
        // cmp w1, #6
        if (ArmCondition.HI) goto B5;
        // cmp w1, #4
        if (ArmCondition.EQ) goto B3;
        return Result();

    B3:
        // cmp w0, #3
        if (ArmCondition.HS) goto B6;
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B7;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

}
