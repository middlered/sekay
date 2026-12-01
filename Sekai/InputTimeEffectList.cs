// Sekai.InputTimeEffectList
namespace Sekai;

class InputTimeEffectList
{
    static InputTimeEffectList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public InputTimeEffectList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void EffectUpdate(float currentTime, float targetTime, int targetIndex)
    {
        // Generated implementations: 1, 116 bytes total.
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

    B2:
        // cmn w21, #1
        if (ArmCondition.EQ) goto B51;
        _ = UnityEngine.Time.realtimeSinceStartupAsDouble;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Live.LiveConfig.GetNoteDisplayOffsetTime(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp s0, s1
        if (w8 == 0) goto B10;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;
        // cmp w8, #1
        if (ArmCondition.GE) goto B11;
        goto B51;

    B10:
        UnresolvedCall();
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;
        // cmp w8, #1
        if (ArmCondition.LT) goto B51;

    B11:
        goto B15;

    B54:
        if (x0 == 0) goto B52;
        SoundManager.PlaySEOneShot(/* … */);

    B14:
        // cmp w20, w8
        if (ArmCondition.GE) goto B51;

    B15:
        UnityEngine.InputSystem.Utilities.ReadOnlyArray<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B18;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.phase;
        // cmp w0, #1
        if (ArmCondition.NE) goto B14;
        goto B19;

    B18:
        UnresolvedCall();
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.phase;
        // cmp w0, #1
        if (ArmCondition.NE) goto B14;

    B19:
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.PointerEventData>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.screenPosition;
        if (x22 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B52;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.time;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        InputTimeEffectList.GetEffect(/* … */);
        // fcmp s12, s0
        if (ArmCondition.PL) goto B36;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.time;
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x22 == 0) goto B52;
        InputTimeEffect.SetEffect(/* … */);
        if (w8 != 0) goto B41;
        goto B40;

    B36:
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.time;
        if (x22 == 0) goto B52;
        InputTimeEffect.SetEffect(/* … */);
        if (w8 != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        Live.LiveConfig.GetNoteViewProgress(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B59;
        // cmp x8, x1
        if (ArmCondition.NE) goto B53;

    B59:
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();

    B61:
        if (x22 == 0) goto B52;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B52;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B52;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B52;
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B54;
        UnresolvedCall();
        goto B54;

    B51:
        return;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
    }

    private InputTimeEffect GetEffect()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void Setup(GraphicRaycaster raycaster, RectTransform start, RectTransform judgment, Sprite sprite)
    {
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.EventSystems.EventSystem.current;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        return;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B39;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B39;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B39;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B39;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        TailCall(Sekai.Live.LiveConfig.LoadMasterConfig);

    B39:
        UnresolvedCall();
    }

}
