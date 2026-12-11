// Sekai.BookMarkListItem
namespace Sekai;

class BookMarkListItem
{
    public BookMarkListItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void SetEpisodeTitle(StoryType storyType, UserStoryEpisodeBookmark userStoryEpisodeBookmark)
    {
        // Generated implementations: 1, 48 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B26;
        UnresolvedCall();
        if (w20 == 0) goto B14;
        // cmp w20, #6
        if (ArmCondition.EQ) goto B29;
        // cmp w20, #4
        if (ArmCondition.NE) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B26;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B21;
        if (x21 == 0) goto B26;
        WorldBloomChapterUtility.GetChapterEpisodeTitle(/* … */);
        goto B37;

    B29:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterPairStoryEpisode(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterGameCharacterUnitGroup(/* … */);
        WorldBloomPairUtility.GetPairName(/* … */);
        goto B37;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterUnitStoryEpisode(/* … */);
        if (x0 == 0) goto B26;
        goto B38;

    B35:
        goto B38;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        System.String.Format(/* … */);

    B37:

    B38:
        if (x0 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

    private UniTask SetMarqueeWaitForReady()
    {
        // Async MoveNext: 1028 bytes, 61 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.UI.UIPartsMarquee.Init x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1076 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(UserStoryEpisodeBookmark userStoryEpisodeBookmark, StoryType storyType, bool showsSelectedFrame, Action onClick)
    {
        // Generated implementations: 2, 196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        BookMarkListItem.SetEpisodeTitle(/* … */);
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        BookMarkUtility.GetCacheOrDownloadThumbnailTexture(/* … */);
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

}
