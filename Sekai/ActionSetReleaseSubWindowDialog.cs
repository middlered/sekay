// Sekai.ActionSetReleaseSubWindowDialog
namespace Sekai;

class ActionSetReleaseSubWindowDialog
{
    public ActionSetReleaseSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(string areaName, int releasedActionSetCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UIPartsActionSetThumbnail.Setup(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B7:
        UnresolvedCall();
    }

    public static UniTask Show(ReleasedActionSets[] releasedActionSets, CancellationToken cancellationToken)
    {
        // Async MoveNext: 2592 bytes, 150 blocks, 65 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.MasterAreaModel.get_Name x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x1
        // Async call: Sekai.UIPartsActionSetThumbnail.Setup x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Generated implementations: 5, 2688 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
