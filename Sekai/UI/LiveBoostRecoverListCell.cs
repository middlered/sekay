// Sekai.UI.LiveBoostRecoverListCell
namespace Sekai.UI;

class LiveBoostRecoverListCell
{
    public LiveBoostRecoverListCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual int GetItemSelectNumMax()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);
        return Result();

    B2:
        UnresolvedCall();
    }

    protected virtual int GetValueChangeNum(float num)
    {
        if (w8 == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        // fcmp s0, s1
        CallIndirect(x9);
        // cmp w20, w0
        // cmp w20, #0
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        goto B2;
    }

    private void OnEndEditField(string text)
    {
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B5;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        // fcmp s0, s1
        // cmp w9, w8
        // cmp w9, #0
        if (x9 == 0) goto B7;
        goto B6;

    B5:
        if (x8 == 0) goto B7;

    B6:
        CP.SystemUtility.SafeCallback(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnValueChange(float num)
    {
        CallIndirect(x9);
        if (x8 == 0) goto B2;
        TailCall(CP.SystemUtility.SafeCallback);

    B2:
        UnresolvedCall();
    }

    public void SetSlider(bool couldUseItem)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UI.UIPartsSelectCost.Setup(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(LiveBoostRecoverListCell.ViewData data, bool couldUseItem)
    {
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x21 == 0) goto B6;
        if (x0 == 0) goto B6;
        UIPartsItemThumbnail.SetupCountText(/* … */);
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        TailCall(Sekai.UI.LiveBoostRecoverListCell.SetSlider);

    B6:
        UnresolvedCall();
    }

    protected void UpdateItemSelectNum(int num)
    {
        if (x8 == 0) goto B2;
        TailCall(CP.SystemUtility.SafeCallback);

    B2:
        UnresolvedCall();
    }

}
