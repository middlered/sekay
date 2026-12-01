// Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerInputUtility
namespace Sekai.MusicScoreMaker.Ingame.Utilities;

class MusicScoreMakerInputUtility
{
    public static bool IsInputEnded()
    {
        UnityEngine.Input.GetMouseButtonUp(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        UnityEngine.Input.GetMouseButtonUp(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = UnityEngine.Input.touchCount;
        if (w0 == 0) goto B8;

    B4:
        _ = UnityEngine.Input.touchCount;
        // cmp w19, w0
        if (ArmCondition.GE) goto B8;
        UnityEngine.Input.GetTouch(/* … */);
        _ = UnityEngine.Touch.phase;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B7;
        _ = UnityEngine.Touch.phase;
        // cmp w0, #4
        if (ArmCondition.NE) goto B4;

    B7:

    B8:
        return Result();
        goto B12;
        goto B12;
        goto B12;

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B15;
        UnresolvedCall();
        goto B7;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsInputStarted()
    {
        UnityEngine.Input.GetMouseButtonDown(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        UnityEngine.Input.GetMouseButtonDown(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        _ = UnityEngine.Input.touchCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B13;

    B4:
        _ = UnityEngine.Input.touchCount;
        // cmp w19, w0
        if (ArmCondition.GE) goto B7;
        UnityEngine.Input.GetTouch(/* … */);
        _ = UnityEngine.Touch.phase;
        if (w0 != 0) goto B4;

    B7:
        return Result();
        goto B10;
        goto B10;

    B10:
        // cmp w1, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B14;
        UnresolvedCall();

    B13:
        return Result();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsMultipleInputActive()
    {
        UnityEngine.Input.GetMouseButton(/* … */);
        if (w0 == 0) goto B2;
        UnityEngine.Input.GetMouseButton(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B2:
        _ = UnityEngine.Input.touchSupported;
        if (w0 == 0) goto B4;
        _ = UnityEngine.Input.touchCount;
        // cmp w0, #1
        if (ArmCondition.GT) goto B6;

    B4:

    B5:
        return Result();

    B6:
        return Result();
    }

    public static bool IsMultipleInputStarted()
    {
        UnityEngine.Input.GetMouseButtonDown(/* … */);
        if (w0 == 0) goto B2;
        UnityEngine.Input.GetMouseButton(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B2:
        UnityEngine.Input.GetMouseButtonDown(/* … */);
        if (w0 == 0) goto B6;
        UnityEngine.Input.GetMouseButton(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        _ = UnityEngine.Input.touchSupported;
        if (w0 == 0) goto B17;
        _ = UnityEngine.Input.touchCount;
        // cmp w0, #2
        if (ArmCondition.LT) goto B17;

    B9:
        _ = UnityEngine.Input.touchCount;
        // cmp w19, w0
        if (ArmCondition.GE) goto B5;
        UnityEngine.Input.GetTouch(/* … */);
        _ = UnityEngine.Touch.phase;
        if (w0 != 0) goto B9;
        return Result();
        goto B14;
        goto B14;

    B14:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B18;
        UnresolvedCall();

    B17:
        return Result();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

}
