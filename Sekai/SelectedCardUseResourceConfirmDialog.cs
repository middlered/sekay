// Sekai.SelectedCardUseResourceConfirmDialog
namespace Sekai;

class SelectedCardUseResourceConfirmDialog
{
    public SelectedCardUseResourceConfirmDialog()
    {
        TailCall(Sekai.UseCurrencyDialog..ctor);
    }

    protected override string GetAppealText(int gachaBonusBorderPoint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B5:
        if (w8 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.GetFormat(/* … */);
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override bool GetEnableExecuteGachaBehavior(bool useJewel)
    {
        GachaUtility.EnableGachaBonusRewardSelectCard(/* … */);
        // cmp w8, #0
        return Result();
    }

    protected override bool GetIsReachSelectedBonusWithoutPaidOption()
    {
        TailCall(Sekai.GachaUtility.EnableGachaBonusRewardSelectCard);
    }

    protected override bool GetIsSelected()
    {
        _ = UseCurrencyDialog.LocalSettings;
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        ApplicationLocalSettings.GetRecollectionGachaSelectedCardId(/* … */);
        // cmn w0, #1
        return Result();

    B3:
        UnresolvedCall();
    }

    protected override MasterGachaBonusItemReceivableRewardGroup GetNextGachaBonusReward()
    {
        TailCall(Sekai.GachaUtility.GetNextGachaBonusRewardSelectCard);
    }

    protected override void SetupSelectedThumbnail()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UseCurrencyDialog.LocalSettings;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        ApplicationLocalSettings.GetRecollectionGachaSelectedCardId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B9;
        RecollectionGachaSelectCellThumbnail.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B9;
        // cmp x8, #0
        TailCall(Sekai.RecollectionGachaSelectCellThumbnail.SetActiveObtainedLabel);

    B9:
        UnresolvedCall();
    }

}
