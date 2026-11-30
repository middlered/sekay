// Sekai.MultiLiveMusicShuffleListCell
namespace Sekai;

class MultiLiveMusicShuffleListCell
{
    public MultiLiveMusicShuffleListCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void ChangeHighlightDisplay(bool isSelect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B31;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);

    B6:
        if (x0 == 0) goto B31;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);

    B10:
        if (x0 == 0) goto B31;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B31;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B31;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B31;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        CallIndirect(x9);

    B21:
        if (x0 == 0) goto B31;
        _ = UnityEngine.UI.Graphic.rectTransform;
        DG.Tweening.ShortcutExtensions46.DOSizeDelta(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (x0 == 0) goto B31;
        _ = TMPro.TMP_Text.rectTransform;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 == 0) goto B31;
        UI.UIPartsMarquee.set_EnableMarquee(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B28;
        return;

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B31;
        TailCall(UnityEngine.ParticleSystem.Play);

    B31:
        UnresolvedCall();
    }

    public void ChangeNotHighlightedDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);

    B6:
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);

    B10:
        if (x0 == 0) goto B20;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B20;
        UITextUtility.UpdateFittingShowAreaText(/* … */);

    B17:
        if (x0 == 0) goto B20;
        _ = UnityEngine.UI.Graphic.rectTransform;
        DG.Tweening.ShortcutExtensions46.DOSizeDelta(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (x0 == 0) goto B20;
        TailCall(Sekai.UI.UIPartsMarquee.set_EnableMarquee);

    B20:
        UnresolvedCall();
    }

    public void CheckSelectedMusic()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (w9 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.ParticleSystem.Play);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Initialize()
    {
        TailCall(Sekai.MultiLiveMusicShuffleListCell.ChangeNotHighlightedDisplay);
    }

    private void OnEnable()
    {
        if (x0 == 0) goto B3;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B3:
        UnresolvedCall();
    }

    public void SetSelectingReferenceTween(TweenBase reference)
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void Setup(MultiLiveMusicShuffleListCell.ViewData data)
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
        UnresolvedCall();
        if (x20 == 0) goto B82;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        ColorUtility.GetMultiLiveThumbnailPlayerColor(/* … */);
        if (x22 == 0) goto B82;
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if (x0 == 0) goto B82;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B82;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w22 == 0) goto B19;
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B82;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B82;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B82;
        TailCall(UnityEngine.GameObject.SetActive);

    B19:
        if (x0 == 0) goto B82;
        CallIndirect(x9);
        if (x0 == 0) goto B82;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x23 == 0) goto B82;
        if (x8 == 0) goto B82;
        // cmp w8, #0
        System.String.Format(/* … */);
        if (x22 == 0) goto B82;
        UI.UITextureLoader.Load(/* … */);
        // cmp w23, #0
        // ccmp w24, #0, #4, eq
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B82;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B82;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B82;
        // cmp w24, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (w24 == 0) goto B52;
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w22 == 0) goto B54;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B82;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x22 == 0) goto B82;
        UnresolvedCall();
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B68;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B82;
        _ = MasterMusicModel.Title;
        if (x20 == 0) goto B82;
        CallIndirect(x9);
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B82;
        _ = MasterMusicModel.Title;
        if (x20 == 0) goto B82;
        CallIndirect(x9);
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B82;
        UITextUtility.UpdateFittingShowAreaText(/* … */);

    B44:
        if (w8 == 0) goto B75;

    B45:
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        AssetBundleNames.GetMusicJacketThumbnailName(/* … */);
        if (w8 == 0) goto B76;
        if (w8 == 0) goto B77;

    B49:
        if (w8 == 0) goto B78;

    B50:
        if (x21 != 0) goto B79;
        goto B82;

    B52:
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.SetActive(/* … */);

    B54:
        if (w23 == 0) goto B81;
        if (w8 == 0) goto B60;
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        WordingManager.Get(/* … */);
        if (x21 != 0) goto B61;
        goto B82;

    B60:
        if (x21 == 0) goto B82;

    B61:
        CallIndirect(x9);
        if (w8 == 0) goto B66;
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        WordingManager.Get(/* … */);
        if (x19 != 0) goto B67;
        goto B82;

    B66:
        if (x19 == 0) goto B82;

    B67:
        CallIndirect(x9);
        goto B81;

    B68:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B82;
        if (x0 == 0) goto B71;
        UnresolvedCall();
        if (x0 == 0) goto B84;

    B71:
        if (w8 == 0) goto B83;
        UnresolvedCall();
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B45;

    B75:
        UnresolvedCall();
        goto B45;

    B76:
        UnresolvedCall();
        if (w8 != 0) goto B49;

    B77:
        UnresolvedCall();
        if (w8 != 0) goto B50;

    B78:
        UnresolvedCall();
        if (x21 == 0) goto B82;

    B79:
        CallIndirect(x9);
        if (x0 == 0) goto B82;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);

    B81:
        return;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();

    B84:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateTitleFittingShowArea()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B4;
        TailCall(Sekai.UITextUtility.UpdateFittingShowAreaText);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public float get_HighlightSizeX()
    {
        return Result();
    }

    public float get_HighlightSizeY()
    {
        return Result();
    }

    public bool get_VisibleUnderLine()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public void set_VisibleUnderLine(bool value)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

}
