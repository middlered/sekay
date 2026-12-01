// Sekai.MCTimeline.LightBehaviour
namespace Sekai.MCTimeline;

class LightBehaviour
{
    public LightBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        if (w8 != 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x19 == 0) goto B14;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B13;

    B17:
        TailCall(Sekai.MCTimeline.LightBehaviour.UpdateCharacterLight);

    B11:
        return;

    B12:

    B13:
        TailJumpIndirect(x2);

    B14:
        UnresolvedCall();
    }

    public void UpdateCharacterLight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (x8 == 0) goto B19;
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        TailJumpIndirect(x3);

    B19:
        UnresolvedCall();
    }

    public void UpdateStageLight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

    public CharacterModel get_CharacterModel()
    {
        return Result();
    }

    public float get_Duration()
    {
        return Result();
    }

    public float get_Intensity()
    {
        return Result();
    }

    public float get_Offset()
    {
        return Result();
    }

    public IStageManager get_StageManager()
    {
        return Result();
    }

    public LightClip.TargetType get_Target()
    {
        return Result();
    }

    public void set_CharacterModel(CharacterModel value)
    {
        TailCall(Unresolved);
    }

    public void set_Duration(float value)
    {
        return;
    }

    public void set_Intensity(float value)
    {
        return;
    }

    public void set_Offset(float value)
    {
        return;
    }

    public void set_StageManager(IStageManager value)
    {
        TailCall(Unresolved);
    }

    public void set_Target(LightClip.TargetType value)
    {
        return;
    }

}
