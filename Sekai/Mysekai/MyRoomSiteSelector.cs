// Sekai.Mysekai.MyRoomSiteSelector
namespace Sekai.Mysekai;

class MyRoomSiteSelector
{
    static MyRoomSiteSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Animator.StringToHash(/* … */);
        return Result();
    }

    public MyRoomSiteSelector()
    {
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonBase..ctor);
    }

    public override void ChangeEnableView(IReadOnlyList<PlayerActionButtonType> disableActionButtonTypes)
    {
        Mysekai.ActionButton.MysekaiActionButtonBase.ChangeEnableView(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B4:
        UnresolvedCall();
    }

    private static void ChangeSite(MysekaiSiteType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<Mysekai.Event.ChangeSiteEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B5:
        UnresolvedCall();
    }

    public void HideAll()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B36;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B36;

    B6:
        UnityEngine.Animator.SetTrigger(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B17;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x0 == 0) goto B36;
        UnityEngine.Transform.set_localPosition(/* … */);

    B17:
        if (x0 == 0) goto B36;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B26;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x0 == 0) goto B36;
        UnityEngine.Transform.set_localPosition(/* … */);

    B26:
        if (x0 == 0) goto B36;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B35;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        if (x0 == 0) goto B36;
        TailCall(UnityEngine.Transform.set_localPosition);

    B35:
        return;

    B36:
        UnresolvedCall();
    }

    private void InitializeShowAction()
    {
        if (x0 == 0) goto B10;
        _ = UnityEngine.UI.Selectable.image;
        Extensions.GraphicExtensions.SetOpacity(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Transform.set_localPosition);

    B10:
        UnresolvedCall();
    }

    private void SetActiveSmallButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        // cmp w20, #1
        if (ArmCondition.NE) goto B27;
        goto B29;

    B27:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);

    B29:
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        // cmp w20, #2
        if (ArmCondition.NE) goto B32;
        goto B34;

    B32:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);

    B34:
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        // cmp w20, #3
        if (ArmCondition.NE) goto B37;
        goto B39;

    B37:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);

    B39:
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.GameObject.SetActive);

    B25:
        UnresolvedCall();
    }

    private void SetShowAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B8;
        Mysekai.MyRoomSiteSelector.InitializeShowAction(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.UI.Selectable.image;
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        Mysekai.MyRoomSiteSelector.SetActiveSmallButton(/* … */);
        System.Enum.ToString(/* … */);
        if (x19 == 0) goto B8;
        UnityEngine.Animator.SetTrigger(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public override void Setup(List<ValueTuple<PlayerActionButtonType, MysekaiUniqueID>> onShowButtonStack, Action onAction, CancellationToken cancellationToken)
    {
        // Generated implementations: 3, 336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (w8 == 0) goto B5;
        if (x21 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B9:
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 == 0) goto B12;
        if (x21 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B16:
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 == 0) goto B19;
        if (x21 != 0) goto B23;
        goto B20;

    B19:
        UnresolvedCall();
        if (x21 != 0) goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B23:
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.Mysekai.MyRoomSiteSelector.HideAll);
    }

    public override void ShowObject(bool flag)
    {
        if (w1 == 0) goto B2;
        TailCall(Sekai.Mysekai.MyRoomSiteSelector.SetShowAction);

    B2:
        TailCall(Sekai.Mysekai.MyRoomSiteSelector.HideAll);
    }

}
