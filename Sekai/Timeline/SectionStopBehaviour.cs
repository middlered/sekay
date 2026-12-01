// Sekai.Timeline.SectionStopBehaviour
namespace Sekai.Timeline;

class SectionStopBehaviour
{
    public SectionStopBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (w8 == 0) goto B5;
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B4;

    B6:
        if (x20 == 0) goto B12;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B21;

    B12:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B14:
        if (w8 == 0) goto B24;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return;

    B20:

    B21:
        CallIndirect(x8);
        return;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;
    }

    public string get_OwnerName()
    {
        return Result();
    }

    public ISectionStopReceiver get_Receiver()
    {
        return Result();
    }

    public void set_OwnerName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_Receiver(ISectionStopReceiver value)
    {
        TailCall(Unresolved);
    }

}
