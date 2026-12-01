// Sekai.TreeTalkBalloonController
namespace Sekai;

class TreeTalkBalloonController
{
    public TreeTalkBalloonController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(UnityEngine.Behaviour.set_enabled);
    }

    public void HidePause(float duration = 0.4)
    {
        if (x0 == 0) goto B3;
        TreeTalkBalloon.FadeOut(/* … */);
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void Init(MonoBehaviour executor, AreaObjectWorldTree refSpawnTree, Camera areaCamera, Camera uiCamera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    private void OnFinishTalkBalloon(TreeTalkBalloon tb)
    {
        return;
    }

    public void SetActive(bool isActive)
    {
        TailCall(UnityEngine.Behaviour.set_enabled);
    }

    public TreeTalkBalloon Show(Transform target, Vector2 offset, string text)
    {
        if (x21 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B15;
        if (x0 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        TreeTalkBalloon.FadeInText(/* … */);
        if (x21 == 0) goto B15;
        if (x0 == 0) goto B8;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B8:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B15;
        UnityEngine.Transform.set_localScale(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    public void ShowResume()
    {
        if (x21 == 0) goto B5;
        if (x0 == 0) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B3:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void Stop()
    {
        if (x0 == 0) goto B3;
        TreeTalkBalloon.FadeOut(/* … */);
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

}
