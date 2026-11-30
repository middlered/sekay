// Sekai.Mysekai.ActionButton.MysekaiActionButtonsModel
namespace Sekai.Mysekai.ActionButton;

class MysekaiActionButtonsModel
{
    public MysekaiActionButtonsModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public void UpdateSelectingUID(MysekaiUniqueID uid)
    {
        TailCall(Unresolved);
    }

    public List<PlayerActionButtonType> get_AddButtonTypes()
    {
        return Result();
    }

    public List<ValueTuple<PlayerActionButtonType, MysekaiUniqueID>> get_OnShowButtonStack()
    {
        return Result();
    }

    public MysekaiUniqueID get_PrevSelectingUID()
    {
        return Result();
    }

}
