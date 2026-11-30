// Sekai.Mysekai.Timeline.ChangeFixtureCharacterMouthTextureTrack
namespace Sekai.Mysekai.Timeline;

class ChangeFixtureCharacterMouthTextureTrack
{
    public ChangeFixtureCharacterMouthTextureTrack()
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

    protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B8;
        // cmp w13, w12
        if (ArmCondition.HS) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B14:
        UnresolvedCall();
        goto B18;

    B15:
        // cmp x11, x10
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B17:
        if (w8 == 0) goto B14;

    B18:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    public FixtureIdleAnimation GetBindingObject()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B3:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B5:
        if (w8 == 0) goto B20;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B14:
        if (x0 == 0) goto B23;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.HS) goto B22;
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B22:
        // cmp x9, x8
        return Result();

    B23:
        UnresolvedCall();
    }

}
