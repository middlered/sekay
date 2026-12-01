// Sekai.FindPlayerIdDialog
namespace Sekai;

class FindPlayerIdDialog
{
    public FindPlayerIdDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private bool EnabledPositiveButton(string val)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        return Result();

    B11:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UserInformationModel.UserId;
        System.Int64.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private UniTask ExecuteFind(long id)
    {
        // Async MoveNext: 1028 bytes, 54 blocks, 19 conditional branches.
        // Async call: CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.FriendUtility.FindIdAsync x1
        // Async call: Sekai.FriendUtility.ShowSimpleDialog x2
        // Generated implementations: 2, 1040 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        if (x8 == 0) goto B10;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x8 == 0) goto B10;
        System.Int64.TryParse(/* … */);
        if (w0 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        return;

    B14:
        FriendUtility.ShowSimpleDialog(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void SetupSearchDisabledMine(bool searchDisabledMine)
    {
        return;
    }

    protected void ShowNotFound()
    {
        TailCall(Sekai.FriendUtility.ShowSimpleDialog);
    }

    private void Start()
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B6:
        UnresolvedCall();
    }

}
