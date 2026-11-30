// Sekai.Result.EventResult
namespace Sekai.Result;

class EventResult
{
    public EventResult()
    {
        TailCall(Sekai.Result.ResultScreenBase..ctor);
    }

    private Texture LoadCharacterTexture(EventResult.Data data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        EventUtility.GetResultCharacterAssetNames(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
    }

    public UniTask PlayStartAnimation(CancellationToken token)
    {
        // Async MoveNext: 1112 bytes, 63 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Result.ResultScreenBase.SetActive x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Generated implementations: 2, 1124 bytes total.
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

    public void SetData(EventResult.Data data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Result.EventResult.LoadCharacterTexture(/* … */);
        if (x21 == 0) goto B18;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetEventLogoBundleName(/* … */);
        if (x21 == 0) goto B18;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B18;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B18;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B14:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        if (x21 == 0) goto B18;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        Result.EventResult.SetupRewardPanel(/* … */);
        Result.EventResult.SetupScoreBonusView(/* … */);
        Result.EventResult.SetupNextStoryTexts(/* … */);
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupNextStoryTexts(EventResult.Data data)
    {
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterEventStoryFromEventId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        // cmp w8, #0
        // ccmp x21, #0, #4, eq
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        EventUtility.GetNextEpisodeTextFrom(/* … */);
        if (w8 == 0) goto B25;
        if (x20 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B31;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B16:
        if (w8 == 0) goto B32;
        UnresolvedCall();
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B31;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B21:
        if (w8 == 0) goto B32;
        UnresolvedCall();
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B31;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 != 0) goto B29;
        goto B31;

    B25:
        if (x20 == 0) goto B31;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B31;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B31;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B31;

    B29:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupRewardPanel(EventResult.Data data)
    {
        // Generated implementations: 1, 332 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if (w8 == 0) goto B13;
        if (x8 == 0) goto B25;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B13:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        Result.EventResultRewardPanelViewBase.SetupInternal(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        WorldBloomChapterUtility.CollectWorldBloomMaster(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        Result.WorldBloomEventResultRewardPanelView.Setup(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    private void SetupScoreBonusView(EventResult.Data data)
    {
        // Generated implementations: 1, 332 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (w8 == 0) goto B20;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        WorldBloomChapterUtility.CollectWorldBloomMaster(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        EventLiveResult.WorldBloomEventResultScoreBonus.Setup(/* … */);

    B19:
        return;

    B20:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B26;
        if (x0 == 0) goto B26;
        TailCall(Sekai.EventLiveResult.EventResultScoreBonus.Setup);

    B26:
        UnresolvedCall();
    }

    public bool get_IsMaxPointBeforeLive()
    {
        return Result();
    }

}
