// Sekai.LivePerformance.CharacterReflectionOffAllMixerBehaviour
namespace Sekai.LivePerformance;

class CharacterReflectionOffAllMixerBehaviour
{
    public CharacterReflectionOffAllMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        if (x8 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B6;

    B5:
        // cmp x25, x22
        if (ArmCondition.EQ) goto B14;

    B6:
        if (x8 == 0) goto B18;
        // cmp x22, x9
        if (ArmCondition.HS) goto B19;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B12:
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B5;
        goto B5;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        SekaiCharacterReflectionOffSettings.SetIsHidingAll(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public void Setup(TimelineClip[] clips)
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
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
