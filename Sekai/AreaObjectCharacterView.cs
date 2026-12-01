// Sekai.AreaObjectCharacterView
namespace Sekai;

class AreaObjectCharacterView
{
    public AreaObjectCharacterView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CreateShopIcon(int shopId, Action<IAreaObject> onClickIcon)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AreaObjectCharacterView.DestroyShopIcon(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnityEngine.Object.set_name(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x23 == 0) goto B14;
        UnityEngine.Transform.set_parent(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B14;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B14;
        AreaIconShop.Setup(/* … */);
        CallIndirect(x9);
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
    }

    public void DestroyShopIcon()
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

    public void DisableColliders()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B5;

    B3:
        if (x20 != 0) goto B9;
        goto B6;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B3;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(CP.GameObjectUtility.ExecuteProcessRecursion<object>);
    }

    public void FadeAlpha(float target, float delay, float duration, Action onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B12;
        ColorFader.PlayAlpha(/* … */);

    B5:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B7:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ColorFader.PlayAlpha);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void FadeColor(Color target, float delay, float duration, Action onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B12;
        ColorFader.Play(/* … */);

    B5:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B7:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ColorFader.Play);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        AreaObjectCharacterView.SetupStatusIcon(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void SetupStatusIcon(AreaObjectCharacterView.StatusIconType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B12;

    B4:
        if (w8 != 0) goto B18;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B12:
        UnityEngine.Resources.Load<object>(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B19;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B19;
        ColorFader.FindFadeTarget(/* … */);
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void TutorialHighlight(int sortingOrder)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(CP.GameObjectUtility.ExecuteProcessRecursion<object>);

    B4:
        UnresolvedCall();
    }

    public AreaIconBase get_AreaIcon()
    {
        return Result();
    }

    public AreaObjectCharacterView.StatusIconType get_CurrentStatusIcon()
    {
        return Result();
    }

    public AreaIconShop get_ShopIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.HS) goto B5;

    B4:
        return Result();

    B5:
        // cmp x10, x9
        return Result();
    }

    public ColorFader get_StatusIconFader()
    {
        return Result();
    }

}
