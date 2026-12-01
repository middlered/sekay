// Sekai.TotalPowerDetailDialog
namespace Sekai;

class TotalPowerDetailDialog
{
    public TotalPowerDetailDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Initialize(TotalPowerDetailDialog.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x19 == 0) goto B9;
        if (x21 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w22 == 0) goto B23;
        _ = TotalPowerDataModel.TotalPower;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B9;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B9;
        CallIndirect(x9);
        if (x0 != 0) goto B26;
        goto B9;

    B23:
        _ = TotalPowerDataModel.TotalPower;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;

    B26:
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        _ = TotalPowerDataModel.IsExistsLimitMaster;
        if (w0 == 0) goto B32;
        if (x0 == 0) goto B9;
        _ = TotalPowerDataModel.UpperTotalPowerLimit;
        EventUtility.GetTotalPowerLimitCautionText(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        goto B34;

    B32:
        if (x0 == 0) goto B9;

    B34:
        UI.CustomTextMesh.SetActive(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B9;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B9;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B9;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B9;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B9;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        return;

    B9:
        UnresolvedCall();
    }

}
