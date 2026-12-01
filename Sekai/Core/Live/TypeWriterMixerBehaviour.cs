// Sekai.Core.Live.TypeWriterMixerBehaviour
namespace Sekai.Core.Live;

class TypeWriterMixerBehaviour
{
    public TypeWriterMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Playables.PlayableDirector.time;
        Timeline.Common.PlayableUtil.GetCurrentClipIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B14;
        if (x8 == 0) goto B26;
        // cmp w0, w9
        if (ArmCondition.HS) goto B27;
        if (x8 == 0) goto B26;
        if (x10 == 0) goto B26;
        // cmp w0, w11
        if (ArmCondition.HS) goto B27;
        if (x22 == 0) goto B26;
        if (x9 == 0) goto B26;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s0, s1
        if (w9 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B34;

    B14:
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B34;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B34;

    B18:
        if (x0 == 0) goto B26;
        System.String.Substring(/* … */);
        if (x19 == 0) goto B26;
        goto B33;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B34;

    B22:
        if (x0 == 0) goto B26;

    B33:
        TailCall(TMPro.TMP_Text.SetText);

    B34:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public void Setup(TextMeshPro bindingText)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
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
