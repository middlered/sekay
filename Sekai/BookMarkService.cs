// Sekai.BookMarkService
namespace Sekai;

class BookMarkService
{
    public BookMarkService(StoryType storyType, int storyId)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        // cmp w21, #5
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool CreatedBookMark(int talkId, int storyEpisodeId)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public void ExecuteCreateBookMark(int storyEpisodeId, int talkId, string name, string thumbnail, BookmarkNameEditStatusType type, Action<APICore<PostStoryEpisodeBookmarkRequest, PostStoryEpisodeBookmarkResponse>> onFinish)
    {
        // Generated implementations: 1, 356 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x23 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PostStoryEpisodeBookmarkRequest>(/* … */);
        if (x26 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<PostStoryEpisodeBookmarkAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void ExecuteDeleteBookMark(int storyEpisodeId, int talkId, Action<APICore<EmptyRequest, StoryEpisodeBookmarkResponse>> onFinish)
    {
        // Generated implementations: 1, 240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<DeleteStoryEpisodeBookmarkAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void ExecuteGetBookMark(Action<APIState> onFinish, bool showsErrorDialog = false)
    {
        // Generated implementations: 1, 232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<GetStoryEpisodeBookmarkAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        // cmp w19, #0
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public UniTask ExecuteGetBookMarkAsync()
    {
        // Async MoveNext: 1432 bytes, 72 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.GetStoryEpisodeBookmarkAPI..ctor x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1772 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ExecuteRenameBookMark(int storyEpisodeId, int talkId, string name, BookmarkNameEditStatusType type, Action<APICore<PatchStoryEpisodeBookmarkRequest, UserStoryEpisodeBookmark>> onFinish)
    {
        // Generated implementations: 1, 308 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PatchStoryEpisodeBookmarkRequest>(/* … */);
        if (x24 == 0) goto B6;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<PatchStoryEpisodeBookmarkAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public bool HasLimitCreatedNum()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (x8 == 0) goto B6;
        // cmp w8, #0x14
        return Result();

    B6:
        UnresolvedCall();
    }

    public UniTaskVoid PostBookMarkLinkClickLogAsync(int storyEpisodeId, int talkId)
    {
        // Async MoveNext: 1416 bytes, 76 blocks, 30 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.PostBookMarkLinkClickAPI..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1540 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public StoryType get_SelectStoryType()
    {
        return Result();
    }

    public UserStoryEpisodeBookmark[] get_UserStoryEpisodeBookmarkList()
    {
        return Result();
    }

}
