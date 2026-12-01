// Sekai.Mysekai.ActionButton.MysekaiActionButtonBase
namespace Sekai.Mysekai.ActionButton;

class MysekaiActionButtonBase
{
    public MysekaiActionButtonBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void ChangeEnableView(IReadOnlyList<PlayerActionButtonType> disableActionButtonTypes)
    {
        UnresolvedCall();
        CallIndirect(x9);
        if (x19 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B6:
        if (x0 == 0) goto B16;
        // cmp w8, #5
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B14;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B16;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B12:
        if (x0 == 0) goto B16;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B14:
        return;

    B15:
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B16:
        UnresolvedCall();
    }

    private void DisposeIconLoadCts()
    {
        if (x0 == 0) goto B6;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B4:
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected virtual bool GetButtonEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        return Result();
    }

    private bool IsResetJoyStick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B23;
        return Result();

    B23:
        // cmp w8, #0x1b
        if (ArmCondition.HS) goto B6;
        if ((w9 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonBase.Dispose);
    }

    public virtual void RemoveAllAndAddListener(Action action)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
    }

    public virtual void Setup(List<ValueTuple<PlayerActionButtonType, MysekaiUniqueID>> onShowButtonStack, Action onAction, CancellationToken cancellationToken)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetActionButtonIconFileName(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B9;
        if (x23 == 0) goto B14;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetMysekaiActionIconName(/* … */);
        if (x23 == 0) goto B14;
        UI.UITextureLoader.LoadAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        if (x20 == 0) goto B14;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public virtual void ShowObject(bool flag)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public MysekaiActionInternalButton get_Button()
    {
        return Result();
    }

    public PlayerActionButtonType get_Type()
    {
        return Result();
    }

    protected List<ValueTuple<PlayerActionButtonType, MysekaiUniqueID>> get__onShowButtonStack()
    {
        return Result();
    }

    private void set__onShowButtonStack(List<ValueTuple<PlayerActionButtonType, MysekaiUniqueID>> value)
    {
        TailCall(Unresolved);
    }

}
