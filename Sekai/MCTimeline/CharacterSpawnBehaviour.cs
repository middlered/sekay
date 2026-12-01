// Sekai.MCTimeline.CharacterSpawnBehaviour
namespace Sekai.MCTimeline;

class CharacterSpawnBehaviour
{
    public CharacterSpawnBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        TailCall(Sekai.MCTimeline.CharacterSpawnBehaviour.SpawnCharacter);
    }

    public void SpawnCharacter()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (x0 == 0) goto B25;
        Core.VirtualLive.PerformerModel.SetPosition(/* … */);
        if (x0 == 0) goto B25;
        Core.VirtualLive.PerformerModel.Rotation(/* … */);
        if (x0 == 0) goto B25;
        Core.VirtualLive.PerformerModel.ChangeMotion(/* … */);
        if (x0 == 0) goto B25;
        Core.VirtualLive.PerformerModel.ChangeFacial(/* … */);
        if (x20 == 0) goto B25;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if (x0 == 0) goto B25;
        Core.VirtualLive.PerformerModel.ResetSpringBone(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B25;
        Core.VirtualLive.PerformerModel.PlayAlphaTween(/* … */);
        goto B24;

    B22:
        if (x20 == 0) goto B25;
        Core.VirtualLive.MCTimelineUtil.KeepLockOnCharacter(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public PerformerModel get_Character()
    {
        return Result();
    }

    public int get_Character3dId()
    {
        return Result();
    }

    public float get_Duration()
    {
        return Result();
    }

    public string get_EffectKey()
    {
        return Result();
    }

    public string get_FacialKey()
    {
        return Result();
    }

    public LockOnModule get_LockOnModule()
    {
        return Result();
    }

    public string get_MotionKey()
    {
        return Result();
    }

    public float get_Offset()
    {
        return Result();
    }

    public Action<int> get_OnCharacterSpawn()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        return Result();
    }

    public float get_RotationY()
    {
        return Result();
    }

    public IStageManager get_StageManager()
    {
        return Result();
    }

    public bool get_UseCharacterFade()
    {
        return Result();
    }

    public void set_Character(PerformerModel value)
    {
        TailCall(Unresolved);
    }

    public void set_Character3dId(int value)
    {
        return;
    }

    public void set_Duration(float value)
    {
        return;
    }

    public void set_EffectKey(string value)
    {
        TailCall(Unresolved);
    }

    public void set_FacialKey(string value)
    {
        TailCall(Unresolved);
    }

    public void set_LockOnModule(LockOnModule value)
    {
        TailCall(Unresolved);
    }

    public void set_MotionKey(string value)
    {
        TailCall(Unresolved);
    }

    public void set_Offset(float value)
    {
        return;
    }

    public void set_OnCharacterSpawn(Action<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_Position(Vector3 value)
    {
        return;
    }

    public void set_RotationY(float value)
    {
        return;
    }

    public void set_StageManager(IStageManager value)
    {
        TailCall(Unresolved);
    }

    public void set_UseCharacterFade(bool value)
    {
        return;
    }

}
