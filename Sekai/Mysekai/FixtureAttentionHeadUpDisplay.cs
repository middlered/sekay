// Sekai.Mysekai.FixtureAttentionHeadUpDisplay
namespace Sekai.Mysekai;

class FixtureAttentionHeadUpDisplay
{
    public FixtureAttentionHeadUpDisplay()
    {
        TailCall(Sekai.Mysekai.HeadUpDisplayBase..ctor);
    }

    private Vector3 GetTargetPosition(Vector3 followTargetPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B10;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (w8 == 0) goto B13;
        if (x20 != 0) goto B8;
        goto B14;

    B13:
        UnresolvedCall();
        if (x20 == 0) goto B14;

    B8:
        // cmp x8, x1
        if (ArmCondition.NE) goto B11;

    B14:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public UniTask HideAsync()
    {
        // Async MoveNext: 608 bytes, 32 blocks, 11 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 2, 620 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        TailJumpIndirect(x2);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.HeadUpDisplayBase.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        Mysekai.GridSize.op_Implicit(/* … */);
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B20;
        TailJumpIndirect(x2);

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B17:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B20:
        UnresolvedCall();

    B21:
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupView(MysekaiSiteType siteType)
    {
        // cmp w8, w1
        TailJumpIndirect(x2);
    }

    public UniTask ShowAsync()
    {
        // Async MoveNext: 608 bytes, 32 blocks, 11 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 2, 620 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void UpdatePosition(Vector3 followTargetPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        _ = UnityEngine.Component.transform;
        Mysekai.FixtureAttentionHeadUpDisplay.GetTargetPosition(/* … */);
        if (x20 == 0) goto B17;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.Screen.height;
        if (x0 == 0) goto B17;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        // fcmp s1, s2
        if (ArmCondition.GE) goto B21;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B17;
        goto B24;

    B21:
        // fcmp s1, s2
        // fcmp s1, #0.0
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B17;

    B24:
        TailCall(UnityEngine.Transform.set_localScale);

    B17:
        UnresolvedCall();
    }

    private bool get_IsEnableDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.get_activeInHierarchy);

    B6:
        UnresolvedCall();
    }

}
