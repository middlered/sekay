// Sekai.RankLive.PlayerInfoView
namespace Sekai.RankLive;

class PlayerInfoView
{
    public PlayerInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Refresh(RankLivePlayerInfoPayload playerInfo)
    {
        if (x0 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w21, #0x3e7
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        // cmp w21, #1
        UnityEngine.GameObject.SetActive(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        RankLive.PlayerInfoView.SetUpThumbnail(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void SetUpThumbnail(int cardId, bool isSpecialTraining)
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
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        AssetBundleNames.GetCardAssetBundleName(/* … */);
        if (x21 == 0) goto B21;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x20 == 0) goto B21;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    public float get_Alpha()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.get_alpha);

    B5:
        UnresolvedCall();
    }

    public void set_Alpha(float value)
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

}
