// Sekai.ItemDetailListDialog
namespace Sekai;

class ItemDetailListDialog
{
    public ItemDetailListDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        // Generated implementations: 1, 180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Awake(/* … */);
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishOpenAnimation()
    {
        DialogBase.OnFinishOpenAnimation(/* … */);
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void Setup(MasterResourceBox masterResourceBox)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x8 == 0) goto B14;
        return;

    B14:
        UnresolvedCall();
    }

    public void SetupScroller()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.FixedSizeReuseScroller.SetupPoolItems);

    B5:
        UnresolvedCall();
    }

}
