// Sekai.UIPartsOfflineEventListCell
namespace Sekai;

class UIPartsOfflineEventListCell
{
    public UIPartsOfflineEventListCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnSelectToggle(bool enable)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void SetIsOnWithoutNotify(bool isOn)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Toggle.SetIsOnWithoutNotify);

    B5:
        UnresolvedCall();
    }

    public void SetSelectCallback(Action action)
    {
        TailCall(Unresolved);
    }

    public void Setup(UIPartsOfflineEventListCellViewModel viewModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B15;
        UIPartsOfflineEventListCellViewModel.GetEventName(/* … */);
        if (x21 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        UIPartsOfflineEventListCellViewModel.GetEntryEvaluationPeriodMessage(/* … */);
        if (x21 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        UIPartsOfflineEventListCellViewModel.GetRequiredMonthMessage(/* … */);
        if (x21 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        UIPartsOfflineEventListCellViewModel.GetDescriptionText(/* … */);
        if (x21 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.UI.Toggle.SetIsOnWithoutNotify);

    B15:
        UnresolvedCall();
    }

    public Nullable<int> get_DataIndex()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B4:
        return Result();
    }

}
