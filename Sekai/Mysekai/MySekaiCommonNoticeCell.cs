// Sekai.Mysekai.MySekaiCommonNoticeCell
namespace Sekai.Mysekai;

class MySekaiCommonNoticeCell
{
    public MySekaiCommonNoticeCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Close()
    {
        return;
    }

    private UniTask LoadItemImage(MySekaiCommonNoticeViewData viewData)
    {
        // Async MoveNext: 1188 bytes, 77 blocks, 26 conditional branches.
        // Async call: Sekai.PaletteUtility.GetColor x1
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x1
        // Async call: Sekai.UI.UITextureLoader.get_RawImage x2
        // Async call: UnityEngine.RectTransform.set_sizeDelta x1
        // Async call: UnityEngine.UI.Graphic.get_rectTransform x1
        // Generated implementations: 2, 1200 bytes total.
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

    public void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B6:
        UnresolvedCall();
    }

    public void Setup(NoticeViewDataBase viewDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        PaletteUtility.GetColor(/* … */);
        if (x21 == 0) goto B11;
        CallIndirect(x9);
        UnresolvedCall();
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

    B11:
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
