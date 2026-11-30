// Sekai.ScreenLayerMysekaiEditTutorialNavigate
namespace Sekai;

class ScreenLayerMysekaiEditTutorialNavigate
{
    public ScreenLayerMysekaiEditTutorialNavigate()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        if (x20 == 0) goto B8;
        ScreenLayerMysekaiEditTutorialNavigateView.Reset(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B8:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void PlaySwipeNavigate(Vector2 from, Vector2 to)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMysekaiEditTutorialNavigateView.PlaySwipeNavigate);

    B2:
        UnresolvedCall();
    }

    public void SetupRect(float x, float y, float width, float height)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMysekaiEditTutorialNavigateView.SetupRect);

    B2:
        UnresolvedCall();
    }

    public void StopAllNavigate()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMysekaiEditTutorialNavigateView.Reset);

    B2:
        UnresolvedCall();
    }

    public void StopSwipeNavigate()
    {
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void SwipeNavigate(Camera camera, Vector3 gridPos1, Vector3 gridPos2, Vector3 swipePos1, Vector3 swipePos2)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B21;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;

    B6:
        _ = ScreenManager.RenderCamera;
        if (x20 == 0) goto B21;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B10;
        if (x22 == 0) goto B11;

    B9:
        // cmp x9, x8
        goto B12;

    B10:
        UnresolvedCall();
        if (x22 != 0) goto B9;

    B11:

    B12:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        // cmp x9, x8

    B14:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        // cmp x9, x8

    B16:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        // cmp x9, x8

    B18:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        if (x0 == 0) goto B21;
        ScreenLayerMysekaiEditTutorialNavigateView.SetupRect(/* … */);
        if (x0 == 0) goto B21;
        ScreenLayerMysekaiEditTutorialNavigateView.PlaySwipeNavigate(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    public void TapNavigate(Camera camera, Vector3 tapPos)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        _ = ScreenManager.RenderCamera;
        if (x21 == 0) goto B15;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B10;
        if (x21 == 0) goto B11;

    B9:
        // cmp x9, x8
        goto B12;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B11:

    B12:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        if (x0 == 0) goto B15;
        ScreenLayerMysekaiEditTutorialNavigateView.SetupCircle(/* … */);
        if (x0 == 0) goto B15;
        ScreenLayerMysekaiEditTutorialNavigateView.PlayTapNavigate(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

}
