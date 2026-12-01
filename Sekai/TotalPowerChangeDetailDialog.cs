// Sekai.TotalPowerChangeDetailDialog
namespace Sekai;

class TotalPowerChangeDetailDialog
{
    public TotalPowerChangeDetailDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private DeckTotalPowerView.ViewData CreateDeckTotalPowerViewData(TotalPowerChangeDetailDialog.TotalPowerData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<DeckTotalPowerView.ViewData>(/* … */);
        return Result();

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.TotalPowerDataModel.CreateTotalPowerViewData);

    B9:
        UnresolvedCall();
    }

    public void Initialize(TotalPowerChangeDetailDialog.ViewData data)
    {
        if (x1 == 0) goto B23;
        TotalPowerChangeDetailDialog.CreateDeckTotalPowerViewData(/* … */);
        if (x0 == 0) goto B23;
        DeckTotalPowerView.Setup(/* … */);
        TotalPowerChangeDetailDialog.CreateDeckTotalPowerViewData(/* … */);
        if (x0 == 0) goto B23;
        DeckTotalPowerView.Setup(/* … */);
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (x10 == 0) goto B23;
        if (x11 == 0) goto B23;
        if (x0 == 0) goto B23;
        UIPartsNumberChanger.SetUpChangeAfterColorFormat(/* … */);
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (x0 == 0) goto B23;
        UIPartsNumberChanger.SetUpChangeAfterColorFormat(/* … */);
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (x0 == 0) goto B23;
        UIPartsNumberChanger.SetUpChangeAfterColorFormat(/* … */);
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (x0 == 0) goto B23;
        UIPartsNumberChanger.SetUpChangeAfterColorFormat(/* … */);
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (x0 == 0) goto B23;
        UIPartsNumberChanger.SetUpChangeAfterColorFormat(/* … */);
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (x0 == 0) goto B23;
        UIPartsNumberChanger.SetUpChangeAfterColorFormat(/* … */);
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (x0 == 0) goto B23;
        UIPartsNumberChanger.SetUpChangeAfterColorFormat(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = TotalPowerDataModel.IsExistsLimitMaster;
        if (w0 == 0) goto B39;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = TotalPowerDataModel.UpperTotalPowerLimit;
        EventUtility.GetTotalPowerLimitCautionText(/* … */);
        if (x0 == 0) goto B23;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B39:
        if (x0 == 0) goto B23;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B23:
        UnresolvedCall();
    }

}
