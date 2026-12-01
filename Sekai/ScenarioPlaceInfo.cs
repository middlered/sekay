// Sekai.ScenarioPlaceInfo
namespace Sekai;

class ScenarioPlaceInfo
{
    public ScenarioPlaceInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide(Action onFinished)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B4:
        return;

    B8:
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.rect;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScenarioPlaceInfo.Play);

    B12:
        UnresolvedCall();
    }

    public void Initialize()
    {
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B2;
        CallIndirect(x9);
        TailCall(Sekai.ScenarioPlaceInfo.Reset);

    B2:
        UnresolvedCall();
    }

    private void OnFinishedSlideIn(Action onFinished)
    {
        CP.SystemUtility.SafeCallback(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.ScenarioPlaceInfo.Hide);

    B2:
        return;
    }

    private void Play(float fromX, float toX, Action callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        _ = UnityEngine.RectTransform.anchoredPosition;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.ContinueWith);

    B7:
        UnresolvedCall();
    }

    public void Reset()
    {
        if (x20 == 0) goto B5;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void SetActive(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetPlaceName(string text)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    public void Show(string placeName, Action onFinished)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScenarioPlaceInfo.Play);

    B7:
        UnresolvedCall();
    }

    private float get_DefaultPosX()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B3;
        _ = UnityEngine.RectTransform.rect;
        return Result();

    B3:
        UnresolvedCall();
    }

    public bool get_IsActive()
    {
        return Result();
    }

    public void set_IsActive(bool value)
    {
        return;
    }

}
