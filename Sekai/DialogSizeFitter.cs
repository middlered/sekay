// Sekai.DialogSizeFitter
namespace Sekai;

class DialogSizeFitter
{
    static DialogSizeFitter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public DialogSizeFitter()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(DialogSize dialogSize, DialogSizeFitter.ViewType viewType = (DialogSizeFitter.ViewType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B14;
        // cmp w20, #1
        // ccmp w19, #2, #0, eq
        CallIndirect(x9);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

}
