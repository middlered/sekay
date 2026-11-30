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
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;

    B3:
        return;

    B4:
        if (w8 == 0) goto B12;
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 == 0) goto B13;

    B6:
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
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
        goto B19;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B17:
        if (w8 == 0) goto B33;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B34;

    B19:
        if (w8 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B40;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        UnityEngine.AnimatorStateInfo.IsName(/* … */);
        if (w0 == 0) goto B3;
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B38;

    B30:

    B31:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        SoundManager.FadeStopSE(/* … */);
        goto B39;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B34:
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B21;
        goto B20;

    B37:

    B38:
        CallIndirect(x8);

    B39:
        return;

    B40:
        UnresolvedCall();
    }

}
