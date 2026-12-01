// Sekai.BookMarkUtility
namespace Sekai;

class BookMarkUtility
{
    public static void CreateBookMark(string text, int storyEpisodeId, int talkId, BookMarkService service, MonoBehaviour executor, Action<UserStoryEpisodeBookmark> onPlayBookMark, Action<APICore<PostStoryEpisodeBookmarkRequest, PostStoryEpisodeBookmarkResponse>> finished, Action onCancel)
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<BookMarkUtility.<>c__DisplayClass4_0>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B8;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.BookMarkService.ExecuteGetBookMark);

    B7:
        TailCall(Sekai.BookMarkUtility.ShowCreateBookMarkDialog);

    B8:
        UnresolvedCall();
    }

    private static void DeleteBookMark(UserStoryEpisodeBookmark userStoryEpisodeBookmark, BookMarkService bookMarkService, Action<UserStoryEpisodeBookmark> onPlayBookMark, Action onCancel)
    {
        // Generated implementations: 3, 464 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<BookMarkUtility.<>c__DisplayClass10_0>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.DeleteBookMarkDialog.Setup);

    B9:
        UnresolvedCall();
    }

    public static void DeleteThumbnailCache(string imagePath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = UnityEngine.Application.temporaryCachePath;
        System.String.Concat(/* … */);
        System.String.Concat(/* … */);
        System.IO.File.Exists(/* … */);
        if (w0 == 0) goto B8;
        TailCall(System.IO.File.Delete);

    B8:
        return;
    }

    public static IEnumerator GetCacheOrDownloadThumbnailTexture(string imagePath, Action<Texture2D> callback)
    {
        // Generated implementations: 7, 2748 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<BookMarkUtility.<GetCacheOrDownloadThumbnailTexture>d__12>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private static void OnCreateBookMark(int storyEpisodeId, int talkId, string name, BookmarkNameEditStatusType type, BookMarkService service, MonoBehaviour executor, Action<APICore<PostStoryEpisodeBookmarkRequest, PostStoryEpisodeBookmarkResponse>> finished)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<BookMarkUtility.<>c__DisplayClass6_0>(/* … */);
        if (x26 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<BookMarkUtility.<ScreenShotAsync>d__11>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B7:
        UnresolvedCall();
    }

    private static void OnRenameBookMark(int storyEpisodeId, int talkId, string name, BookmarkNameEditStatusType type, BookMarkService bookMarkService, Action<UserStoryEpisodeBookmark> onPlayBookMark, Action onCancelBookMarkList)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<BookMarkUtility.<>c__DisplayClass9_0>(/* … */);
        if (x26 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B5;
        TailCall(Sekai.BookMarkService.ExecuteRenameBookMark);

    B5:
        UnresolvedCall();
    }

    private static void RenameBookMark(UserStoryEpisodeBookmark userStoryEpisodeBookmark, BookMarkService bookMarkService, Action<UserStoryEpisodeBookmark> onPlayBookMark, Action onCancelBookMarkList)
    {
        // Generated implementations: 2, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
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

    B10:
        UnresolvedCall();
        CallConstructor<BookMarkUtility.<>c__DisplayClass8_0>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B9;
        TailCall(Sekai.BookMarkRenameDialog.Setup);

    B9:
        UnresolvedCall();
    }

    public static IEnumerator ScreenShotAsync(Action<string> onFinish)
    {
        // Generated implementations: 6, 1100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<BookMarkUtility.<ScreenShotAsync>d__11>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public static UniTask ShowBookMarkListDialog(BookMarkService bookMarkService, Action<UserStoryEpisodeBookmark> onPlayBookMark, Action onCancel, Nullable<int> selectTalkId)
    {
        // Async MoveNext: 2012 bytes, 103 blocks, 38 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.BookMarkListDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 6, 2124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void ShowCreateBookMarkDialog(string text, int storyEpisodeId, int talkId, BookMarkService service, MonoBehaviour executor, Action<UserStoryEpisodeBookmark> onPlayBookMark, Action<APICore<PostStoryEpisodeBookmarkRequest, PostStoryEpisodeBookmarkResponse>> finished, Action onCancel)
    {
        // Generated implementations: 4, 312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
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

    B10:
        UnresolvedCall();
        CallConstructor<BookMarkUtility.<>c__DisplayClass5_0>(/* … */);
        if (x19 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B9;
        BookMarkService.HasLimitCreatedNum(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Sekai.BookMarkSettingDialog.Setup);

    B9:
        UnresolvedCall();
    }

    public static string get_CacheDirectoryPath()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.temporaryCachePath;
        TailCall(System.String.Concat);
    }

}
