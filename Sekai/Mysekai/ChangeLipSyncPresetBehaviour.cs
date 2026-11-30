// Sekai.Mysekai.ChangeLipSyncPresetBehaviour
namespace Sekai.Mysekai;

class ChangeLipSyncPresetBehaviour
{
    public ChangeLipSyncPresetBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void Initialize(ChangeLipSyncPresetClip clip, ChangeLipSyncPresetTrack track)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        Mysekai.ChangeLipSyncPresetBehaviour.TryGetMaterialController(/* … */);
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        Mysekai.ChangeLipSyncPresetBehaviour.TryGetMaterialController(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B15;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B10:
        if (x0 == 0) goto B16;
        _ = Mysekai.Timeline.ChangeLipSyncPresetClip.IsChangeLipSyncPreset;
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B16;
        _ = Mysekai.Timeline.ChangeLipSyncPresetClip.NpcAvatarLipSyncPatternName;
        if (x20 == 0) goto B16;
        TailCall(Sekai.Mysekai.NPCAvatarView.ChangeLipSyncPattern);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private NPCAvatarView TryGetMaterialController()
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
        Mysekai.Timeline.ChangeLipSyncPresetTrack.GetBindingCharacter(/* … */);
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
        TailCall(Sekai.Mysekai.Timeline.ChangeLipSyncPresetTrack.GetBindingCharacter);

    B21:
        UnresolvedCall();
    }

    private NPCAvatarView get_NpcAvatarView()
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
        TailCall(Sekai.Mysekai.Timeline.ChangeLipSyncPresetTrack.GetBindingCharacter);

    B8:
        UnresolvedCall();
    }

}
