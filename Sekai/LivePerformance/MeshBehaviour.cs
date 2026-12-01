// Sekai.LivePerformance.MeshBehaviour
namespace Sekai.LivePerformance;

class MeshBehaviour
{
    public MeshBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private Transform FindCharacterPositionNote(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B21;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnityEngine.GameObject.Find(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B21;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B6:
        if (x19 == 0) goto B14;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B21:
        return Result();

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B10:
        if (x19 == 0) goto B14;
        return Result();

    B14:
        UnresolvedCall();
    }

    public void FollowingCharacter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        goto B17;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B24:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s2, s0
        if (ArmCondition.LE) goto B27;
        goto B21;

    B17:
        return;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:

    B21:
        if (x19 == 0) goto B23;
        TailCall(UnityEngine.Transform.set_up);

    B23:
        UnresolvedCall();
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.transform;
        LivePerformance.MeshBehaviour.SetTransform(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x8 == 0) goto B17;
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B13:
        if (x10 == 0) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public override void OnGraphStart(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        LivePerformance.MeshBehaviour.FindCharacterPositionNote(/* … */);
        TailCall(Sekai.LivePerformance.MeshBehaviour.SetTarget);
    }

    public override void OnPlayableCreate(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnityEngine.Playables.PlayableBehaviour.OnPlayableCreate(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B4:
        if (w8 == 0) goto B14;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B6:
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnityEngine.Object.set_hideFlags(/* … */);
        if (w8 != 0) goto B5;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.DestroyImmediate(/* … */);

    B8:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void SetParent(Transform parent)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B23;
        UnityEngine.Transform.SetParent(/* … */);

    B14:
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x0 == 0) goto B23;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.Transform.set_localRotation);

    B23:
        UnresolvedCall();
    }

    public void SetProperty(Color color, float intensity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x9 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x10 == 0) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SetTarget(Transform target, Vector3 targetScale)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B27;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B6:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B28;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B27;

    B28:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.transform;
        TailCall(Sekai.LivePerformance.MeshBehaviour.SetTransform);

    B15:
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B26;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x0 == 0) goto B26;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x0 == 0) goto B26;
        TailCall(UnityEngine.Transform.set_localRotation);

    B26:
        UnresolvedCall();
    }

    private void SetTransform(Transform transform, Vector3 targetPosition, Vector3 targetScale)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        if (x19 == 0) goto B10;
        _ = UnityEngine.Transform.parent;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B13:
        if (x19 != 0) goto B9;
        goto B10;

    B6:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.lossyScale;
        if (x19 == 0) goto B10;

    B9:
        UnityEngine.Transform.set_localScale(/* … */);
        TailCall(UnityEngine.Transform.set_localPosition);

    B10:
        UnresolvedCall();
    }

}
