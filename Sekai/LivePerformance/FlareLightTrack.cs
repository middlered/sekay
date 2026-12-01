// Sekai.LivePerformance.FlareLightTrack
namespace Sekai.LivePerformance;

class FlareLightTrack
{
    public FlareLightTrack()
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

    B2:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B46;
        if (x9 == 0) goto B57;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B57:
        UnresolvedCall();
        goto B58;

    B8:

    B58:
        CallIndirect(x9);

    B10:
        if (x24 == 0) goto B43;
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
        if (x24 == 0) goto B44;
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
        LivePerformance.FlareLightTrack.RenameClipDisplayName(/* … */);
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
        if (x24 != 0) goto B47;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B46;
        UnresolvedCall();
        if (x20 == 0) goto B46;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B46;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B46;
        // cmp x9, x8
        if (ArmCondition.NE) goto B46;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B27;
        goto B34;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RenameClipDisplayName(TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (x9 == 0) goto B5;
        // cmp w13, w12
        if (ArmCondition.HS) goto B9;

    B5:
        if (w8 == 0) goto B10;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B7:
        if (x20 == 0) goto B12;
        UnityEngine.ColorUtility.ToHtmlStringRGB(/* … */);
        System.String.Concat(/* … */);
        TailCall(Unresolved);

    B9:
        // cmp x11, x10
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

}
