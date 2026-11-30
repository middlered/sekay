// Sekai.RankLive.TierPointIconView
namespace Sekai.RankLive;

class TierPointIconView
{
    public TierPointIconView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Animator.StringToHash(/* … */);
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Activate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B4;
        goto B19;

    B8:
        if (x0 == 0) goto B19;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x20 == 0) goto B19;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x19 == 0) goto B19;
        CallIndirect(x9);
        return;

    B19:
        UnresolvedCall();
    }

    public void Deactivate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B4;
        goto B19;

    B8:
        if (x0 == 0) goto B19;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x20 == 0) goto B19;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x19 == 0) goto B19;
        CallIndirect(x9);
        return;

    B19:
        UnresolvedCall();
    }

    public void PlayAddtiveAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B4;
        goto B11;

    B8:
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Animator.SetBool(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void PlaySubtractionAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B4;
        goto B11;

    B8:
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Animator.SetBool(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public bool get_PlayingAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        UnityEngine.AnimatorStateInfo.IsName(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        UnityEngine.AnimatorStateInfo.IsName(/* … */);
        if (w0 == 0) goto B8;

    B7:
        _ = UnityEngine.AnimatorStateInfo.normalizedTime;
        // fcmp s0, s1

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

}
