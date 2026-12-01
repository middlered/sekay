// Sekai.BookMarkListDialog
namespace Sekai;

class BookMarkListDialog
{
    public BookMarkListDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void SetSelectItem(int index)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B5:
        UnresolvedCall();
    }

    public void Setup(UserStoryEpisodeBookmark[] userStoryEpisodeBookmarkList, StoryType storyType, Action<UserStoryEpisodeBookmark> onDeleteBookMark, Action<UserStoryEpisodeBookmark> onRenameBookMark, Action<UserStoryEpisodeBookmark> onPlayBookMark, Nullable<int> selectTalkId)
    {
        // Generated implementations: 6, 1128 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);

    B15:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        goto B19;

    B17:
        if (x8 == 0) goto B24;

    B19:
        if (x0 == 0) goto B24;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B24;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B24;
        FixedSizeReuseScroller.Refresh(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B24:
        UnresolvedCall();
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

}
