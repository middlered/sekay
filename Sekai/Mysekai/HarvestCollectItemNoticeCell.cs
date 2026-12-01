// Sekai.Mysekai.HarvestCollectItemNoticeCell
namespace Sekai.Mysekai;

class HarvestCollectItemNoticeCell
{
    public HarvestCollectItemNoticeCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Close()
    {
        return;
    }

    private UniTask LoadItemImage(HarvestCollectItemNoticeViewData viewData)
    {
        // Async MoveNext: 896 bytes, 54 blocks, 20 conditional branches.
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 908 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Open()
    {
        return;
    }

    public void Refresh(HarvestCollectItemNoticeViewData viewData)
    {
        if (x1 == 0) goto B8;
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B8;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void SetCount(int current)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B4;
        CallIndirect(x9);
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(NoticeViewDataBase harvestCollectItemNoticeViewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.LO) goto B16;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B16:
        return;

    B6:
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B14;
        CallIndirect(x9);
        Mysekai.HarvestCollectItemNoticeCell.SetupLimit(/* … */);
        Mysekai.HarvestCollectItemNoticeCell.SetupEffect(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void SetupEffect(bool isRare)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetupIconObject()
    {
        return;
    }

    private void SetupLimit(bool isLimit)
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w19, #0
        PaletteUtility.GetColor(/* … */);
        if (x20 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    public void Sleep()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Wakeup()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
