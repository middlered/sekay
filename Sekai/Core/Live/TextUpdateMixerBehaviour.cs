// Sekai.Core.Live.TextUpdateMixerBehaviour
namespace Sekai.Core.Live;

class TextUpdateMixerBehaviour
{
    public TextUpdateMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Playables.PlayableDirector.time;
        Timeline.Common.PlayableUtil.GetCurrentClipIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B14;
        if (x8 == 0) goto B21;
        // cmp w0, w9
        if (ArmCondition.HS) goto B23;
        if (x9 == 0) goto B21;
        if (x1 == 0) goto B21;
        // cmp w12, w11
        if (ArmCondition.LO) goto B22;
        // cmp x10, x8
        if (ArmCondition.NE) goto B22;
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        TailCall(Sekai.Core.Live.TextUpdateMixerBehaviour.ProcessTypeWriter);

    B14:
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B16:
        if (x0 == 0) goto B21;
        TailCall(TMPro.TMP_Text.SetText);

    B18:
        TailCall(Sekai.Core.Live.TextUpdateMixerBehaviour.ProcessTextOverwrite);

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    private void ProcessTextOverwrite(TextUpdateClip textUpdateClip, double clipTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x20 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B16;
        if (w8 != 0) goto B3;
        // fcmp d8, d0
        // cmp w9, w8
        if (ArmCondition.GT) goto B3;
        // cmp w9, w8
        if (ArmCondition.LT) goto B14;
        // cmp w10, #1
        if (ArmCondition.NE) goto B13;

    B13:

    B14:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B28;
        TMPro.TMP_Text.SetText(/* … */);
        return;

    B16:
        if (w8 == 0) goto B24;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s8, s1
        if (ArmCondition.PL) goto B3;
        if (x21 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        // fcmp s0, s1
        goto B26;

    B24:
        if (x21 == 0) goto B28;

    B26:
        System.String.Substring(/* … */);
        if (x19 == 0) goto B28;
        TailCall(TMPro.TMP_Text.SetText);

    B28:
        UnresolvedCall();
    }

    private void ProcessTypeWriter(TextUpdateClip textUpdateClip, double clipTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (x8 == 0) goto B11;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s0, s1
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B11;
        System.String.Substring(/* … */);
        if (x19 == 0) goto B11;
        TailCall(TMPro.TMP_Text.SetText);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void Setup(TextMeshPro bindingText, TimelineClip[] clips, PlayableDirector director)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public void set_Clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

}
