// Sekai.Mysekai.Timeline.MysekaiCharacterMixerBehaviour<__Il2CppFullySharedGenericType>
namespace Sekai.Mysekai.Timeline;

class MysekaiCharacterMixerBehaviour<__Il2CppFullySharedGenericType>
{
    public MysekaiCharacterMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B2:
        if (w8 == 0) goto B13;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B4:
        if (x21 == 0) goto B15;

    B5:
        if (x19 == 0) goto B24;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B26;

    B8:
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B9:
        if (x21 != 0) goto B37;
        goto B28;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B38;
        if (w8 == 0) goto B39;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        if (x19 != 0) goto B6;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B27:
        UnresolvedCall();
        if (x21 != 0) goto B37;

    B28:
        if ((w8 & (1UL << 0)) == 0) goto B41;
        if (w8 == 0) goto B42;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;
    }

    public virtual void DisableProcess()
    {
        return;
    }

    public virtual void EnableProcess()
    {
        return;
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if (x0 == 0) goto B7;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 != 0) goto B5;
        goto B7;

    B4:
        if (x8 == 0) goto B7;

    B5:
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        Mysekai.Timeline.MysekaiCharacterTrackAsset.State<__Il2CppFullySharedGenericType>.BeforeProcessTrack(/* … */);
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

}
