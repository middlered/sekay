// Sekai.UI.TotalPowerInfoView
namespace Sekai.UI;

class TotalPowerInfoView
{
    public TotalPowerInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterCard masterCard, int cardLv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardUtility.GetTotalPowerWithoutCanvasBonus(/* … */);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B27;
        CallIndirect(x9);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B7:
        if (w8 == 0) goto B17;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B28:
        if (w9 == 0) goto B31;

    B29:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;

    B11:
        return;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CardUtility.GetDefaultParameterBy(/* … */);
        CardUtility.GetSpecialTrainingBonusBy(/* … */);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B27;
        // cmp x0, #0
        CallIndirect(x9);
        if (w8 != 0) goto B8;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CardUtility.GetDefaultParameterBy(/* … */);
        CardUtility.GetSpecialTrainingBonusBy(/* … */);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B27;
        // cmp x0, #0
        CallIndirect(x9);
        if (w9 != 0) goto B29;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CardUtility.GetDefaultParameterBy(/* … */);
        CardUtility.GetSpecialTrainingBonusBy(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B27;
        // cmp x0, #0
        CallIndirect(x9);
        return;

    B27:
        UnresolvedCall();
    }

}
