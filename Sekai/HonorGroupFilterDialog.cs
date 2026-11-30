// Sekai.HonorGroupFilterDialog
namespace Sekai;

class HonorGroupFilterDialog
{
    public HonorGroupFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        UnresolvedCall();
        TailCall(Sekai.DialogBase.Close);
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

    private HonorGroupFilterType GetCurrentSelectedHonorGroupType()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomIndexToggleGroup.get_SelectedIndex);

    B2:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x20 == 0) goto B3;
        if (x0 == 0) goto B4;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        CallIndirect(x8);

    B3:
        Common2ButtonDialog.OnClickOK(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(HonorGroupFilterType honorGroupFilter, Action<HonorGroupFilterType> onFiltered)
    {
        if (x0 == 0) goto B2;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

}
