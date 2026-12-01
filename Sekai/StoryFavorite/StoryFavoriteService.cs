// Sekai.StoryFavorite.StoryFavoriteService
namespace Sekai.StoryFavorite;

class StoryFavoriteService
{
    public StoryFavoriteService()
    {
        TailCall(System.Object..ctor);
    }

    public UniTask DeleteMyStoryFavoriteCommentAsync(StoryType storyType, int storyId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask DeleteShareStoryFavoriteAsync(int shareNo)
    {
        // Async MoveNext: 1528 bytes, 81 blocks, 30 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource..ctor x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource.get_Task x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.StoryFavorite.DeleteShareStoryFavoriteAPI..ctor x1
        // Async call: Sekai.StoryFavorite.DeleteShareStoryFavoriteRequest..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1608 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool GetDisplayStoryFavoriteCommentSettingData()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public UniTask<FriendStoryFavoriteComment[]> GetFriendStoryFavoriteCommentsAsync(StoryType storyType, int storyId)
    {
        // Async MoveNext: 1788 bytes, 88 blocks, 41 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>.get_Task x2
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.StoryFavorite.GetFriendStoryFavoriteCommentsAPI..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 2112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<FriendStoryFavoriteStatus[]> GetFriendStoryFavoriteStatusesAsync(StoryType storyType)
    {
        // Async MoveNext: 1784 bytes, 88 blocks, 41 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>.get_Task x2
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.StoryFavorite.GetFriendStoryFavoriteStatusesAPI..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 2108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<UserStoryComment[]> GetMyStoryFavoriteCommentsAsync()
    {
        // Async MoveNext: 1776 bytes, 88 blocks, 41 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>.get_Task x2
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.StoryFavorite.GetStoryFavoriteCommentAPI..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 2136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PostMyStoryFavoriteCommentsAsync(StoryType storyType, int storyId, string comment, bool isSpoiler)
    {
        // Async MoveNext: 1696 bytes, 86 blocks, 31 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource..ctor x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource.get_Task x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.StoryFavorite.PostMyStoryFavoriteCommentAPI..ctor x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Object..ctor x2
        // Async call: System.String.IsNullOrWhiteSpace x1
        // Generated implementations: 3, 1776 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PostShareStoryFavoriteAsync(int shareNo, string storyType, int storyId)
    {
        // Async MoveNext: 1556 bytes, 82 blocks, 30 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource..ctor x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource.get_Task x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.StoryFavorite.PostShareStoryFavoriteAPI..ctor x1
        // Async call: Sekai.StoryFavorite.PostShareStoryFavoriteRequest..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1636 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PostStoryFavoriteCommunityReportAsync(long reportedUserId, string storyType, int storyId, CommunityReportUtility.CommunityReportType[] communityReportTypeList)
    {
        // Async MoveNext: 1200 bytes, 64 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource..ctor x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource.get_Task x1
        // Async call: Sekai.CommunityReportUtility.ExecuteStoryFavoriteCommunityReport x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PutMyStoryFavoriteCommentsAsync(StoryType storyType, int storyId, string comment, bool isSpoiler)
    {
        // Async MoveNext: 1624 bytes, 82 blocks, 30 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource..ctor x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource.get_Task x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.StoryFavorite.PutMyStoryFavoriteCommentAPI..ctor x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 3, 1704 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
