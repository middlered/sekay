// Sekai.UIPartsTutorialCursor
namespace Sekai;

class UIPartsTutorialCursor
{
    public UIPartsTutorialCursor()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangePosition(float x, float y)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B3:
        UnresolvedCall();
    }

    public void SetArrowParent(Transform parent)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.SetParent);

    B3:
        UnresolvedCall();
    }

    public void SetCircleOffset(Vector2 offset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B6:
        UnresolvedCall();
    }

    public void SetupArrow(UIPartsTutorialCursor.ArrowDirection direction, Vector2 offset)
    {
        if (x0 == 0) goto B2;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(Sekai.UIPartsTutorialCursor.UpdateView);

    B2:
        UnresolvedCall();
    }

    public void SetupBalloon(TutorialManager.NavigatinType navigatin, Vector2 offset)
    {
        if (x0 == 0) goto B2;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(Sekai.UIPartsTutorialCursor.UpdateView);

    B2:
        UnresolvedCall();
    }

    public void SetupBalloon(UIPartsTutorialCursor.BalloonDirection direction, string balloonText, Vector2 offset)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(Sekai.UIPartsTutorialCursor.UpdateView);

    B2:
        UnresolvedCall();
    }

    public void SetupCusrorOnly()
    {
        TailCall(Sekai.UIPartsTutorialCursor.UpdateView);
    }

    private void UpdateView()
    {
        // Generated implementations: 1, 52 bytes total.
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
        if (x0 == 0) goto B109;
        _ = UnityEngine.ParticleSystem.main;
        if (w8 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #2
        if (ArmCondition.NE) goto B297;
        if (x0 == 0) goto B112;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B115;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B117;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B120;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B297;

    B11:
        if (x0 == 0) goto B110;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B113;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B118;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B121;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B123;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B124;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.NE) goto B297;
        if (x0 == 0) goto B128;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B132;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B136;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B138;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B140;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B142;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #6
        if (ArmCondition.HS) goto B27;
        if ((w9 & (1UL << 0)) == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B158;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B159;
        UnityEngine.ParticleSystem.MainModule.set_duration(/* … */);
        UnityEngine.ParticleSystem.MinMaxCurve.op_Implicit(/* … */);
        UnityEngine.ParticleSystem.MainModule.set_startDelay(/* … */);
        // cmp w8, #1
        if (ArmCondition.LE) goto B290;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B294;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B295;
        // cmp w8, #5
        if (ArmCondition.NE) goto B298;
        if (x0 == 0) goto B164;
        UnresolvedCall();
        if (x0 != 0) goto B105;
        UnresolvedCall();
        goto B267;

    B31:
        if (x0 == 0) goto B111;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B114;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B116;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B119;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B122;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.NE) goto B46;
        if (x0 == 0) goto B126;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B129;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B134;
        UnresolvedCall();
        UnityEngine.ParticleSystem.MainModule.set_duration(/* … */);
        UnityEngine.ParticleSystem.MinMaxCurve.op_Implicit(/* … */);
        UnityEngine.ParticleSystem.MainModule.set_startDelay(/* … */);
        goto B46;

    B42:
        if (x0 == 0) goto B127;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B130;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B135;
        UnresolvedCall();
        UnityEngine.ParticleSystem.MainModule.set_duration(/* … */);
        UnityEngine.ParticleSystem.MinMaxCurve.op_Implicit(/* … */);
        UnityEngine.ParticleSystem.MainModule.set_startDelay(/* … */);

    B46:
        if (x0 == 0) goto B125;
        TweenBase.Refresh(/* … */);
        goto B297;

    B48:
        if (x0 == 0) goto B131;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B133;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B137;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B139;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B141;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B143;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B144;
        CallIndirect(x9);
        if (x0 == 0) goto B145;
        CallIndirect(x9);
        if (x0 == 0) goto B146;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B147;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B148;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x21 == 0) goto B149;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        // cmp w8, #2
        if (ArmCondition.LS) goto B70;
        // cmp w10, #2
        if (ArmCondition.HI) goto B287;
        if (x0 == 0) goto B160;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B161;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B162;
        UnresolvedCall();
        if (x8 == 0) goto B163;
        UnityEngine.ParticleSystem.MainModule.set_duration(/* … */);
        UnityEngine.ParticleSystem.MinMaxCurve.op_Implicit(/* … */);
        UnityEngine.ParticleSystem.MainModule.set_startDelay(/* … */);
        // cmp w8, #2
        if (ArmCondition.LE) goto B285;
        goto B288;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B153;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CP.LogUtility.LogError(/* … */);
        goto B297;

    B70:
        if (x0 == 0) goto B154;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B155;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B156;
        UnresolvedCall();
        if (x8 == 0) goto B157;
        UnityEngine.ParticleSystem.MainModule.set_duration(/* … */);
        UnityEngine.ParticleSystem.MinMaxCurve.op_Implicit(/* … */);
        UnityEngine.ParticleSystem.MainModule.set_startDelay(/* … */);
        // cmp w8, #2
        if (ArmCondition.GT) goto B288;

    B285:
        if (w8 == 0) goto B86;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B85;
        goto B88;

    B287:
        // cmp w8, #2
        if (ArmCondition.LE) goto B285;

    B288:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B86;
        // cmp w8, #5
        if (ArmCondition.NE) goto B88;

    B85:
        goto B87;

    B86:

    B87:

    B88:
        if (x0 == 0) goto B150;
        TweenBase.Refresh(/* … */);
        if (x0 == 0) goto B151;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B152;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        goto B297;

    B290:
        if (w8 == 0) goto B296;
        // cmp w8, #1
        if (ArmCondition.NE) goto B298;
        if (x0 == 0) goto B165;
        UnresolvedCall();
        if (x0 == 0) goto B169;
        goto B106;

    B294:
        if (x0 == 0) goto B166;
        UnresolvedCall();
        if (x0 != 0) goto B105;
        UnresolvedCall();
        goto B267;

    B295:
        if (x0 == 0) goto B167;
        UnresolvedCall();
        if (x0 != 0) goto B105;
        UnresolvedCall();
        goto B267;

    B296:
        if (x0 == 0) goto B168;
        UnresolvedCall();
        if (x0 == 0) goto B170;

    B105:

    B106:

    B107:
        TweenBase.Refresh(/* … */);

    B297:
        return;

    B298:
        if (x0 != 0) goto B107;
        UnresolvedCall();
        goto B267;

    B109:
        UnresolvedCall();
        goto B267;

    B110:
        UnresolvedCall();
        goto B267;

    B111:
        UnresolvedCall();
        goto B267;

    B112:
        UnresolvedCall();
        goto B267;

    B113:
        UnresolvedCall();
        goto B267;

    B114:
        UnresolvedCall();
        goto B267;

    B115:
        UnresolvedCall();
        goto B267;

    B116:
        UnresolvedCall();
        goto B267;

    B117:
        UnresolvedCall();
        goto B267;

    B118:
        UnresolvedCall();
        goto B267;

    B119:
        UnresolvedCall();
        goto B267;

    B120:
        UnresolvedCall();
        goto B267;

    B121:
        UnresolvedCall();
        goto B267;

    B122:
        UnresolvedCall();
        goto B267;

    B123:
        UnresolvedCall();
        goto B267;

    B124:
        UnresolvedCall();
        goto B267;

    B125:
        UnresolvedCall();
        goto B267;

    B126:
        UnresolvedCall();
        goto B267;

    B127:
        UnresolvedCall();
        goto B267;

    B128:
        UnresolvedCall();
        goto B267;

    B129:
        UnresolvedCall();
        goto B267;

    B130:
        UnresolvedCall();
        goto B267;

    B131:
        UnresolvedCall();
        goto B267;

    B132:
        UnresolvedCall();
        goto B267;

    B133:
        UnresolvedCall();
        goto B267;

    B134:
        UnresolvedCall();
        goto B267;

    B135:
        UnresolvedCall();
        goto B267;

    B136:
        UnresolvedCall();
        goto B267;

    B137:
        UnresolvedCall();
        goto B267;

    B138:
        UnresolvedCall();
        goto B267;

    B139:
        UnresolvedCall();
        goto B267;

    B140:
        UnresolvedCall();
        goto B267;

    B141:
        UnresolvedCall();
        goto B267;

    B142:
        UnresolvedCall();
        goto B267;

    B143:
        UnresolvedCall();
        goto B267;

    B144:
        UnresolvedCall();
        goto B267;

    B145:
        UnresolvedCall();
        goto B267;

    B146:
        UnresolvedCall();
        goto B267;

    B147:
        UnresolvedCall();
        goto B267;

    B148:
        UnresolvedCall();
        goto B267;

    B149:
        UnresolvedCall();
        goto B267;

    B150:
        UnresolvedCall();
        goto B267;

    B151:
        UnresolvedCall();
        goto B267;

    B152:
        UnresolvedCall();
        goto B267;

    B153:
        UnresolvedCall();
        goto B267;

    B154:
        UnresolvedCall();
        goto B267;

    B155:
        UnresolvedCall();
        goto B267;

    B156:
        UnresolvedCall();
        goto B267;

    B157:
        UnresolvedCall();
        goto B267;

    B158:
        UnresolvedCall();
        goto B267;

    B159:
        UnresolvedCall();
        goto B267;

    B160:
        UnresolvedCall();
        goto B267;

    B161:
        UnresolvedCall();
        goto B267;

    B162:
        UnresolvedCall();
        goto B267;

    B163:
        UnresolvedCall();
        goto B267;

    B164:
        UnresolvedCall();
        goto B267;

    B165:
        UnresolvedCall();
        goto B267;

    B166:
        UnresolvedCall();
        goto B267;

    B167:
        UnresolvedCall();
        goto B267;

    B168:
        UnresolvedCall();
        goto B267;

    B169:
        UnresolvedCall();
        goto B267;

    B170:
        UnresolvedCall();
        goto B267;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;
        goto B261;

    B261:
        // cmp w1, #1
        if (ArmCondition.NE) goto B268;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B266;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B265;
        UnresolvedCall();

    B265:
        CP.LogUtility.LogException(/* … */);
        goto B297;

    B266:
        UnresolvedCall();
        UnresolvedCall();

    B267:
        UnresolvedCall();

    B268:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_EnableParticle()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B3:
        UnresolvedCall();
    }

    public void set_EnableParticle(bool value)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
