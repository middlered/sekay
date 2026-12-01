// Sekai.VirtualBoothShop.CollectionoGachaAnimation.State.BoxAnimationState
namespace Sekai.VirtualBoothShop.CollectionoGachaAnimation.State;

class BoxAnimationState
{
    public BoxAnimationState(Transform animationRoot, ScreenLayerCollectionGachaSpinAnimation.IAnimationStateForward stateForward, CancellationToken skipToken)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetCustomProfileCollectionGachaSpinAnimationName(/* … */);
        if (x20 == 0) goto B9;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.SoundManager.FadePlaySEOneShot);

    B9:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Destroy(/* … */);

    B10:
        UnresolvedCall();
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (w8 == 0) goto B12;
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 == 0) goto B13;

    B6:
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B31;

    B12:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 != 0) goto B6;

    B13:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;
        goto B42;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B42;

    B17:
        if (w8 == 0) goto B46;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B47;

    B42:
        if (w8 == 0) goto B48;

    B43:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B3:
        return;

    B44:

    B31:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        SoundManager.FadeStopSE(/* … */);

    B39:
        return;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B42;

    B47:
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B22:
        if (x0 == 0) goto B40;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        UnityEngine.AnimatorStateInfo.IsName(/* … */);
        if (w0 == 0) goto B3;
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B49;

    B30:

    B49:
        CallIndirect(x8);
        goto B39;

    B40:
        UnresolvedCall();
    }

}
