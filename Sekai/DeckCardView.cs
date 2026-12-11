// Sekai.DeckCardView
namespace Sekai;

class DeckCardView
{
    public DeckCardView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private CardMemorialMoviePlayerData CreateMoviePlayerData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        _ = CardViewDataBase.IsMemorialized;
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B12;
        _ = CardViewDataBase.ShouldPlayMemorialAnimation;
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B12;
        if ((w9 & (1UL << 0)) == 0) goto B10;

    B9:
        return Result();

    B10:
        UnresolvedCall();
        CallConstructor<CardMemorialMovieDataCreator>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Sekai.CardMemorialMovieDataCreator.Create);

    B12:
        UnresolvedCall();
    }

    public void DeactivateInternalMoviePlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B4:
        if (x0 == 0) goto B10;

    B5:
        TailCall(Sekai.CardMemorialImageCoverMoviePlayer.Detach);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B7:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B5;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void DetachMoviePlayer()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CardMemorialImageCoverMoviePlayer.Detach);

    B2:
        return;
    }

    private void OnClickCostumeSelect(MasterGameCharacter masterGameCharacter, CostumePartType partType, bool isMVOnlyDeck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerLiveCostumeSelect.BootData>(/* … */);
        if (x23 == 0) goto B19;
        if (x19 == 0) goto B19;
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (w20 == 0) goto B8;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        MVOnlyDeckCacheData.GetMVOnlyDeckFixCostumeUnitType(/* … */);
        goto B13;

    B8:
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CostumeUtility.GetWearingCostumeFromCard(/* … */);
        if (x0 == 0) goto B19;
        _ = UserCharacterCostume3D.UnitType;

    B13:
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B19:
        UnresolvedCall();
    }

    public UniTask PlayMemorialAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 1284 bytes, 82 blocks, 35 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.PlayAsync x1
        // Async call: Sekai.CriMoviePlayer.Activate x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1296 bytes total.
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

    public void PlayMemorialMovie(CardMemorialImageCoverMoviePlayer coverPlayer, CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B5;
        if (x19 == 0) goto B6;
        TailCall(Sekai.CardMemorialImageCoverMoviePlayer.Play);

    B5:
        return;

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    public void RestoreCoverImage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

    public void SetActive(bool isActive)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 != 0) goto B8;

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;

    B8:
        TailCall(UnityEngine.GameObject.SetActive);
    }

    public void SetActiveAttribute(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveAttribute);

    B5:
        UnresolvedCall();
    }

    public void SetActiveCostume(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveCostume);

    B5:
        UnresolvedCall();
    }

    public void SetActiveFrame(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B8:
        if (x0 == 0) goto B10;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveFrame);

    B10:
        UnresolvedCall();
    }

    public void SetActiveFrameMask(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetActiveLv(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveParamText);

    B5:
        UnresolvedCall();
    }

    public void SetActiveMasterLv(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveMasterLv);

    B5:
        UnresolvedCall();
    }

    public void SetActiveRarity(bool active)
    {
        if (x0 == 0) goto B7;
        UIPartsCardInfoView.SetActiveRarity(/* … */);
        if (w20 == 0) goto B6;
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.UIPartsCardInfoView.RefreshRarity);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetActiveSelectFrame(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveFrame);

    B5:
        UnresolvedCall();
    }

    public void SetDisplayThumbnailType(bool isCostume)
    {
        if (x0 == 0) goto B5;
        UIPartsCardInfoView.SetActiveParamText(/* … */);
        if (x0 == 0) goto B5;
        UIPartsCardInfoView.SetActiveMasterLv(/* … */);
        if (x0 == 0) goto B5;
        CardViewDataBase.ExistsCard(/* … */);
        if (x8 == 0) goto B5;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveCostume);

    B5:
        UnresolvedCall();
    }

    private void SetMemorialEffect(bool isActive)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w19 == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B10;
        if (x22 != 0) goto B11;
        goto B12;

    B10:
        UnresolvedCall();
        if (x22 == 0) goto B12;

    B11:
        // cmp x8, x1
        if (ArmCondition.NE) goto B16;

    B12:
        UI.CustomUIParticle.SetCullingRectInChildren(/* … */);

    B13:
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public override void Setup(CardDeckCutOutViewDataBase data, Action<CardDeckCutOutViewDataBase> onClick, Action<CardDeckCutOutViewDataBase> onLongPress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        DeckCardViewBase.SetView(/* … */);
        DeckCardView.SetupCardMemorialImageCoverMoviePlayer(/* … */);
        DeckCardView.CreateMoviePlayerData(/* … */);
        UnresolvedCall();
        DeckCardView.SetMemorialEffect(/* … */);
        if (x0 == 0) goto B25;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B24;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B16;
        DeckCardView.SetupCardImage(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.Refresh(/* … */);
        DeckCardView.UpdateLvDisplay(/* … */);
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.SetActiveRarity(/* … */);
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B25;
        if (x0 == 0) goto B25;
        UIPartsCardInfoView.RefreshRarity(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        if (w21 == 0) goto B41;
        if (x8 == 0) goto B25;
        CardMemorialUtility.ShouldPlayMemorialAnimation(/* … */);
        goto B42;

    B16:
        UnresolvedCall();
        if (x8 == 0) goto B25;
        UnresolvedCall();
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B20:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);

    B24:
        return;

    B41:

    B42:
        TailCall(Sekai.DeckCardView.SetMemorialEffect);

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool SetupCardImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMemberCutOutName(/* … */);
        if (x20 == 0) goto B20;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B23;
        if ((w9 & (1UL << 0)) == 0) goto B26;

    B23:
        // cmp w8, #0
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        AssetBundleNames.GetMemberCutoutFileName(/* … */);
        AssetBundleLoader.LoadResourceMultipleSprite(/* … */);
        if (x21 == 0) goto B20;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 == 0) goto B20;
        return Result();

    B32:
        return Result();

    B26:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        AssetBundleNames.GetMemberCutoutFileName(/* … */);
        AssetBundleLoader.LoadResourceMultipleSprite(/* … */);
        if (x21 == 0) goto B20;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        TailCall(System.String.op_Equality);

    B20:
        UnresolvedCall();
    }

    private void SetupCardMemorialImageCoverMoviePlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 != 0) goto B11;
        UnresolvedCall();
        CallConstructor<CardMemorialImageCoverMoviePlayer>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B5:
        if (x0 == 0) goto B12;
        CardMemorialImageCoverMoviePlayer.SetMoviePlayer(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.rect;
        if (x19 == 0) goto B12;
        TailCall(Sekai.CardMemorialImageCoverMoviePlayer.SetMovieSize);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void SetupCostumeInfo(bool isMVOnlyDeck)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        UnresolvedCall();
        CallConstructor<DeckCostumeCell.CellData>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x22 == 0) goto B14;
        if (x9 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, w10
        if (ArmCondition.HS) goto B15;

    B18:
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        TailCall(Sekai.UIPartsCardInfoView.SetThumbnails);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private bool ShouldPlayMemorialMovie()
    {
        if (x0 == 0) goto B6;
        _ = CardViewDataBase.IsMemorialized;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        _ = CardViewDataBase.ShouldPlayMemorialAnimation;
        if (w0 == 0) goto B6;
        if (x8 == 0) goto B7;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool ShouldShowMemorialEffect(bool isAfterTrainingIllust)
    {
        if (w1 == 0) goto B3;
        if (x8 == 0) goto B4;
        TailCall(Sekai.CardMemorialUtility.ShouldPlayMemorialAnimation);

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public UniTask StopMovieAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CardMemorialImageCoverMoviePlayer.StopAsync(/* … */);
        return Result();

    B4:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B6:
        if (w8 == 0) goto B15;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        if (w8 == 0) goto B17;
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B17:
        UnresolvedCall();
        return Result();
    }

    public void UpdateLvDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B13;
        System.Text.StringBuilder.Append(/* … */);
        // cmp w21, #9
        if (ArmCondition.GT) goto B9;
        System.Text.StringBuilder.Append(/* … */);

    B9:
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x21 == 0) goto B13;
        UIPartsCardInfoView.RefreshParamText(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.UIPartsCardInfoView.SetActiveParamText);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public CustomImage get_CardImage()
    {
        return Result();
    }

    public GameObject get_DeckObject()
    {
        return Result();
    }

    public bool get_IgnoreUserCardOnInitializeImage()
    {
        return Result();
    }

    public CardMemorialMoviePlayerData get_MoviePlayerData()
    {
        return Result();
    }

    public string get_MoviePlayerKey()
    {
        if (x8 == 0) goto B2;
        System.Int32.ToString(/* … */);
        return Result();

    B2:
        return Result();
    }

    public RectTransform get_MoviePlayerParent()
    {
        return Result();
    }

    public bool get_NeedsMoviePlayback()
    {
        // cmp x8, #0
        return Result();
    }

    public void set_IgnoreUserCardOnInitializeImage(bool value)
    {
        return;
    }

    private void set_MoviePlayerData(CardMemorialMoviePlayerData value)
    {
        TailCall(Unresolved);
    }

}
