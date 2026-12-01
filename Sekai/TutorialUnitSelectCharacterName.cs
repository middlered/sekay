// Sekai.TutorialUnitSelectCharacterName
namespace Sekai;

class TutorialUnitSelectCharacterName
{
    public TutorialUnitSelectCharacterName()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Resources.UnloadAsset);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return;
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
    }

    public void PlayAnimation()
    {
        // Generated implementations: 2, 220 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (x0 == 0) goto B8;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B8:
        if (x0 == 0) goto B12;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
    }

    public void Setup(int characterId, Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B19;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;

    B6:
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B19;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B19;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        goto B14;

    B13:
        if (x20 == 0) goto B19;

    B14:
        UnityEngine.RectTransform.set_anchoredPosition3D(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B19;
        UnityEngine.Material.SetFloat(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    public Action get_OnFinish()
    {
        return Result();
    }

    private void set_OnFinish(Action value)
    {
        TailCall(Unresolved);
    }

}
