// Sekai.LiveNoteSpeedDialog
namespace Sekai;

class LiveNoteSpeedDialog
{
    public LiveNoteSpeedDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void OnClickCancel()
    {
        Common2ButtonDialog.OnClickCancel(/* … */);
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B9;
        ApplicationLocalSettings.SaveToStorage(/* … */);

    B4:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B9;
        _ = UIPartsNumericSelector.Value;
        if (x20 == 0) goto B9;
        LiveSettingData.SaveToStorage(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B9:
        UnresolvedCall();
    }

    private void OnUpdateSpeedValue()
    {
        if (x0 == 0) goto B3;
        _ = UIPartsNumericSelector.Value;
        if (x19 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B13;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B13;
        if (w9 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        UIPartsNumericSelector.Setup(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.LiveNotesPreview.Setup);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

}
