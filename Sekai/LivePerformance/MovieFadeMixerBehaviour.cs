// Sekai.LivePerformance.MovieFadeMixerBehaviour
namespace Sekai.LivePerformance;

class MovieFadeMixerBehaviour
{
    public MovieFadeMixerBehaviour()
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
        goto B22;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B6:
        if (x8 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B10;

    B9:
        // cmp x25, x22
        if (ArmCondition.EQ) goto B20;

    B10:
        if (x8 == 0) goto B23;
        // cmp x22, x9
        if (ArmCondition.HS) goto B24;
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        goto B16;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B16:
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x23 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        goto B9;

    B20:
        if (x8 == 0) goto B23;

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public void Setup(MovieMaterialPlayer movieMaterialPlayer, PlayableDirector director, TimelineClip[] clips)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
