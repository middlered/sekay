// Sekai.LiveTutorialDialog
namespace Sekai;

class LiveTutorialDialog
{
    public LiveTutorialDialog()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B9;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B9;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B9;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B9;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private UniTask Load()
    {
        // Async MoveNext: 1900 bytes, 124 blocks, 45 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: Sekai.AssetBundleNames.GetTutorialMovieName x1
        // Async call: Sekai.LiveTutorialCell.LiveTutorialData..ctor x1
        // Async call: Sekai.LiveTutorialDialog.<>n__0 x1
        // Async call: Sekai.UI.PageChanger.SetPage x1
        // Async call: Sekai.UI.PageChanger.Setup x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.Transform.set_localScale x1
        // Generated implementations: 2, 1912 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnClickCancel()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.PageChanger.Prev);

    B5:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.GE) goto B13;
        TailCall(Sekai.UI.PageChanger.Next);

    B13:
        TailCall(Sekai.LiveTutorialDialog.OnClose);

    B7:
        UnresolvedCall();
    }

    private void OnClose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B3:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B11;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        CP.SystemUtility.SafeCallback(/* … */);
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    private void OnCreateCell(PageChangerCell cell, int index)
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (x21 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B20;

    B6:
        if (w8 != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B23;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B22;
        LiveTutorialCell.Setup(/* … */);
        // cmp w8, w9
        if (ArmCondition.EQ) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B15:
        if (x0 == 0) goto B22;
        // cmp w8, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        // cmp w11, w8
        UI.CustomTextMesh.SetWordingKey(/* … */);
        if (x0 == 0) goto B22;
        UI.CustomTextMesh.UpdateWordingText(/* … */);
        return;

    B20:
        // cmp x9, x8
        if (w8 != 0) goto B8;
        goto B7;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.InvalidCastException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnExecuteBackKeyProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.NE) goto B13;
        TailCall(Sekai.LiveTutorialDialog.OnClose);

    B13:
        TailCall(Sekai.UI.PageChanger.Next);

    B7:
        UnresolvedCall();
    }

    public override void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UIMovieRenderTexture.PrepareForRendering(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        return;
    }

    public void Setup(Action callback)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B9;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B11;

    B9:
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UI.CustomTextMesh.SetWordingKey(/* … */);
        if (x0 == 0) goto B16;
        UI.CustomTextMesh.SetWordingKey(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B16:
        UnresolvedCall();
    }

    protected UniTask Unload()
    {
        // Async MoveNext: 1472 bytes, 94 blocks, 38 conditional branches.
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 1484 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    // Generated implementations without a unique parent method: 3.
}
