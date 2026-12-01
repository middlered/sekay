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

    private void LoadFromAtlas(MySekaiCommonNoticeViewData viewData)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        AssetManager.LoadResource<object>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B5:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B7:
        if (w8 == 0) goto B32;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        goto B71;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B14:
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B35;

    B59:
        if (w9 == 0) goto B66;

    B60:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B39;

    B61:
        if (w9 == 0) goto B68;

    B62:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B43;

    B20:
        if (x8 == 0) goto B57;
        UnresolvedCall();
        if (x19 == 0) goto B57;
        if (x0 == 0) goto B57;
        AtlasImage.set_SpriteName(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x21 == 0) goto B57;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B52;
        if (x0 == 0) goto B57;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B57;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B59;

    B35:
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B60;

    B66:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B61;

    B39:
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B62;

    B68:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B43:
        if (x8 == 0) goto B53;
        if ((w8 & (1UL << 0)) == 0) goto B54;

    B45:
        if (w8 == 0) goto B55;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:

    B71:
        TailCall(CP.LogUtility.LogError);

    B52:
        return;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B54:
        UnresolvedCall();
        if (w8 != 0) goto B46;

    B55:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B47;
        goto B48;

    B57:
        UnresolvedCall();
    }

    private UniTask LoadItemImage(MySekaiCommonNoticeViewData viewData)
    {
        // Async MoveNext: 1416 bytes, 101 blocks, 34 conditional branches.
        // Async call: Sekai.PaletteUtility.GetColor x1
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x1
        // Async call: Sekai.UI.UITextureLoader.get_RawImage x2
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.Object.op_Inequality x2
        // Async call: UnityEngine.RectTransform.set_sizeDelta x1
        // Async call: UnityEngine.UI.Graphic.get_rectTransform x1
        // Generated implementations: 2, 1428 bytes total.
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
        if (x19 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.LO) goto B16;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B16:
        return;

    B6:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        PaletteUtility.GetColor(/* … */);
        if (x21 == 0) goto B11;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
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

    B18:
        TailCall(Sekai.Mysekai.MySekaiCommonNoticeCell.LoadFromAtlas);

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
