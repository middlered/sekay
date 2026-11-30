// Sekai.Core.Streaming.MaterialChangeTrack
namespace Sekai.Core.Streaming;

class MaterialChangeTrack
{
    public MaterialChangeTrack()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);
    }

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        UnityEngine.Debug.Log(/* … */);
        UnityEngine.Timeline.TrackAsset.CreateTrackMixer(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B90;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Debug.LogError(/* … */);
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:

    B14:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B17:
        if (x0 == 0) goto B90;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B29;
        // cmp w11, w9
        if (ArmCondition.HS) goto B35;
        // cmp w11, w9
        if (ArmCondition.LO) goto B36;

    B21:
        // cmp x9, x8
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B31;

    B23:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B38;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B43;

    B29:
        UnresolvedCall();
        if (w8 == 0) goto B22;

    B30:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Debug.LogError(/* … */);
        if (w8 != 0) goto B13;
        goto B12;

    B35:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B21;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B30;
        goto B22;

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnityEngine.Debug.LogError(/* … */);
        if (w8 != 0) goto B13;
        goto B12;

    B42:

    B43:
        CallIndirect(x8);
        if (x0 == 0) goto B85;
        goto B46;

    B45:
        if (x22 == 0) goto B85;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B70;
        if (x22 == 0) goto B87;
        if (x9 == 0) goto B58;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B56;

    B58:
        UnresolvedCall();
        goto B60;

    B59:

    B60:
        CallIndirect(x8);
        if (x0 == 0) goto B86;
        if (x8 == 0) goto B63;
        // cmp w12, w11
        if (ArmCondition.HS) goto B65;

    B63:
        if (w8 != 0) goto B67;
        goto B66;

    B65:
        // cmp x10, x9
        if (w8 != 0) goto B67;

    B66:
        UnresolvedCall();

    B67:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;
        if (x22 == 0) goto B88;
        UnresolvedCall();
        Core.Streaming.MaterialChangeClip.SetMaterialChangeController(/* … */);
        goto B45;

    B70:
        if (x21 == 0) goto B78;

    B71:
        if (x9 == 0) goto B75;

    B73:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B76;
        if (ArmCondition.NE) goto B73;

    B75:
        UnresolvedCall();
        goto B77;

    B76:

    B77:
        CallIndirect(x8);

    B78:
        if (x0 != 0) goto B91;
        // cmp w22, #7
        if (ArmCondition.EQ) goto B81;
        if (w22 != 0) goto B15;

    B81:
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B90;
        UnresolvedCall();
        UnresolvedCall();
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B14;

    B85:
        UnresolvedCall();
        goto B89;

    B86:
        UnresolvedCall();
        goto B89;

    B87:
        UnresolvedCall();
        goto B89;

    B88:
        UnresolvedCall();

    B89:

    B90:
        UnresolvedCall();

    B91:
        UnresolvedCall();
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;

    B100:
        // cmp w1, #1
        if (ArmCondition.NE) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B71;
        goto B78;

    B104:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnCreateClip(TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Timeline.TrackAsset.OnCreateClip(/* … */);
        if (x20 == 0) goto B18;
        if (x8 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B17;

    B8:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B10:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B12:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        UnresolvedCall();
        if (x20 == 0) goto B18;
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

}
