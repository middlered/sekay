// Sekai.Mysekai.DeliveryActionButtonInteraction
namespace Sekai.Mysekai;

class DeliveryActionButtonInteraction
{
    static DeliveryActionButtonInteraction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public DeliveryActionButtonInteraction()
    {
        TailCall(Sekai.UI.ButtonViewInteractionBase..ctor);
    }

    private void CreateParticle()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B51;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B14;
        System.String.Concat(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B51;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B22;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B35;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        System.String.Concat(/* … */);
        if (x8 != 0) goto B24;
        goto B23;

    B14:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B47;
        if ((w8 & (1UL << 0)) == 0) goto B48;

    B16:
        if (w8 == 0) goto B49;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        goto B46;

    B22:
        System.String.Concat(/* … */);
        if (x8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w8 == 0) goto B32;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        TailCall(CP.LogUtility.LogError);

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B35:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B51;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B51;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();

    B54:
        if (x0 == 0) goto B51;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B51;
        AssetManager.DisposeWaitOfFrame(/* … */);

    B46:
        return;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B51:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;
    }

    public override void OnPressed()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B4:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Coffee.UIExtensions.UIParticle.Play);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public override void OnReleased()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B4:
        if (x0 == 0) goto B10;
        Coffee.UIExtensions.UIParticle.Stop(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void Start()
    {
        TailCall(Sekai.Mysekai.DeliveryActionButtonInteraction.CreateParticle);
    }

}
