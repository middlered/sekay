// Sekai.Core.Streaming.MirrorPortalMixerBehaviour
namespace Sekai.Core.Streaming;

class MirrorPortalMixerBehaviour
{
    public MirrorPortalMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnGraphStop(Playable playable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if (w8 == 0) goto B11;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B15;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x22 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        Core.Streaming.MirrorPortalManager.Disable(/* … */);

    B15:
        TailCall(UnityEngine.Playables.PlayableBehaviour.OnGraphStop);

    B16:
        UnresolvedCall();
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if (w8 == 0) goto B11;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B14;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B12:
        if (x22 == 0) goto B15;
        Core.Streaming.MirrorPortalManager.ReleaseResources(/* … */);

    B14:
        TailCall(UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy);

    B15:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B6;

    B4:
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B12;
        // cmp w21, w22
        if (ArmCondition.NE) goto B4;

    B6:
        if (w8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B8:
        if (w8 == 0) goto B18;

    B9:
        if (w8 == 0) goto B19;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B28;

    B12:
        if (w8 == 0) goto B23;
        Core.Streaming.MirrorPortalManager.GetOrCreate(/* … */);
        if (w8 == 0) goto B24;

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        goto B28;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B20:
        if (x19 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        Core.Streaming.MirrorPortalManager.Disable(/* … */);
        goto B28;

    B23:
        UnresolvedCall();
        Core.Streaming.MirrorPortalManager.GetOrCreate(/* … */);
        if (w8 != 0) goto B14;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B25:
        if (x19 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        Core.Streaming.MirrorPortalManager.Enable(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
    }

}
