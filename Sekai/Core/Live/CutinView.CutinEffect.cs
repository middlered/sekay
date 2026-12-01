// Sekai.Core.Live.CutinView.CutinEffect
namespace Sekai.Core.Live;

class CutinView.CutinEffect
{
    static CutinEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public CutinEffect(GameObject effect)
    {
        // Generated implementations: 4, 512 bytes total.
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
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B28;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B28;
        goto B6;

    B5:
        // cmp w8, #5
        if (ArmCondition.GE) goto B24;

    B6:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B12;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        if (x23 == 0) goto B28;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B18;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B16:
        if (x22 == 0) goto B28;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        goto B22;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B22:
        if (x21 == 0) goto B28;
        UnresolvedCall();
        goto B5;

    B24:
        if (x23 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.Tween.Callback>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.DelayCall>(/* … */);
        UnresolvedCall();
        Core.Live.CutinView.CutinEffect.Warmup(/* … */);
        return Result();

    B28:
        UnresolvedCall();
    }

    public void Check()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B6;
        _ = ParticleSystemController.IsPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        TailCall(Sekai.Core.Live.CutinView.CutinEffect.Clear);

    B6:
        UnresolvedCall();
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.transform;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        ParticleSystemController.Stop(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        return;

    B10:
        UnresolvedCall();
    }

    public void Execute()
    {
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B11;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = UnityEngine.AnimatorStateInfo.fullPathHash;
        if (x20 == 0) goto B11;
        UnityEngine.Animator.Play(/* … */);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        _ = UnityEngine.AnimatorStateInfo.length;
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        return;

    B11:
        UnresolvedCall();
    }

    public void SetSprite(Sprite sprite, int index = 0)
    {
        if (x8 == 0) goto B16;
        // cmp w9, w2
        if (ArmCondition.LE) goto B5;
        if (ArmCondition.LS) goto B17;
        if (x0 == 0) goto B16;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);

    B5:
        if (x8 == 0) goto B16;
        // cmp w9, w20
        if (ArmCondition.LE) goto B10;
        if (ArmCondition.LS) goto B17;
        if (x0 == 0) goto B16;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);

    B10:
        if (x8 == 0) goto B16;
        // cmp w9, w20
        if (ArmCondition.LE) goto B15;
        if (ArmCondition.LS) goto B17;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.SpriteRenderer.set_sprite);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private void Warmup()
    {
        if (x0 == 0) goto B5;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.fullPathHash;
        if (x20 == 0) goto B5;
        UnityEngine.Animator.Play(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Animator.Update(/* … */);
        if (x0 == 0) goto B5;
        ParticleSystemController.Play(/* … */);
        Core.Live.CutinView.CutinEffect.Clear(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public bool get_IsAnimationPlaying()
    {
        return Result();
    }

}
