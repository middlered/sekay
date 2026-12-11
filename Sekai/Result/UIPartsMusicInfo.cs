// Sekai.Result.UIPartsMusicInfo
namespace Sekai.Result;

class UIPartsMusicInfo
{
    public UIPartsMusicInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void DisableLevelTextWrap()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        TMPro.TMP_Text.set_enableWordWrapping(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        TailCall(TMPro.TMP_Text.set_enableWordWrapping);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(UIPartsMusicInfo.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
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

    B37:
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
        if ((w8 & (1UL << 0)) == 0) goto B41;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w9 != 0) goto B43;
        goto B42;

    B41:
        MasterMusicAllModel.GetPlayLevelByDifficulty(/* … */);
        if (w9 != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        MusicUtility.FormatPlayLevel(/* … */);
        if (x0 == 0) goto B27;
        // cmp w20, #6
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        // cmp w20, #6
        UI.CustomTextMesh.set_FontSize(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B27;
        CallIndirect(x9);
        Result.UIPartsMusicInfo.DisableLevelTextWrap(/* … */);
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
