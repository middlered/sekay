// Sekai.SoloVirtualLiveInfoDialog
namespace Sekai;

class SoloVirtualLiveInfoDialog
{
    public SoloVirtualLiveInfoDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void InitializeViews()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        TailJumpIndirect(x2);
    }

    private void OnTabSelectedIndexChanged(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.IntExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w20, w8
        if (ArmCondition.EQ) goto B4;
        SoloVirtualLiveInfoDialog.SelectedViews(/* … */);
        SoloVirtualLiveInfoDialog.Select(/* … */);

    B4:
        return;
    }

    private void Select()
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B8;
        if (x8 == 0) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        CallIndirect(x10);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B6:
        if (x8 == 0) goto B11;
        if ((w9 & (1UL << 0)) == 0) goto B9;

    B8:
        return;

    B9:
        VirtualLive.Info.SoloVirtualLiveInfoRewardContent.Initialize(/* … */);
        if (x0 == 0) goto B11;
        VirtualLive.Info.SoloVirtualLiveInfoRewardContent.Setup(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B11:
        UnresolvedCall();
    }

    private void SelectedViews(SoloVirtualLiveInfoDialog.PageType page)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        // cmp w26, w19
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B22:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B23;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(MasterVirtualLive master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        SoloVirtualLiveInfoDialog.InitializeViews(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        SoloVirtualLiveInfoDialog.SelectedViews(/* … */);
        SoloVirtualLiveInfoDialog.Select(/* … */);
        if (x19 == 0) goto B9;
        if (x8 == 0) goto B6;
        if (x1 != 0) goto B7;

    B6:

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UIPartsVirtualLiveOverrideCostIcon.Setup);

    B9:
        UnresolvedCall();
    }

}
