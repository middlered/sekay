// Sekai.LivePerformance.UberObjectBehaviour
namespace Sekai.LivePerformance;

class UberObjectBehaviour
{
    public UberObjectBehaviour()
    {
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

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        // Generated implementations: 4, 128 bytes total.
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
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B48;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;

    B6:
        UnityEngine.Playables.PlayableExtensions.GetPlayState<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 != 0) goto B48;
        if (w8 == 0) goto B11;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B53:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B55;
        goto B25;

    B11:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B53;

    B12:
        if (w8 == 0) goto B16;
        if (x21 == 0) goto B17;

    B14:
        if (x20 != 0) goto B54;
        goto B52;

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B14;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B52;

    B54:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;

    B55:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (w8 == 0) goto B33;
        if (x21 != 0) goto B34;
        goto B49;

    B25:
        if (w8 == 0) goto B28;
        if (x21 != 0) goto B34;
        goto B29;

    B28:
        UnresolvedCall();
        if (x21 != 0) goto B34;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B35;
        goto B52;

    B33:
        UnresolvedCall();
        if (x21 == 0) goto B49;

    B34:
        if (x20 == 0) goto B52;

    B35:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (w8 == 0) goto B39;
        if (x21 == 0) goto B40;

    B37:
        if (x20 != 0) goto B56;
        goto B52;

    B39:
        UnresolvedCall();
        if (x21 != 0) goto B37;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B52;

    B56:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (w9 == 0) goto B58;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B48;

    B45:
        if (x0 == 0) goto B52;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B58:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B45;

    B48:
        return;

    B49:
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B35;

    B52:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        // Generated implementations: 4, 132 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B64;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B64;

    B6:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x20 == 0) goto B65;
        if ((w8 & (1UL << 0)) != 0) goto B68;
        // cmp w8, #1
        if (ArmCondition.NE) goto B68;
        UnityEngine.Playables.PlayableExtensions.GetDuration<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B65;

    B30:
        // cmp w21, w9
        if (ArmCondition.GE) goto B68;
        if (x0 == 0) goto B65;
        _ = UnityEngine.ParticleSystem.main;
        UnityEngine.ParticleSystem.MainModule.set_duration(/* … */);
        if (x8 != 0) goto B30;

    B65:
        UnresolvedCall();

    B68:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B65;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B65;
        UnityEngine.Transform.SetParent(/* … */);

    B12:
        if (x0 == 0) goto B65;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B65;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        if (x0 == 0) goto B65;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (w8 == 0) goto B34;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B35;

    B20:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);

    B23:
        if (w8 == 0) goto B44;
        if (x22 == 0) goto B45;

    B25:
        if (x21 != 0) goto B48;
        goto B65;

    B34:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B35:
        if (w8 == 0) goto B39;
        if (x22 == 0) goto B40;

    B37:
        if (x21 != 0) goto B43;
        goto B65;

    B39:
        UnresolvedCall();
        if (x22 != 0) goto B37;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B65;

    B43:
        goto B49;

    B44:
        UnresolvedCall();
        if (x22 != 0) goto B25;

    B45:
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B65;

    B48:

    B49:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (w8 == 0) goto B53;
        if (x22 == 0) goto B54;

    B51:
        if (x21 != 0) goto B57;
        goto B65;

    B53:
        UnresolvedCall();
        if (x22 != 0) goto B51;

    B54:
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B65;

    B57:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (w8 == 0) goto B60;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B61;
        goto B64;

    B60:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B64;

    B61:
        if (x0 == 0) goto B65;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B65;
        UnityEngine.Animator.PlayInFixedTime(/* … */);

    B64:
        return;
    }

    public override void OnGraphStart(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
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
        LivePerformance.UberObjectBehaviour.FindCharacterPositionNote(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B12;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B12:
        UnresolvedCall();
        return;
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        if (x22 == 0) goto B26;
        UnresolvedCall();
        if (w0 == 0) goto B25;
        // cmp w2, #1
        if (ArmCondition.LT) goto B26;
        System.Array.Clear(/* … */);
        goto B26;

    B25:

    B26:
        UnresolvedCall();
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B20;
        System.Array.Clear(/* … */);
        goto B20;

    B19:

    B20:
        TailCall(Unresolved);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        // Generated implementations: 2, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B5;
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B6;
        goto B22;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B22;

    B6:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x24 == 0) goto B19;
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.LE) goto B12;
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B12;
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x0 == 0) goto B21;
        goto B16;

    B12:
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Animator.PlayInFixedTime(/* … */);
        if (x0 == 0) goto B21;

    B16:
        UnityEngine.Animator.Update(/* … */);

    B21:

    B22:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    public void SetParent(Transform parent)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        UnresolvedCall();
        return;
    }

    public void SetUberObjectInstance(GameObject instance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B52;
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

    B52:
        UnresolvedCall();
        if (w9 == 0) goto B54;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B48;

    B54:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;

    B6:
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.LT) goto B59;
        goto B11;

    B55:
        // cmp w26, w8
        if (ArmCondition.GE) goto B59;

    B11:
        if (x22 == 0) goto B49;
        UnityEngine.ParticleSystem.set_randomSeed(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Transform.parent;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        goto B23;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B17:
        if (x23 == 0) goto B49;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B58;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B23;

    B20:
        _ = UnityEngine.ParticleSystem.loop;
        if (w0 == 0) goto B55;
        goto B25;

    B58:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B23:
        if (x0 == 0) goto B49;
        UnresolvedCall();
        UnityEngine.ParticleSystem.Stop(/* … */);
        _ = UnityEngine.ParticleSystem.loop;
        if (w0 == 0) goto B55;

    B25:
        goto B55;

    B59:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;
        goto B32;

    B30:
        if (x0 == 0) goto B49;

    B31:
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.GE) goto B39;

    B32:
        if (x24 == 0) goto B49;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B62;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;
        goto B37;

    B62:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B37:
        if (x0 != 0) goto B31;

    B49:
        UnresolvedCall();

    B39:
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B65;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B44;
        goto B46;

    B65:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B46;

    B44:
        if (x0 == 0) goto B49;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B46:
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);

    B48:
        return;
    }

    public Action get_OnDestroy()
    {
        return Result();
    }

    public void set_OnDestroy(Action value)
    {
        TailCall(Unresolved);
    }

}
