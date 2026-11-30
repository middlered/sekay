// Sekai.Timeline.Common.PlayableUtil
namespace Sekai.Timeline.Common;

class PlayableUtil
{
    public static int GetCurrentClipIndex(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B6;

    B4:
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, s8
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w21, w0
        if (ArmCondition.LT) goto B4;
        goto B7;

    B6:

    B7:
        return Result();
    }

    public static int GetCurrentClipIndex(TimelineClip[] clips, double time)
    {
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B4;

    B3:
        // cmp w19, w8
        if (ArmCondition.GE) goto B8;

    B4:
        if (x0 == 0) goto B10;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B3;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.GT) goto B9;
        goto B3;

    B8:

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static List<int> GetCurrentClipIndexes(TimelineClip[] clips, double time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B7;

    B5:
        UnresolvedCall();

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B14;

    B7:
        if (x0 == 0) goto B12;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B6;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.LE) goto B6;
        if (x20 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 != 0) goto B5;

    B12:
        UnresolvedCall();

    B13:

    B14:
        return Result();
    }

}
