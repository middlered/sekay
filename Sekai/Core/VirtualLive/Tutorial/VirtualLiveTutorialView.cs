// Sekai.Core.VirtualLive.Tutorial.VirtualLiveTutorialView
namespace Sekai.Core.VirtualLive.Tutorial;

class VirtualLiveTutorialView
{
    public VirtualLiveTutorialView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private int GetStartPageIndex(MasterTopic topic)
    {
        if (x10 == 0) goto B10;
        if (x1 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B4:
        // cmp w9, w11
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B4;
        goto B8;

    B7:
        // cmp w8, #0
        if (ArmCondition.GT) goto B10;

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private UniTask PlayPages(CancellationToken token, int startIndex = 0)
    {
        // Async MoveNext: 1308 bytes, 82 blocks, 33 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x2
        // Async call: DG.Tweening.TweenCallback..ctor x1
        // Async call: DG.Tweening.TweenSettingsExtensions.OnComplete<object> x1
        // Async call: Sekai.Core.VirtualLive.Tutorial.VirtualLiveTutorialPageView.PlayPage x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Generated implementations: 3, 1356 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayTutorial(CancellationToken token)
    {
        // Async MoveNext: 1324 bytes, 80 blocks, 33 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Core.VirtualLive.Tutorial.VirtualLiveTutorialView.GetStartPageIndex x1
        // Async call: Sekai.Core.VirtualLive.Tutorial.VirtualLiveTutorialView.PlayPages x1
        // Async call: Sekai.UserDataManager.ExecuteTopicAPIOfAllUnreadVirtualLiveTutorial x1
        // Async call: Sekai.UserDataManager.GetUnreadVirtualLiveTutorialTopic x1
        // Async call: Sekai.UserInformationUtility.UpdateLoginStatus x1
        // Generated implementations: 2, 1336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup()
    {
        if (x0 == 0) goto B10;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B6;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
