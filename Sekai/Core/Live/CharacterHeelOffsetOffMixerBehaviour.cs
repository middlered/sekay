// Sekai.Core.Live.CharacterHeelOffsetOffMixerBehaviour
namespace Sekai.Core.Live;

class CharacterHeelOffsetOffMixerBehaviour
{
    public CharacterHeelOffsetOffMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.CharacterMixerBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

    public override void DisableProcess()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Core.CharacterModel.SetPositionOffsetNoteY);

    B8:
        UnresolvedCall();
    }

    public override void EnableProcess()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Core.CharacterModel.SetPositionOffsetNoteY);

    B8:
        UnresolvedCall();
    }

    public void Initialize(CharacterTrackAsset<TClip>.State state, CharacterModel characterModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B14;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B7;
        goto B14;

    B6:

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B12;
        // cmp x9, x1
        if (ArmCondition.NE) goto B14;
        // cmp x9, x1
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        if (x19 == 0) goto B13;

    B11:
        return;

    B12:
        UnresolvedCall();
        if (x19 != 0) goto B11;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

}
