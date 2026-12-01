// Sekai.Mysekai.Inventory.DescriptionCell
namespace Sekai.Mysekai.Inventory;

class DescriptionCell
{
    public DescriptionCell()
    {
        TailCall(Sekai.UI.PageChangerCell..ctor);
    }

    private UniTask OnChangeSite()
    {
        // Async MoveNext: 1252 bytes, 68 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScreenManager.CloseDialogs x1
        // Async call: Sekai.ScreenManager.HideBackground x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(DescriptionCell.SlideData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B38;
        goto B32;

    B14:
        if (x21 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B32;
        Mysekai.SiteNameGroupView.Setup(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        goto B40;

    B24:
        if (x21 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;

    B38:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;

    B40:
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B32:
        UnresolvedCall();
    }

}
