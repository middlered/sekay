// Sekai.ColorfulPassCellContinuousBonusView
namespace Sekai;

class ColorfulPassCellContinuousBonusView
{
    public ColorfulPassCellContinuousBonusView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetOnClickShowRegisterEventButton(Action action)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return;
    }

    public void Setup(ColorfulPassCellContinuousBonusViewModel viewModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        ColorfulPassCellContinuousBonusViewModel.GetContinuousBuyHighTierCountText(/* … */);
        if (x21 == 0) goto B16;
        CallIndirect(x9);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B6:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        ColorfulPassCellContinuousBonusViewModel.HasAvailableToApplyEvent(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        // cmp w19, #0
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B16;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

}
