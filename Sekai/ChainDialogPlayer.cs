// Sekai.ChainDialogPlayer
namespace Sekai;

class ChainDialogPlayer
{
    public ChainDialogPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    Il2CppObject* Sekai_ChainDialogPlayer__Chain1ButtonDialog_object_ (Sekai_ChainDialogPlayer_o* __this, int32_t dialogType, System_Action_o* onClickOK, int32_t layerType, int32_t dialogSize, bool allowCloseExternal, const MethodInfo_476E404* method) // Native signature
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;

    B2:
        if (w8 != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if (x23 == 0) goto B13;
        Common1ButtonDialog.Initialize(/* … */);
        ChainDialogPlayer.EnqueueDialogQueue(/* … */);

    B10:
        return Result();

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        goto B3;

    B13:
        UnresolvedCall();
    }

    Il2CppObject* Sekai_ChainDialogPlayer__Chain1ButtonDialog_object_ (Sekai_ChainDialogPlayer_o* __this, int32_t dialogType, System_String_o* titleKey, System_String_o* messageBodyKey, System_String_o* okButtonLabelKey, System_Action_o* onClickOK, int32_t layerType, int32_t dialogSize, bool allowCloseExternal, const MethodInfo_476E56C* method) // Native signature
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;

    B2:
        if (w8 != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if (x25 == 0) goto B13;
        Common1ButtonDialog.Initialize(/* … */);
        ChainDialogPlayer.EnqueueDialogQueue(/* … */);

    B10:
        return Result();

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        goto B3;

    B13:
        UnresolvedCall();
    }

    public T ChainSubWindowDialog<T>(string messageBody, Action onClose, bool allowCloseExternal = true, DialogType dialogType = (DialogType)244, DisplayLayerType layerType = (DisplayLayerType)4)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;

    B2:
        if (w8 != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if (x23 == 0) goto B13;
        CallIndirect(x9);
        ChainDialogPlayer.EnqueueDialogQueue(/* … */);

    B10:
        return Result();

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        goto B3;

    B13:
        UnresolvedCall();
    }

    private void DequeueDialogQueue()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        // cmp w8, #0
        if (ArmCondition.LE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B7:
        if (x20 == 0) goto B11;
        CallIndirect(x9);
        return;

    B9:
        CP.SystemUtility.SafeCallback(/* … */);
        TailCall(Unresolved);

    B10:
        ChainDialogPlayer.DequeueDialogQueue(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void EnqueueDialogQueue(DialogBase dialog)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Sekai.DialogBase.add_OnClose);

    B5:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        return;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Play(Func<DialogBase, bool> onChange, Action onFinish)
    {
        UnresolvedCall();
        UnresolvedCall();
        ChainDialogPlayer.DequeueDialogQueue(/* … */);
        return;
    }

    public DialogBase get_CurrentDialog()
    {
        return Result();
    }

    public int get_DialogCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public Func<DialogBase, bool> get_OnChangeDialog()
    {
        return Result();
    }

    public Action get_OnFinished()
    {
        return Result();
    }

    public ChainDialogPlayer.PlayStatus get_Status()
    {
        return Result();
    }

    public void set_CurrentDialog(DialogBase value)
    {
        TailCall(Unresolved);
    }

    private void set_OnChangeDialog(Func<DialogBase, bool> value)
    {
        TailCall(Unresolved);
    }

    private void set_OnFinished(Action value)
    {
        TailCall(Unresolved);
    }

    private void set_Status(ChainDialogPlayer.PlayStatus value)
    {
        return;
    }

}
