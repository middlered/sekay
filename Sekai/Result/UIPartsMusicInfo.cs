// Sekai.Result.UIPartsMusicInfo
namespace Sekai.Result;

class UIPartsMusicInfo
{
    public UIPartsMusicInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(UIPartsMusicInfo.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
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

    B29:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B27;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicUtility.GetJacketResourceInfo(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetMusicJacketThumbnailName(/* … */);
        if (x24 == 0) goto B27;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x22 == 0) goto B27;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B27;
        UIPartsMusicDifficulty.Setup(/* … */);
        if (x21 == 0) goto B27;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B27;
        _ = MasterMusicModel.Title;
        if (x22 == 0) goto B27;
        CallIndirect(x9);
        if (x0 == 0) goto B27;
        UIPartsMusicDifficultyLabel.Setup(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B27;
        UI.CustomImage.SetActive(/* … */);
        ResultUtility.GetScoreRankImageName(/* … */);
        if (x22 == 0) goto B27;
        AtlasImage.set_SpriteName(/* … */);
        ResultUtility.GetScoreRankColor(/* … */);
        if (x22 == 0) goto B27;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B35;
        System.Nullable<__Il2CppFullySharedGenericStructType>.ToString(/* … */);
        goto B36;

    B35:
        MasterMusicAllModel.GetPlayLevelByDifficulty(/* … */);
        System.Int32.ToString(/* … */);

    B36:
        if (x0 == 0) goto B27;
        // cmp w20, #6
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        // cmp w20, #6
        UI.CustomTextMesh.set_FontSize(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B27;
        CallIndirect(x9);
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B27;
        _ = MasterMusicModel.IsFullLength;
        if (x19 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

}
