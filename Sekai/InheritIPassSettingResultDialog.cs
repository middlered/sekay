// Sekai.InheritIPassSettingResultDialog
namespace Sekai;

class InheritIPassSettingResultDialog
{
    public InheritIPassSettingResultDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void OnClickCopy()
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        if (w8 == 0) goto B20;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        // cmp w8, #2
        if (ArmCondition.LS) goto B20;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B20;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B20;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        // cmp w8, #6
        if (ArmCondition.LS) goto B20;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.GUIUtility.set_systemCopyBuffer(/* … */);
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public void Setup(string id, string password)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B5:
        UnresolvedCall();
    }

}
