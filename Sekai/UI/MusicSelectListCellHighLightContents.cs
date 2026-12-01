// Sekai.UI.MusicSelectListCellHighLightContents
namespace Sekai.UI;

class MusicSelectListCellHighLightContents
{
    public MusicSelectListCellHighLightContents()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override Vector2 GetCheckBoxOffSetMax()
    {
        return Result();
    }

    private float GetMarqueeTargetWidthOverwrite(RectTransform marqueeTarget)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void LoadJacket()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B11;
        // cmp x10, x8
        if (ArmCondition.EQ) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicUtility.GetJacketResourceInfo(/* … */);
        TailCall(Sekai.UI.MusicSelectListCellHighLightContents.LoadMusicJacket);

    B10:
        TailCall(Sekai.UI.MusicSelectListCellHighLightContents.LoadMusicJacket);

    B11:
        UnresolvedCall();
    }

    private void LoadMusicJacket(MasterMusicAllModel musicAllModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicUtility.GetJacketResourceInfo(/* … */);
        TailCall(Sekai.UI.MusicSelectListCellHighLightContents.LoadMusicJacket);
    }

    private void LoadMusicJacket(MysekaiMusicRecordModel data)
    {
        if (x1 == 0) goto B5;
        TailCall(Sekai.UI.MusicSelectListCellHighLightContents.LoadMusicJacket);

    B5:
        UnresolvedCall();
    }

    private void LoadMusicJacket(string assetBundleName, string fileName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B12;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x21 == 0) goto B10;

    B5:
        TailJumpIndirect(x7);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B10:
        UnresolvedCall();
    }

    private void OnClickLock()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MusicViewDataBase.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        goto B19;

    B10:
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Hide);

    B20:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        _ = MusicViewDataBase.MusicId;
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);

    B19:
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.UIPartsReleaseConditionsBalloon.Setup);

    B14:
        UnresolvedCall();
    }

    private void OnClickVocalLock()
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x20 == 0) goto B14;
        if (w9 == 0) goto B11;
        MusicUtility.TryGetRequiredAnotherVocalForMv(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B7:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = MusicViewDataBase.MusicId;
        _ = MusicSelect.AnotherVocalShopTransitionDescription;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.UIPartsReleaseConditionsBalloon.Setup);

    B11:
        UnresolvedCall();
        MusicUtility.TryGetRequiredAnotherVocalForMv(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B12:
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Hide);

    B14:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (x0 == 0) goto B11;
        _ = UIPartsThumbnail.LruCacheState;
        // cmp w0, #1
        if (ArmCondition.NE) goto B9;

    B8:
        return;

    B9:
        if (x0 == 0) goto B11;
        TailCall(Sekai.UIPartsThumbnail.Unload);

    B11:
        UnresolvedCall();
    }

    public void SetMysekaiSettingBGM()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B14;
        UIPartsSpectrumAnalyzer.Show(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B10;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B12;

    B10:
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
    }

    public override void Setup(MusicSelectCellBase.ViewData viewData, MusicDifficulty difficulty, MusicSelect.CellViewMode cellViewMode = (MusicSelect.CellViewMode)0)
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
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B30;
        UnresolvedCall();
        UI.MusicSelectListCellContentsBase.Setup(/* … */);
        if (x20 == 0) goto B30;
        if (x20 == 0) goto B13;
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        _ = Mysekai.MysekaiMusicRecordModel.IsSoundTrack;
        if (w0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterMysekaiMusicRecord(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B30;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterMusicSoundTrack(/* … */);
        if (x0 == 0) goto B21;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w8 != 0) goto B18;
        goto B22;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = MusicViewDataBase.MusicId;
        if (x20 == 0) goto B30;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B21;
        _ = MasterMusicAll.ArtistName;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w8 == 0) goto B22;

    B18:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        goto B26;

    B21:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w8 != 0) goto B18;

    B22:
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;

    B26:
        UnityEngine.GameObject.SetActive(/* … */);
        UI.MusicSelectListCellHighLightContents.SetupVocalName(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B30;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B30;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 == 0) goto B36;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B34:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B35:
        TailCall(Sekai.UI.MusicSelectListCellHighLightContents.SetMysekaiSettingBGM);

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B34;
        goto B35;

    B30:
        UnresolvedCall();
    }

    private void SetupVocalName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        // cmp w8, #0
        UnityEngine.RectTransform.SetSizeWithCurrentAnchors(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B10;
        // cmp x10, x9
        if (ArmCondition.NE) goto B10;
        _ = Mysekai.MysekaiMusicRecordModel.IsSoundTrack;
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B15;
        TailJumpIndirect(x3);

    B9:
        if (x8 == 0) goto B15;

    B10:
        if (x8 == 0) goto B15;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        MusicUtility.GetVocalText(/* … */);
        if (x19 == 0) goto B15;
        TailJumpIndirect(x3);

    B15:
        UnresolvedCall();
    }

}
