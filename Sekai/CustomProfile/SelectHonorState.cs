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
        // Generated implementations: 3, 972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B18;
        HonorUtility.CanSelectHonorBackgroundAndWord(/* … */);
        if (w0 == 0) goto B19;

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CustomProfile.CustomProfileUtility.OpenHonorBackgroundAndWordSelectDialog(/* … */);
        return;

    B18:
        UnresolvedCall();
        HonorUtility.CanSelectHonorBackgroundAndWord(/* … */);
        if (w0 != 0) goto B16;

    B19:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CustomProfile.CustomProfileUtility.OpenHonorRaityAndSizeSelectDialog(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

}
