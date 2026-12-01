// Sekai.StorySelectInfoView
namespace Sekai;

class StorySelectInfoView
{
    public StorySelectInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.StoryFavorite.StoryFavoriteCommentStatisticsView.Initialize);

    B5:
        UnresolvedCall();
    }

    public void SetupCommentStatisticsView(IMasterStory masterStory, FriendStoryFavoriteStatus friendStoryFavoriteStatus)
    {
        // Generated implementations: 2, 452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<StoryFavorite.StoryFavoriteService>(/* … */);
        if (x22 == 0) goto B20;
        StoryFavorite.StoryFavoriteService.GetDisplayStoryFavoriteCommentSettingData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x8 == 0) goto B20;
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        StoryFavorite.StoryFavoriteCommentStatisticsView.SetFavoriteUserInformationText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B20;
        StoryFavorite.StoryFavoriteCommentStatisticsView.SetOnClickOpenCommentDialogButton(/* … */);
        if (x8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B20;
        goto B24;

    B15:
        if (x0 == 0) goto B20;
        TailCall(Sekai.StoryFavorite.StoryFavoriteCommentStatisticsView.Hide);

    B17:
        if (x0 == 0) goto B20;

    B24:
        StoryFavorite.StoryFavoriteCommentStatisticsView.SetActiveOpenCommentDialogButton(/* … */);
        if (x0 == 0) goto B20;
        StoryFavorite.StoryFavoriteCommentStatisticsView.Show(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public StoryFavoriteCommentStatisticsView get_CommentStatisticsView()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 2.
}
