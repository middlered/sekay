// Sekai.AreaObjectWorldTreeView
namespace Sekai;

class AreaObjectWorldTreeView
{
    public AreaObjectWorldTreeView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Unresolved);
    }

    public void DestroyOneShotEffect(float delay = 0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Object.Destroy);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;
    }

    public void Initialize(int treeId, WorldTreeType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterAreaSpiritWorldTree(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B6:
        if (w8 == 0) goto B12;

    B7:
        if (x21 != 0) goto B13;
        goto B16;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B10:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        if (x21 == 0) goto B16;

    B13:
        if (x0 == 0) goto B16;
        ColorFader.Initialize(/* … */);
        AreaObjectWorldTreeView.PlayAnimation(/* … */);
        if (x8 == 0) goto B16;
        AreaObjectWorldTreeView.PlayTreeEffect(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void InitializeAnimation()
    {
        AreaObjectWorldTreeView.PlayAnimation(/* … */);
        if (x8 == 0) goto B2;
        TailCall(Sekai.AreaObjectWorldTreeView.PlayTreeEffect);

    B2:
        UnresolvedCall();
    }

    public void OnDisable()
    {
        return;
    }

    public void OnEnable()
    {
        return;
    }

    public void PauseAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B11;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B3;

    B11:
        // cmp w8, #8
        if (ArmCondition.HI) goto B3;
        if (x0 == 0) goto B10;
        _ = Spine.Unity.SkeletonAnimation.AnimationState;
        if (x0 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    public void PlayAnimation(TreeState state, bool isLoop)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B6;
        goto B28;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B28;

    B6:
        if (w8 == 0) goto B28;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Cysharp.Text.ZString.CreateStringBuilder(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Cysharp.Text.Utf16ValueStringBuilder.AppendFormat<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B30;
        _ = Spine.Unity.SkeletonAnimation.AnimationState;
        Cysharp.Text.Utf16ValueStringBuilder.ToString(/* … */);
        if (x21 == 0) goto B31;
        Spine.AnimationState.SetAnimation(/* … */);

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B29;
        if ((w20 & (1UL << 0)) != 0) goto B28;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        Cysharp.Text.ZString.CreateStringBuilder(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        Cysharp.Text.Utf16ValueStringBuilder.AppendFormat<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B33;
        _ = Spine.Unity.SkeletonAnimation.AnimationState;
        Cysharp.Text.Utf16ValueStringBuilder.ToString(/* … */);
        if (x19 == 0) goto B34;
        Spine.AnimationState.AddAnimation(/* … */);

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        if (x19 != 0) goto B32;

    B28:
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B35;

    B31:
        UnresolvedCall();
        goto B35;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B48;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        goto B25;

    B43:
        UnresolvedCall();
        goto B52;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        goto B14;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void PlayTreeEffect(TreeState state)
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.AreaObjectWorldTreeView.PlayTreeEffect);

    B5:
        UnresolvedCall();
    }

    public void PlayTreeEffect(string assetBundleName, TreeState state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B46;
        AreaController.GetTreeEffectLoadedAsset(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B45;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B45;

    B7:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B50;
        if (w21 != 0) goto B45;
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B11:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B46;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B46;
        TailCall(UnityEngine.Transform.set_localPosition);

    B50:
        if (w9 == 0) goto B52;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B19:
        if (w8 == 0) goto B29;

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;
        goto B33;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B23:
        if (x0 == 0) goto B46;
        TailCall(UnityEngine.GameObject.SetActive);

    B52:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B26:
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.Destroy(/* … */);

    B33:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B46;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B46;
        UnityEngine.Transform.set_localPosition(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B43;
        if (w8 == 0) goto B44;

    B39:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B45;

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        TailCall(UnityEngine.Object.Destroy);

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B40;

    B45:
        return;

    B46:
        UnresolvedCall();
    }

    public void ResumuAnimation(float timeScale = 1)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B11;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B3;

    B11:
        // cmp w8, #8
        if (ArmCondition.HI) goto B3;
        if (x0 == 0) goto B10;
        _ = Spine.Unity.SkeletonAnimation.AnimationState;
        if (x0 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    public void SetDrawOrder(int orderInLayer)
    {
        return;
    }

    public ColorFader get_ColorFader()
    {
        return Result();
    }

    public int get_DrawOrder()
    {
        return Result();
    }

    public AreaObjectOriginPosition get_OriginPosition()
    {
        return Result();
    }

    public Vector2 get_TalkBalloonOffset()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
