// Sekai.MCTimeline.StageObjectBehaviour
namespace Sekai.MCTimeline;

class StageObjectBehaviour
{
    public StageObjectBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        MCTimeline.StageObjectBehaviour.SpawnStageObject(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
        goto B17;

    B16:
        UnresolvedCall();

    B17:

    B18:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SpawnStageObject(StageObjectData spawnData, MasterGameCharacter masterGameCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        if (x21 == 0) goto B21;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B11;
        goto B21;

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B21;

    B11:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x19 == 0) goto B29;
        if (x0 == 0) goto B21;

    B28:
        TailCall(UnityEngine.Transform.set_localScale);

    B29:
        if (x0 != 0) goto B28;

    B21:
        UnresolvedCall();
    }

    public Dictionary<int, MasterGameCharacter> get_GameCharacters()
    {
        return Result();
    }

    public IStageManager get_Stage()
    {
        return Result();
    }

    public List<StageObjectData> get_StageObjectDataList()
    {
        return Result();
    }

    public void set_GameCharacters(Dictionary<int, MasterGameCharacter> value)
    {
        TailCall(Unresolved);
    }

    public void set_Stage(IStageManager value)
    {
        TailCall(Unresolved);
    }

    public void set_StageObjectDataList(List<StageObjectData> value)
    {
        TailCall(Unresolved);
    }

}
