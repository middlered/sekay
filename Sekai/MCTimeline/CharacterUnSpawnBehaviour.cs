// Sekai.MCTimeline.CharacterUnSpawnBehaviour
namespace Sekai.MCTimeline;

class CharacterUnSpawnBehaviour
{
    public CharacterUnSpawnBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        // Generated implementations: 2, 312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        Core.VirtualLive.PerformerModel.OnUnspawn(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.Core.VirtualLive.PerformerModel.PlayAlphaTween);

    B7:
        TailCall(Sekai.MCTimeline.CharacterUnSpawnBehaviour.<OnBehaviourPlay>g__Unspawn|32_0);

    B8:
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

    public float get_Offset()
    {
        return Result();
    }

    public Action<int> get_OnUnspawn()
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

    public void set_Offset(float value)
    {
        return;
    }

    public void set_OnUnspawn(Action<int> value)
    {
        TailCall(Unresolved);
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
