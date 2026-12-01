// Sekai.CustomProfile.CustomProfileSelectGeneralSubWindow
namespace Sekai.CustomProfile;

class CustomProfileSelectGeneralSubWindow
{
    public CustomProfileSelectGeneralSubWindow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private SelectContentInfo BuildData(string resourceFolderPath, string fileName, string viewName, int resourceID)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateGeneralData>(/* … */);
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<CustomProfile.SelectContentInfo>(/* … */);
        return Result();
    }

    private UniTaskVoid OnSelectedItemAsync(int dataIndex)
    {
        // Async MoveNext: 1644 bytes, 97 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource..ctor x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource.get_Task x1
        // Async call: Sekai.CustomProfile.CustomProfileSelectContentTypeDialog.Create x1
        // Async call: Sekai.CustomProfile.CustomProfileSelectContentTypeDialog.Setup x1
        // Async call: Sekai.CustomProfile.CustomProfileSelectGeneralSubWindow.BuildData x2
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 4, 1732 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public override void Setup(CustomProfileSubWindowData data)
    {
        // Generated implementations: 4, 700 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B94;
        UnresolvedCall();

    B94:
        CustomProfile.CustomProfileUtility.GetAllGeneralMasterData(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x21 != 0) goto B12;
        goto B56;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B56;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (x22 == 0) goto B56;
        if (x8 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B18;

    B16:
        // cmp x9, x8

    B17:
        UnresolvedCall();

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B76:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B60;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B18;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if (x0 == 0) goto B61;
        // cmp w11, w10
        if (ArmCondition.HS) goto B16;
        goto B17;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        if (x0 == 0) goto B56;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B56;
        if (x23 == 0) goto B57;
        goto B38;

    B36:
        UnityEngine.Behaviour.set_enabled(/* … */);

    B37:
        if (x8 == 0) goto B56;

    B38:
        // cmp w24, w8
        if (ArmCondition.GE) goto B58;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B56;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (w9 != 0) goto B82;
        UnresolvedCall();

    B82:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x27 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B56;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x26 == 0) goto B56;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B36;

    B56:
        UnresolvedCall();

    B57:
        // cmp w8, #1
        if (ArmCondition.GE) goto B63;

    B58:
        if (x0 == 0) goto B56;
        UI.CustomButton.SetActive(/* … */);
        return;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B90;
        goto B89;
        goto B90;

    B89:
        goto B90;
        goto B90;
        goto B90;

    B90:
        // cmp w1, #1
        if (ArmCondition.NE) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B31;
        UnresolvedCall();

    B93:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
