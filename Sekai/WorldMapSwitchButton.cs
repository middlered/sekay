// Sekai.WorldMapSwitchButton
namespace Sekai;

class WorldMapSwitchButton
{
    public WorldMapSwitchButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.WorldMapSwitchButton.InstantiateMaterial);
    }

    private void InstantiateMaterial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B11:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.WorldMapSwitchButton.Unload);
    }

    private void OnValidate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B10;

    B3:
        WorldMapSwitchButton.InstantiateMaterial(/* … */);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Material.SetFloat);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B3;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void RefreshCollaborationViewInfo(ScreenLayerWorldmap.ControllMode currentMode, AreaTimeType areaTimeType, List<MasterAreaModel> publishingAreas)
    {
        // Generated implementations: 4, 120 bytes total.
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
        if (w22 == 0) goto B5;
        if (x0 == 0) goto B35;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B5:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B19;
        if (w21 != 0) goto B34;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x21 != 0) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 != 0) goto B32;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B31;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x21 != 0) goto B25;
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x21 != 0) goto B32;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B31:
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B35;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerWorldmap.ControllMode mode, AreaTimeType areaTimeType, List<MasterAreaModel> publishingAreas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, #1
        if (ArmCondition.EQ) goto B11;
        if (w21 != 0) goto B13;
        WorldMapSwitchButton.set_MaskValue(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x23 == 0) goto B14;
        UnityEngine.Transform.set_localScale(/* … */);
        goto B13;

    B11:
        WorldMapSwitchButton.set_MaskValue(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.CanvasGroup.set_alpha(/* … */);

    B13:
        WorldMapSwitchButton.RefreshCollaborationViewInfo(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void Transition(ScreenLayerWorldmap.ControllMode nextMode, bool isSkipAnimation, AreaTimeType areaTimeType, List<MasterAreaModel> publishingAreas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (w22 == 0) goto B24;
        TailCall(Sekai.WorldMapSwitchButton.Setup);

    B24:
        // cmp w1, #1
        if (ArmCondition.EQ) goto B10;
        if (w1 != 0) goto B16;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        goto B14;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B19;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B16:
        WorldMapSwitchButton.RefreshCollaborationViewInfo(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.GameObject.SetActive);

    B19:
        UnresolvedCall();
    }

    private IEnumerator TransitionPlayList()
    {
        // Generated implementations: 10, 856 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator TransitionReal()
    {
        // Generated implementations: 10, 864 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void Unload()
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

    public float get_MaskValue()
    {
        return Result();
    }

    public void set_MaskValue(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Material.SetFloat);

    B4:
        UnresolvedCall();
    }

}
