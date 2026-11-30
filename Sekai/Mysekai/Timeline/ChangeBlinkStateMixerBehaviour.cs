// Sekai.Mysekai.Timeline.ChangeBlinkStateMixerBehaviour
namespace Sekai.Mysekai.Timeline;

class ChangeBlinkStateMixerBehaviour
{
    public ChangeBlinkStateMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.Timeline.MysekaiCharacterMixerBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

    public override void DisableProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        Mysekai.Timeline.ChangeBlinkStateMixerBehaviour.GetNPCAvatarView(/* … */);
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        Mysekai.Timeline.ChangeBlinkStateMixerBehaviour.GetNPCAvatarView(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x19 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    public override void EnableProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        Mysekai.Timeline.ChangeBlinkStateMixerBehaviour.GetNPCAvatarView(/* … */);
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        Mysekai.Timeline.ChangeBlinkStateMixerBehaviour.GetNPCAvatarView(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x19 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    private NPCAvatarView GetNPCAvatarView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        if (w8 == 0) goto B12;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B16;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x0 == 0) goto B21;
        Mysekai.Timeline.ChangeBlinkStateTrack.GetBindingCharacter(/* … */);
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B15:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;

    B16:
        return Result();

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B19:
        if (x0 == 0) goto B21;
        TailCall(Sekai.Mysekai.Timeline.ChangeBlinkStateTrack.GetBindingCharacter);

    B21:
        UnresolvedCall();
    }

    public void Initialize(MysekaiCharacterTrackAsset<TClip>.State state, ChangeBlinkStateTrack track)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B10;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B7;
        goto B10;

    B6:

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B10;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B12;

    B10:
        UnresolvedCall();

    B11:

    B12:
        TailCall(Unresolved);
    }

    private NPCAvatarView get_NPCAvatarView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.Timeline.ChangeBlinkStateTrack.GetBindingCharacter);

    B8:
        UnresolvedCall();
    }

}
