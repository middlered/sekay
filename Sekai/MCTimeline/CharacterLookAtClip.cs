// Sekai.MCTimeline.CharacterLookAtClip
namespace Sekai.MCTimeline;

class CharacterLookAtClip
{
    public CharacterLookAtClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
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
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        // cmp w8, #3
        if (ArmCondition.HI) goto B6;

    B6:
        if (x20 == 0) goto B13;
        UnresolvedCall();
        MCTimeline.CharacterLookAtClip.GetLookAtPosition(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B16;

    B11:

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private Vector3 GetLookAtPosition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x0 == 0) goto B13;
        VirtualLive.VirtualLivePerformerBundleBuildData.GetPosition(/* … */);
        return Result();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        goto B12;

    B11:
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    private float GetLookAtSpeedLate()
    {
        // cmp w8, #3
        if (ArmCondition.HI) goto B2;

    B2:
        return Result();
    }

    public Vector2 get_Angle()
    {
        return Result();
    }

    public string get_Direction()
    {
        return Result();
    }

    public bool get_IsContinuousLookAt()
    {
        return Result();
    }

    public CharacterLookAtClip.TargetType get_LookAtTargetType()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        return Result();
    }

    public CharacterLookAtClip.Speed get_SpeedType()
    {
        return Result();
    }

    public int get_TargerCharacterId()
    {
        return Result();
    }

    public void set_Angle(Vector2 value)
    {
        return;
    }

    public void set_Direction(string value)
    {
        TailCall(Unresolved);
    }

    public void set_IsContinuousLookAt(bool value)
    {
        return;
    }

    public void set_LookAtTargetType(CharacterLookAtClip.TargetType value)
    {
        return;
    }

    public void set_Position(Vector3 value)
    {
        return;
    }

    public void set_SpeedType(CharacterLookAtClip.Speed value)
    {
        return;
    }

    public void set_TargerCharacterId(int value)
    {
        return;
    }

}
