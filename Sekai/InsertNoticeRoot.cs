// Sekai.InsertNoticeRoot
namespace Sekai;

class InsertNoticeRoot
{
    public InsertNoticeRoot()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask MoveAnime(Vector3 from, Vector3 to)
    {
        // Async MoveNext: 1112 bytes, 66 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: DG.Tweening.ShortcutExtensions.DOMove x1
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.Transform.set_position x1
        // Generated implementations: 2, 1124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayInAnime()
    {
        // Async MoveNext: 1296 bytes, 82 blocks, 35 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.InsertNoticeRoot.RefreshHorizontalTweener x1
        // Generated implementations: 2, 1308 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayOutAnime()
    {
        // Async MoveNext: 1296 bytes, 82 blocks, 35 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.InsertNoticeRoot.RefreshHorizontalTweener x1
        // Generated implementations: 2, 1308 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Refresh()
    {
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.InsertNoticeRoot.ResetTween);

    B11:
        UnresolvedCall();
    }

    private void RefreshHorizontalTweener(ref TweenPosition tweener)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x22 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x8 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    public void ResetTween()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        // cmp x9, x8
        if (ArmCondition.NE) goto B14;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x8 == 0) goto B14;
        if (x19 == 0) goto B14;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        TailJumpIndirect(x2);

    B14:
        UnresolvedCall();
    }

    public AchivedMissionNoticeCell get_AchivedMissionNotice()
    {
        return Result();
    }

    public FriendInviteNoticeCell get_FriendInviteNotice()
    {
        return Result();
    }

    public FriendRequestNoticeCell get_FriendRequestNotice()
    {
        return Result();
    }

    public InsertNoticeRoot.AnimeState get_LatestAnimeState()
    {
        return Result();
    }

    public LiveBonusNoticeCell get_LiveBonusNoticeCell()
    {
        return Result();
    }

    public OtherNoticeCountCell get_OtherNoticeCountCell()
    {
        return Result();
    }

    private void set_LatestAnimeState(InsertNoticeRoot.AnimeState value)
    {
        return;
    }

}
