// Sekai.SideStoryEpisodeSelectContentView
namespace Sekai;

class SideStoryEpisodeSelectContentView
{
    public SideStoryEpisodeSelectContentView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void SetBasePanel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B13;
        ScreenManager.WorldToScreenPoint(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B13;
        ScreenManager.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectTransform.rect;
        if (x19 == 0) goto B13;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B13:
        UnresolvedCall();
    }

    private void SetCharacterImage(int gameCharacterId)
    {
        // Generated implementations: 3, 372 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetCharacterTrimAssetBundlelName(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B11;
        UI.UITextureLoader.LoadSync(/* … */);
        AssetBundleNames.GetCharacterLabelVerticalAssetBundlelName(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B11;
        UI.UITextureLoader.LoadSync(/* … */);
        AssetBundleNames.GetCharacterNameAlphabetAssetBundleName(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B11;
        UI.UITextureLoader.LoadSync(/* … */);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        ColorUtility.GetCharacterColor(/* … */);
        if (x19 == 0) goto B11;
        CallIndirect(x9);
        return;

    B11:
        UnresolvedCall();
    }

    public void Setup(int gameCharacterId)
    {
        SideStoryEpisodeSelectContentView.SetCharacterImage(/* … */);
        TailCall(Sekai.SideStoryEpisodeSelectContentView.SetBasePanel);
    }

}
