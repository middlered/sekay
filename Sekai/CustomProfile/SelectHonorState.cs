// Sekai.CustomProfile.SelectHonorState
namespace Sekai.CustomProfile;

class SelectHonorState
{
    public SelectHonorState(CustomProfileSelectHonorSubWindow owner)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void OnEnter()
    {
        // Generated implementations: 1, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        CustomProfile.CustomProfileSelectHonorSubWindow.GetHonorListInCurrentState(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.CustomProfile.CustomProfileSelectHonorSubWindow.RefreshList);

    B7:
        UnresolvedCall();
    }

    public void OnExit()
    {
        TailCall(Unresolved);
    }

    private void OnSelectedItem(int index)
    {
        // Generated implementations: 1, 256 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CustomProfile.CustomProfileUtility.OpenHonorRaityAndSizeSelectDialog(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

}
