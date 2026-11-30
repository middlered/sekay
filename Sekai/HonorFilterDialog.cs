// Sekai.HonorFilterDialog
namespace Sekai;

class HonorFilterDialog
{
    public HonorFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void OnChangeBonusOFF(bool check)
    {
        // cmp w8, #0
        // cmp w1, #0
        return;
    }

    private void OnChangeBonusON(bool check)
    {
        // cmp w8, #0xff
        return;
    }

    public void Setup(HonorFilterDialog.FilterData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        // tst x20, #0xff
        UIPartsCheckBox.set_Check(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        // tst x20, #0xff00
        UIPartsCheckBox.set_Check(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public HonorFilterDialog.FilterData get_Data()
    {
        return Result();
    }

    public void set_Data(HonorFilterDialog.FilterData value)
    {
        return;
    }

}
