// Sekai.Mysekai.SelectFixtureHeadUpDisplayView
namespace Sekai.Mysekai;

class SelectFixtureHeadUpDisplayView
{
    public SelectFixtureHeadUpDisplayView()
    {
        TailCall(Sekai.Mysekai.HeadUpDisplayBase..ctor);
    }

    public void ChangeSelectFixture(MysekaiUniqueID uid, bool isSwitch, Action onClickHUD)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B30;
        Mysekai.MysekaiCustomButton.RemoveAllAndAddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        Mysekai.FixtureManager.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B9;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B9:
        UnresolvedCall();
        goto B29;

    B10:
        if (x23 == 0) goto B30;
        _ = Mysekai.FixtureController.Height;
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        _ = Mysekai.FixtureController.ViewObject;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.position;
        Mysekai.SelectFixtureHeadUpDisplayView.GetTargetPosition(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w22 & (1UL << 0)) == 0) goto B17;
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B20;
        goto B19;

    B17:
        if (x0 == 0) goto B30;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        goto B28;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B25:
        if (x21 == 0) goto B30;
        Mysekai.ScreenLayerMysekaiHUD.GetEnableNavigateIcon(/* … */);
        if (w0 == 0) goto B28;
        Mysekai.ScreenLayerMysekaiHUD.InvisibleNavigateIcon(/* … */);

    B28:

    B29:
        TailJumpIndirect(x2);

    B30:
        UnresolvedCall();
    }

    public void ChangeSelectNPC(MysekaiUniqueID uid, MysekaiUniqueID prevUID, bool isSwitch, Action onClickHUD)
    {
        // Generated implementations: 2, 188 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.SelectFixtureHeadUpDisplayView.<>c__DisplayClass7_0>(/* … */);
        if (x20 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B36;
        Mysekai.MysekaiCustomButton.RemoveAllAndAddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B11;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B11:
        UnresolvedCall();
        goto B30;

    B12:
        if (x0 == 0) goto B36;
        CallIndirect(x9);
        if (x23 == 0) goto B36;
        _ = Mysekai.NPCAvatarPresenter.HipTransform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if (x0 == 0) goto B36;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Transform.position;
        Mysekai.SelectFixtureHeadUpDisplayView.GetTargetPosition(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w21 & (1UL << 0)) == 0) goto B20;
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        UnresolvedCall();
        Mysekai.NPCAvatarPresenter.IsEnableNavigateTalkIcon(/* … */);
        if (w0 != 0) goto B22;
        goto B27;

    B20:
        if (x0 == 0) goto B36;
        UnityEngine.Transform.set_localPosition(/* … */);
        Mysekai.NPCAvatarPresenter.IsEnableNavigateTalkIcon(/* … */);
        if (w0 == 0) goto B27;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B27:
        _ = Mysekai.NPCAvatarPresenter.IsTweeting;
        if (w0 == 0) goto B34;

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.TweetSelectingEvent>(/* … */);
        if (x21 == 0) goto B36;
        Mysekai.EventDispatcher.Publish(/* … */);

    B30:
        goto B35;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B32:
        if (x21 == 0) goto B36;
        Mysekai.ScreenLayerMysekaiHUD.InvisibleTalkIcon(/* … */);
        _ = Mysekai.NPCAvatarPresenter.IsTweeting;
        if (w0 != 0) goto B28;

    B34:

    B35:
        CallIndirect(x8);
        return;

    B36:
        UnresolvedCall();
    }

    public void ChangeSelectSketchFixture(FixtureController target, bool isSwitch, Action onClickHUD)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B19;
        Mysekai.MysekaiCustomButton.RemoveAllAndAddListener(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B8;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B8:
        UnresolvedCall();
        goto B18;

    B9:
        if (x22 == 0) goto B19;
        _ = Mysekai.FixtureController.Height;
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        _ = Mysekai.FixtureController.ViewObject;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        Mysekai.SelectFixtureHeadUpDisplayView.GetTargetPosition(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w21 & (1UL << 0)) == 0) goto B15;
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        UnresolvedCall();
        goto B17;

    B15:
        if (x0 == 0) goto B19;
        UnityEngine.Transform.set_localPosition(/* … */);

    B17:

    B18:
        TailJumpIndirect(x2);

    B19:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        TailCall(Unresolved);

    B2:
        return;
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
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B8;
        goto B9;

    B7:
        UnresolvedCall();
        if (x20 == 0) goto B9;

    B8:
        // cmp x8, x1
        if (ArmCondition.NE) goto B11;

    B9:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public void ResetFollowTarget()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailJumpIndirect(x2);
    }

    public void ResetTargetAction()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    public void Setup()
    {
        Mysekai.HeadUpDisplayBase.Setup(/* … */);
        TailJumpIndirect(x2);
    }

    private void Update()
    {
        TailCall(Sekai.Mysekai.SelectFixtureHeadUpDisplayView.UpdateFollowTargetPos);
    }

    public void UpdateFollowTargetPos()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.position;
        TailJumpIndirect(x2);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public override void UpdatePosition(Vector3 followTargetPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        DG.Tweening.TweenExtensions.IsPlaying(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        TailCall(Sekai.Mysekai.HeadUpDisplayBase.UpdatePosition);
    }

}
