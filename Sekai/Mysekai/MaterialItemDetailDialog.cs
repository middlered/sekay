// Sekai.Mysekai.MaterialItemDetailDialog
namespace Sekai.Mysekai;

class MaterialItemDetailDialog
{
    public MaterialItemDetailDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private UniTask OnChangeSite()
    {
        // Async MoveNext: 1924 bytes, 115 blocks, 50 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.ScreenManager.CloseDialogs x1
        // Async call: Sekai.ScreenManager.HideBackground x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 5, 1976 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnFinishCloseAnimationCallback()
    {
        DialogBase.OnFinishCloseAnimationCallback(/* … */);
        return;
    }

    public void Setup(UserResource resource, string description, List<int> mysekaiSiteIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x23 == 0) goto B9;
        UIPartsIcon.Setup(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B9;
        Mysekai.SiteNameGroupView.Setup(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

}
