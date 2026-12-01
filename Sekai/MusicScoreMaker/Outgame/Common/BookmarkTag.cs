// Sekai.MusicScoreMaker.Outgame.Common.BookmarkTag
namespace Sekai.MusicScoreMaker.Outgame.Common;

class BookmarkTag
{
    public BookmarkTag()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplyBookmarkState(bool isBookmarked)
    {
        if (x0 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        // cmp w19, #0
        TailCall(Sekai.MusicScoreMaker.Outgame.Common.BookmarkTag.PlayAnimation);

    B4:
        UnresolvedCall();
    }

    public void ApplyStatus(BookmarkTag.BookmarkStatus status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #2
        TailCall(Sekai.MusicScoreMaker.Outgame.Common.BookmarkTag.PlayAnimation);
    }

    public void Initialize(bool isBookmarked)
    {
        // cmp w1, #0
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.MusicScoreMaker.Outgame.Common.BookmarkTag.RestoreAnimatorState);

    B5:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        TailCall(Sekai.MusicScoreMaker.Outgame.Common.BookmarkTag.RestoreAnimatorState);
    }

    public void PlayActivatingAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.Outgame.Common.BookmarkTag.PlayAnimation);
    }

    private void PlayAnimation(string stateName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Animator.Play);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void PlayCancelAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.Outgame.Common.BookmarkTag.PlayAnimation);
    }

    private void RestoreAnimatorState()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        if (w8 == 0) goto B10;
        if (x0 == 0) goto B11;
        // cmp w8, #2
        UnityEngine.Animator.Play(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Animator.Update);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void UpdateBookmarkState(bool isBookmarked)
    {
        // cmp w1, #0
        if (w8 == 0) goto B12;
        // cmp w8, w21
        if (ArmCondition.EQ) goto B9;
        if (w1 == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B8;

    B12:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.MusicScoreMaker.Outgame.Common.BookmarkTag.RestoreAnimatorState);

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B14:
        UnresolvedCall();

    B8:
        MusicScoreMaker.Outgame.Common.BookmarkTag.PlayAnimation(/* … */);

    B9:
        return;

    B15:
        UnresolvedCall();
    }

    public BookmarkTag.BookmarkStatus get_CurrentStatus()
    {
        return Result();
    }

    private void set_CurrentStatus(BookmarkTag.BookmarkStatus value)
    {
        return;
    }

}
