// Sekai.LivePerformance.AmbientLightTrack
namespace Sekai.LivePerformance;

class AmbientLightTrack
{
    public AmbientLightTrack()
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

    B2:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B73;
        if (x9 == 0) goto B84;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B84:
        UnresolvedCall();
        goto B85;

    B8:

    B85:
        CallIndirect(x9);

    B10:
        if (x24 == 0) goto B70;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x24 == 0) goto B71;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        LivePerformance.AmbientLightTrack.RenameClipDisplayName(/* … */);
        goto B10;

    B26:
        if (x25 == 0) goto B34;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);

    B34:
        if (x24 != 0) goto B74;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B73;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B73;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B47;
        // cmp x9, x8
        if (w8 == 0) goto B48;

    B41:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnityEngine.Debug.LogWarning(/* … */);
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        goto B69;

    B47:
        if (w8 != 0) goto B41;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;

    B49:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x19 == 0) goto B73;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B57;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B58;

    B54:
        if (x20 == 0) goto B73;
        UnresolvedCall();
        if (w8 != 0) goto B68;
        goto B67;

    B57:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B54;

    B58:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B63;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B64;

    B60:
        if (x20 == 0) goto B73;
        UnresolvedCall();
        if (w8 != 0) goto B68;
        goto B67;

    B63:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B60;

    B64:
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        UnityEngine.Debug.LogError(/* … */);
        if (w8 != 0) goto B68;

    B67:
        UnresolvedCall();

    B68:

    B69:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B70:
        UnresolvedCall();
        goto B72;

    B71:
        UnresolvedCall();

    B72:

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        goto B86;
        goto B86;
        goto B86;
        goto B86;

    B86:
        // cmp w1, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B27;
        goto B34;

    B88:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RenameClipDisplayName(TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w12, w11
        if (ArmCondition.LO) goto B9;
        // cmp x10, x9
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B8;
        UnityEngine.ColorUtility.ToHtmlStringRGB(/* … */);
        System.String.Concat(/* … */);
        TailCall(Unresolved);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

}
