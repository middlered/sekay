// Sekai.Timeline.Common.TransformMixerBehaviour
namespace Sekai.Timeline.Common;

class TransformMixerBehaviour
{
    public TransformMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B26;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B6:
        if (x8 == 0) goto B26;
        // cmp w23, #1
        if (ArmCondition.LT) goto B26;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B12;

    B11:
        // cmp x25, x22
        if (ArmCondition.EQ) goto B22;

    B12:
        if (x8 == 0) goto B27;
        // cmp x22, x9
        if (ArmCondition.HS) goto B28;
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        goto B18;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B18:
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x23 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        goto B11;

    B22:
        if (x0 == 0) goto B27;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Transform.set_localScale(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    public void Setup(Transform transform, PlayableDirector director, TimelineClip[] clips)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w21, #1
        if (ArmCondition.LT) goto B21;
        goto B8;

    B6:
        // cmp w23, w8
        if (ArmCondition.HS) goto B23;

    B7:
        UnresolvedCall();
        // cmp w21, w23
        if (ArmCondition.EQ) goto B21;

    B8:
        if (x8 == 0) goto B22;
        // cmp w23, w9
        if (ArmCondition.HS) goto B23;
        if (x8 == 0) goto B22;
        if (x26 == 0) goto B22;
        if (x22 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B15;
        // cmp x12, x8
        if (ArmCondition.EQ) goto B18;

    B15:
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;

    B16:
        // cmp x9, x8
        // cmp w23, w8
        if (ArmCondition.LO) goto B7;
        goto B23;

    B18:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        goto B16;

    B21:
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

}
