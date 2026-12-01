// Sekai.Mysekai.MysekaiExpireSiteHousingPresetExtendSlotConfirmDialog
namespace Sekai.Mysekai;

class MysekaiExpireSiteHousingPresetExtendSlotConfirmDialog
{
    public MysekaiExpireSiteHousingPresetExtendSlotConfirmDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    public override void Close()
    {
        UnresolvedCall();
        TailCall(Sekai.DialogBase.Close);
    }

    private UniTask DeleteProcessAsync()
    {
        // Async MoveNext: 1508 bytes, 94 blocks, 37 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.Service.MysekaiHousingPresetExpireExtendedSlotDeleteService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiHousingPresetExpireExtendedSlotDeleteService.ExecuteAsync x1
        // Generated implementations: 2, 1520 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnCancel()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        CallIndirect(x9);
        return;
    }

    protected override void OnCloseExternal()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        CallIndirect(x9);
        DialogBase.OnCloseExternal(/* … */);
        return;
    }

    private void OnDelete()
    {
        TailCall(Sekai.Mysekai.MysekaiExpireSiteHousingPresetExtendSlotConfirmDialog.ShowConfirmDeleteDialog);
    }

    private void OnToCrystalShop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (x20 == 0) goto B9;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.PushUIScreen(/* … */);
        CallIndirect(x9);
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(Action<bool> onConfirmed)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        Mysekai.MysekaiExpireSiteHousingPresetExtendSlotConfirmDialog.SetupMessage(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetupMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMysekaiColorfulPass(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void ShowConfirmDeleteDialog()
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

}
