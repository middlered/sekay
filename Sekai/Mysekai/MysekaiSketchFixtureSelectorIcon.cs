// Sekai.Mysekai.MysekaiSketchFixtureSelectorIcon
namespace Sekai.Mysekai;

class MysekaiSketchFixtureSelectorIcon
{
    public MysekaiSketchFixtureSelectorIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;

    B7:
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public void HideThumbnailText()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsThumbnail.set_VisibleInnerText);

    B5:
        UnresolvedCall();
    }

    private Vector3 LobbyToUIPosition(Vector3 worldPosition)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.GetUICamera(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Camera.ScreenToWorldPoint);

    B11:
        UnresolvedCall();
    }

    public void SetActiveChangeTargetButton(bool isActive)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetFixtureThumbnailIcon(FixtureController fixtureController, bool isEnableSketch, bool hasBluePrint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B8;
        _ = Mysekai.FixtureController.FixtureId;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.ColorId;
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.UIPartsFixtureThumbnail.Setup(/* … */);
        if (x0 == 0) goto B8;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    public void SetSketchSelectorIconVisible(bool isVisible)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetToFollowPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        Mysekai.MysekaiSketchFixtureSelectorIcon.LobbyToUIPosition(/* … */);
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.Transform.set_position);

    B8:
        UnresolvedCall();
    }

    public void Setup(Action onClickLeftButton, Action onClickRightButton)
    {
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (w8 == 0) goto B10;
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B9:
        TailCall(Sekai.Mysekai.MysekaiSketchFixtureSelectorIcon.SetToFollowPosition);

    B10:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B11:
        UnresolvedCall();
    }

    public UserResource get_TargetResource()
    {
        return Result();
    }

}
