// Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerOptionDialog
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicScoreMakerOptionDialog
{
    public MusicScoreMakerOptionDialog()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void ApplyData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B7:
        if (x8 != 0) goto B11;
        goto B22;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B22;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B13:
        if (x8 != 0) goto B17;
        goto B22;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B16:
        UnresolvedCall();
        if (x8 == 0) goto B22;

    B17:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SaveSettingData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ToolWindowChildScaleChangedEvent>(/* … */);
        if (x20 == 0) goto B22;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.RefreshNoteDrawingOrderEvent>(/* … */);
        if (x20 == 0) goto B22;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B20:
        if (w8 != 0) goto B5;
        goto B4;

    B22:
        UnresolvedCall();
    }

    private void ClearChildObjects(Transform parent)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (x19 == 0) goto B14;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.MI) goto B13;
        goto B10;

    B9:
        UnityEngine.Object.Destroy(/* … */);
        // cmp w20, #0
        if (ArmCondition.LE) goto B13;

    B10:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B9;
        UnresolvedCall();
        goto B9;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void ClearEventListeners(GameObject gameObject)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x19 == 0) goto B26;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B14;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B11:
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);

    B14:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B21;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B18:
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);

    B21:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        goto B25;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B25:
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

    private void CreateUIComponents()
    {
        // Generated implementations: 50, 10144 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicScoreMaker.Ingame.Views.MusicScoreMakerOptionDialog.ClearChildObjects(/* … */);
        if (x19 == 0) goto B421;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x19 == 0) goto B421;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        if (x19 == 0) goto B421;
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);
        goto B17;

    B16:

    B17:
        if (x0 == 0) goto B421;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B421;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x28 == 0) goto B421;
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x24 == 0) goto B28;
        if (w8 == 0) goto B31;

    B26:
        if (x4 != 0) goto B35;
        goto B32;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B31:
        UnresolvedCall();
        if (x4 != 0) goto B35;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateSlider(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B37:
        if (w8 == 0) goto B42;

    B38:
        if (x8 != 0) goto B43;
        goto B421;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B42:
        UnresolvedCall();
        if (x8 == 0) goto B421;

    B43:
        if (w8 == 0) goto B48;
        if (x24 == 0) goto B49;

    B45:
        if (w8 == 0) goto B52;

    B46:
        if (x4 != 0) goto B56;
        goto B53;

    B48:
        UnresolvedCall();
        if (x24 != 0) goto B45;

    B49:
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B46;

    B52:
        UnresolvedCall();
        if (x4 != 0) goto B56;

    B53:
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B56:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateSlider(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B61;
        if ((w8 & (1UL << 0)) == 0) goto B62;

    B58:
        if (w8 == 0) goto B63;

    B59:
        if (x8 != 0) goto B64;
        goto B421;

    B61:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B58;

    B62:
        UnresolvedCall();
        if (w8 != 0) goto B59;

    B63:
        UnresolvedCall();
        if (x8 == 0) goto B421;

    B64:
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        if (x24 == 0) goto B70;
        if (w8 == 0) goto B73;

    B68:
        if (x25 != 0) goto B77;
        goto B74;

    B70:
        if (w9 != 0) goto B72;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B68;

    B73:
        UnresolvedCall();
        if (x25 != 0) goto B77;

    B74:
        if (w9 != 0) goto B76;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B77:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateSlider(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B82;
        if (x24 == 0) goto B83;

    B79:
        if (w8 == 0) goto B86;

    B80:
        if (x25 != 0) goto B90;
        goto B87;

    B82:
        UnresolvedCall();
        if (x24 != 0) goto B79;

    B83:
        if (w9 != 0) goto B85;
        UnresolvedCall();

    B85:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B80;

    B86:
        UnresolvedCall();
        if (x25 != 0) goto B90;

    B87:
        if (w9 != 0) goto B89;
        UnresolvedCall();

    B89:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B90:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateSlider(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B95;
        if (x24 == 0) goto B96;

    B92:
        if (w8 == 0) goto B99;

    B93:
        if (x25 != 0) goto B103;
        goto B100;

    B95:
        UnresolvedCall();
        if (x24 != 0) goto B92;

    B96:
        if (w9 != 0) goto B98;
        UnresolvedCall();

    B98:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B93;

    B99:
        UnresolvedCall();
        if (x25 != 0) goto B103;

    B100:
        if (w9 != 0) goto B102;
        UnresolvedCall();

    B102:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B103:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateSlider(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B108;
        if (x24 == 0) goto B109;

    B105:
        if (w8 == 0) goto B112;

    B106:
        if (x25 != 0) goto B116;
        goto B113;

    B108:
        UnresolvedCall();
        if (x24 != 0) goto B105;

    B109:
        if (w9 != 0) goto B111;
        UnresolvedCall();

    B111:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B106;

    B112:
        UnresolvedCall();
        if (x25 != 0) goto B116;

    B113:
        if (w9 != 0) goto B115;
        UnresolvedCall();

    B115:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B116:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateSlider(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B121;
        if ((w8 & (1UL << 0)) == 0) goto B122;

    B118:
        if (w8 == 0) goto B123;

    B119:
        // cmp w8, #1
        if (ArmCondition.GE) goto B124;
        goto B156;

    B121:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B118;

    B122:
        UnresolvedCall();
        if (w8 != 0) goto B119;

    B123:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B156;

    B124:
        if ((w8 & (1UL << 0)) != 0) goto B126;
        UnresolvedCall();

    B126:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B128;
        UnresolvedCall();

    B128:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B130;

    B129:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B130:
        if (w8 == 0) goto B135;
        if ((w8 & (1UL << 0)) == 0) goto B136;

    B132:
        if (w8 == 0) goto B137;

    B133:
        // cmp w21, w8
        if (ArmCondition.LT) goto B138;
        goto B140;

    B135:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B132;

    B136:
        UnresolvedCall();
        if (w8 != 0) goto B133;

    B137:
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.GE) goto B140;

    B138:
        UnresolvedCall();
        System.String.Format(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B129;
        UnresolvedCall();
        goto B129;

    B140:
        if ((w8 & (1UL << 0)) != 0) goto B142;
        UnresolvedCall();

    B142:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B144;
        UnresolvedCall();

    B144:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B146;

    B145:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B146:
        if (w8 == 0) goto B151;
        if ((w8 & (1UL << 0)) == 0) goto B152;

    B148:
        if (w8 == 0) goto B153;

    B149:
        // cmp w21, w8
        if (ArmCondition.LT) goto B154;
        goto B156;

    B151:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B148;

    B152:
        UnresolvedCall();
        if (w8 != 0) goto B149;

    B153:
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.GE) goto B156;

    B154:
        UnresolvedCall();
        System.String.Format(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B145;
        UnresolvedCall();
        goto B145;

    B156:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B158;
        UnresolvedCall();

    B158:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B421;
        UnresolvedCall();
        if (x0 == 0) goto B429;
        if (w8 == 0) goto B428;
        UnresolvedCall();
        if (w8 == 0) goto B166;
        if (x24 == 0) goto B167;

    B163:
        if (w8 == 0) goto B170;

    B164:
        if (x4 != 0) goto B174;
        goto B171;

    B166:
        UnresolvedCall();
        if (x24 != 0) goto B163;

    B167:
        if (w9 != 0) goto B169;
        UnresolvedCall();

    B169:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B164;

    B170:
        UnresolvedCall();
        if (x4 != 0) goto B174;

    B171:
        if (w9 != 0) goto B173;
        UnresolvedCall();

    B173:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B174:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateSlider(/* … */);
        if (x0 == 0) goto B176;
        UnresolvedCall();
        if (x0 == 0) goto B429;

    B176:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B428;
        UnresolvedCall();
        if (w8 != 0) goto B179;
        UnresolvedCall();

    B179:
        if (x24 == 0) goto B183;
        if (w8 == 0) goto B186;

    B181:
        if (x25 != 0) goto B190;
        goto B187;

    B183:
        if (w9 != 0) goto B185;
        UnresolvedCall();

    B185:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B181;

    B186:
        UnresolvedCall();
        if (x25 != 0) goto B190;

    B187:
        if (w9 != 0) goto B189;
        UnresolvedCall();

    B189:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B190:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateSlider(/* … */);
        if (x0 == 0) goto B192;
        UnresolvedCall();
        if (x0 == 0) goto B429;

    B192:
        // cmp w8, #2
        if (ArmCondition.LS) goto B428;
        UnresolvedCall();
        if (w8 != 0) goto B195;
        UnresolvedCall();

    B195:
        if (x24 == 0) goto B199;
        if (w8 == 0) goto B202;

    B197:
        if (x25 != 0) goto B206;
        goto B203;

    B199:
        if (w9 != 0) goto B201;
        UnresolvedCall();

    B201:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B197;

    B202:
        UnresolvedCall();
        if (x25 != 0) goto B206;

    B203:
        if (w9 != 0) goto B205;
        UnresolvedCall();

    B205:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B206:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateSlider(/* … */);
        if (x0 == 0) goto B208;
        UnresolvedCall();
        if (x0 == 0) goto B429;

    B208:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B428;
        UnresolvedCall();
        if (w8 == 0) goto B214;
        if (x24 == 0) goto B215;

    B211:
        if (w8 == 0) goto B218;

    B212:
        if (x25 != 0) goto B222;
        goto B219;

    B214:
        UnresolvedCall();
        if (x24 != 0) goto B211;

    B215:
        if (w9 != 0) goto B217;
        UnresolvedCall();

    B217:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B212;

    B218:
        UnresolvedCall();
        if (x25 != 0) goto B222;

    B219:
        if (w9 != 0) goto B221;
        UnresolvedCall();

    B221:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B222:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateSlider(/* … */);
        if (x0 == 0) goto B224;
        UnresolvedCall();
        if (x0 == 0) goto B429;

    B224:
        // cmp w8, #4
        if (ArmCondition.LS) goto B428;
        UnresolvedCall();
        if (w8 == 0) goto B246;
        if (x23 == 0) goto B247;

    B227:
        if (w8 == 0) goto B250;

    B228:
        if (x24 == 0) goto B251;

    B229:
        if ((w8 & (1UL << 0)) != 0) goto B231;

    B230:
        UnresolvedCall();

    B231:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B429;
        // cmp w8, #5
        if (ArmCondition.LS) goto B428;
        UnresolvedCall();
        if (w8 == 0) goto B255;
        if (x23 == 0) goto B256;

    B235:
        if (w8 == 0) goto B259;

    B236:
        if (x24 == 0) goto B260;

    B237:
        if ((w8 & (1UL << 0)) != 0) goto B239;

    B238:
        UnresolvedCall();

    B239:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B429;
        // cmp w8, #6
        if (ArmCondition.LS) goto B428;
        UnresolvedCall();
        if (w8 == 0) goto B264;
        if (x23 == 0) goto B265;

    B243:
        if (w8 == 0) goto B268;

    B244:
        if (x24 != 0) goto B272;
        goto B269;

    B246:
        UnresolvedCall();
        if (x23 != 0) goto B227;

    B247:
        if (w9 != 0) goto B249;
        UnresolvedCall();

    B249:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B228;

    B250:
        UnresolvedCall();
        if (x24 != 0) goto B229;

    B251:
        if (w9 != 0) goto B253;
        UnresolvedCall();

    B253:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B230;
        goto B231;

    B255:
        UnresolvedCall();
        if (x23 != 0) goto B235;

    B256:
        if (w9 != 0) goto B258;
        UnresolvedCall();

    B258:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B236;

    B259:
        UnresolvedCall();
        if (x24 != 0) goto B237;

    B260:
        if (w9 != 0) goto B262;
        UnresolvedCall();

    B262:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B238;
        goto B239;

    B264:
        UnresolvedCall();
        if (x23 != 0) goto B243;

    B265:
        if (w9 != 0) goto B267;
        UnresolvedCall();

    B267:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B244;

    B268:
        UnresolvedCall();
        if (x24 != 0) goto B272;

    B269:
        if (w9 != 0) goto B271;
        UnresolvedCall();

    B271:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B272:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateCheckBox(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B274;
        UnresolvedCall();

    B274:
        if (x24 == 0) goto B278;
        if (w8 == 0) goto B281;

    B276:
        if (x25 != 0) goto B285;
        goto B282;

    B278:
        if (w9 != 0) goto B280;
        UnresolvedCall();

    B280:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B276;

    B281:
        UnresolvedCall();
        if (x25 != 0) goto B285;

    B282:
        if (w9 != 0) goto B284;
        UnresolvedCall();

    B284:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B285:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateSlider(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B287;
        UnresolvedCall();

    B287:
        if (x24 == 0) goto B291;
        if (w8 == 0) goto B294;

    B289:
        if (x25 != 0) goto B298;
        goto B295;

    B291:
        if (w9 != 0) goto B293;
        UnresolvedCall();

    B293:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B289;

    B294:
        UnresolvedCall();
        if (x25 != 0) goto B298;

    B295:
        if (w9 != 0) goto B297;
        UnresolvedCall();

    B297:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B298:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateSlider(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B300;
        UnresolvedCall();

    B300:
        if (x24 == 0) goto B304;
        if (w8 == 0) goto B307;

    B302:
        if (x25 != 0) goto B311;
        goto B308;

    B304:
        if (w9 != 0) goto B306;
        UnresolvedCall();

    B306:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B302;

    B307:
        UnresolvedCall();
        if (x25 != 0) goto B311;

    B308:
        if (w9 != 0) goto B310;
        UnresolvedCall();

    B310:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B311:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateSlider(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B316;
        if (x23 == 0) goto B317;

    B313:
        if (w8 == 0) goto B320;

    B314:
        if (x24 != 0) goto B324;
        goto B321;

    B316:
        UnresolvedCall();
        if (x23 != 0) goto B313;

    B317:
        if (w9 != 0) goto B319;
        UnresolvedCall();

    B319:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B314;

    B320:
        UnresolvedCall();
        if (x24 != 0) goto B324;

    B321:
        if (w9 != 0) goto B323;
        UnresolvedCall();

    B323:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B324:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateCheckBox(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B329;
        if (x24 == 0) goto B330;

    B326:
        if (w8 == 0) goto B333;

    B327:
        if (x25 != 0) goto B337;
        goto B334;

    B329:
        UnresolvedCall();
        if (x24 != 0) goto B326;

    B330:
        if (w9 != 0) goto B332;
        UnresolvedCall();

    B332:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B327;

    B333:
        UnresolvedCall();
        if (x25 != 0) goto B337;

    B334:
        if (w9 != 0) goto B336;
        UnresolvedCall();

    B336:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B337:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateSlider(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateText(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B342;
        if (x23 == 0) goto B343;

    B339:
        if (w8 == 0) goto B346;

    B340:
        if (x24 != 0) goto B350;
        goto B347;

    B342:
        UnresolvedCall();
        if (x23 != 0) goto B339;

    B343:
        if (w9 != 0) goto B345;
        UnresolvedCall();

    B345:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B340;

    B346:
        UnresolvedCall();
        if (x24 != 0) goto B350;

    B347:
        if (w9 != 0) goto B349;
        UnresolvedCall();

    B349:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B350:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateCheckBox(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B355;
        if (x24 == 0) goto B356;

    B352:
        if (w8 == 0) goto B359;

    B353:
        if (x25 != 0) goto B363;
        goto B360;

    B355:
        UnresolvedCall();
        if (x24 != 0) goto B352;

    B356:
        if (w9 != 0) goto B358;
        UnresolvedCall();

    B358:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B353;

    B359:
        UnresolvedCall();
        if (x25 != 0) goto B363;

    B360:
        if (w9 != 0) goto B362;
        UnresolvedCall();

    B362:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B363:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateSlider(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateText(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B368;
        if (x23 == 0) goto B369;

    B365:
        if (w8 == 0) goto B372;

    B366:
        if (x24 != 0) goto B376;
        goto B373;

    B368:
        UnresolvedCall();
        if (x23 != 0) goto B365;

    B369:
        if (w9 != 0) goto B371;
        UnresolvedCall();

    B371:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B366;

    B372:
        UnresolvedCall();
        if (x24 != 0) goto B376;

    B373:
        if (w9 != 0) goto B375;
        UnresolvedCall();

    B375:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B376:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateCheckBox(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B381;
        if (x23 == 0) goto B382;

    B378:
        if (w8 == 0) goto B385;

    B379:
        if (x24 != 0) goto B389;
        goto B386;

    B381:
        UnresolvedCall();
        if (x23 != 0) goto B378;

    B382:
        if (w9 != 0) goto B384;
        UnresolvedCall();

    B384:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B379;

    B385:
        UnresolvedCall();
        if (x24 != 0) goto B389;

    B386:
        if (w9 != 0) goto B388;
        UnresolvedCall();

    B388:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B389:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateCheckBox(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B394;
        if (x23 == 0) goto B395;

    B391:
        if (w8 == 0) goto B398;

    B392:
        if (x24 != 0) goto B402;
        goto B399;

    B394:
        UnresolvedCall();
        if (x23 != 0) goto B391;

    B395:
        if (w9 != 0) goto B397;
        UnresolvedCall();

    B397:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B392;

    B398:
        UnresolvedCall();
        if (x24 != 0) goto B402;

    B399:
        if (w9 != 0) goto B401;
        UnresolvedCall();

    B401:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B402:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateCheckBox(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateText(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B423;
        if (x23 == 0) goto B424;

    B404:
        if (w8 == 0) goto B427;

    B405:
        if (x24 != 0) goto B409;
        if (w9 != 0) goto B408;
        UnresolvedCall();

    B408:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B409:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateCheckBox(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateText(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        UnresolvedCall();
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateText(/* … */);
        if (x21 == 0) goto B421;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateButton(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B412;
        UnresolvedCall();

    B412:
        if (x23 != 0) goto B416;
        if (w9 != 0) goto B415;
        UnresolvedCall();

    B415:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B416:
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateButton(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        MusicScoreMaker.Ingame.Views.UIElementInfoFactory.CreateButton(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B421;

    B418:
        // cmp x20, x9
        if (ArmCondition.GE) goto B422;
        if (x0 == 0) goto B421;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerOptionUIBuilder.CreateUIElement(/* … */);
        if (x8 != 0) goto B418;

    B421:
        UnresolvedCall();

    B422:
        return;

    B423:
        UnresolvedCall();
        if (x23 != 0) goto B404;

    B424:
        if (w9 != 0) goto B426;
        UnresolvedCall();

    B426:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B405;

    B427:
        UnresolvedCall();
        goto B405;

    B428:
        UnresolvedCall();

    B429:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClearClipboardButtonClicked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.Instance;
        if (x0 == 0) goto B5;
        MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.ClearAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ClearClipboardCacheEvent>(/* … */);
        if (x21 == 0) goto B5;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        MusicScoreMaker.Ingame.Views.MusicScoreMakerOptionDialog.ApplyData(/* … */);
        TailJumpIndirect(x2);
    }

    private void OnDestroy()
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
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B4:
        if (w8 == 0) goto B19;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerOptionDialog.ClearEventListeners(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B4;

    B19:
        UnresolvedCall();
        goto B5;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (x20 == 0) goto B127;
        UnresolvedCall();
        if (w0 == 0) goto B27;
        // cmp w2, #1
        if (ArmCondition.LT) goto B25;
        System.Array.Clear(/* … */);

    B25:
        if (x0 != 0) goto B28;
        goto B47;

    B27:
        if (x0 == 0) goto B47;

    B28:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x20 == 0) goto B122;
        if (x0 == 0) goto B123;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        goto B29;

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B42:
        if (x20 == 0) goto B127;
        UnresolvedCall();
        if (w0 == 0) goto B46;
        // cmp w2, #1
        if (ArmCondition.LT) goto B47;
        System.Array.Clear(/* … */);
        goto B47;

    B46:

    B47:
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B49:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if (x20 == 0) goto B124;
        if (x0 == 0) goto B125;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        goto B49;

    B61:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B62:
        if (x20 == 0) goto B127;
        UnresolvedCall();
        if (w0 == 0) goto B68;
        // cmp w2, #1
        if (ArmCondition.LT) goto B66;
        System.Array.Clear(/* … */);

    B66:
        if (x0 != 0) goto B69;
        goto B116;

    B68:
        if (x0 == 0) goto B116;

    B69:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B70:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B110;
        if ((w9 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B75;
        goto B76;

    B74:
        if ((w9 & (1UL << 0)) != 0) goto B76;

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B80;
        goto B81;

    B79:
        if ((w9 & (1UL << 0)) != 0) goto B81;

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B120;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B83:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B95;
        if ((w9 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B88;
        goto B89;

    B87:
        if ((w9 & (1UL << 0)) != 0) goto B89;

    B88:
        UnresolvedCall();

    B89:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B83;
        if (x20 == 0) goto B100;
        if (x0 == 0) goto B101;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        goto B83;

    B95:

    B96:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B121;
        // cmp w22, #0xf
        if (ArmCondition.EQ) goto B70;
        if (w22 == 0) goto B70;
        goto B111;

    B100:
        UnresolvedCall();
        goto B126;

    B101:
        UnresolvedCall();
        goto B126;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;

    B108:
        // cmp w1, #1
        if (ArmCondition.NE) goto B128;
        UnresolvedCall();
        UnresolvedCall();
        goto B96;

    B110:

    B111:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B170;

    B112:
        // cmp w22, #0x13
        if (ArmCondition.EQ) goto B114;
        if (w22 != 0) goto B119;

    B114:
        if (x0 == 0) goto B127;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B116:
        if (x0 == 0) goto B127;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B119;

    B119:
        return;

    B120:
        UnresolvedCall();
        goto B126;

    B121:
        UnresolvedCall();
        goto B126;

    B122:
        UnresolvedCall();
        goto B126;

    B123:
        UnresolvedCall();
        goto B126;

    B124:
        UnresolvedCall();
        goto B126;

    B125:
        UnresolvedCall();

    B126:

    B127:
        UnresolvedCall();

    B128:
        UnresolvedCall();
        goto B144;
        goto B158;
        goto B158;
        goto B163;
        goto B168;
        goto B158;
        goto B163;
        goto B163;
        goto B163;
        goto B168;
        goto B168;
        goto B168;
        goto B154;
        goto B143;
        goto B154;

    B143:

    B144:
        goto B154;
        goto B158;
        goto B154;
        goto B158;
        goto B163;
        goto B168;
        goto B163;
        goto B168;
        goto B158;
        goto B154;

    B154:
        // cmp w1, #1
        if (ArmCondition.NE) goto B157;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B112;
        goto B170;

    B157:
        UnresolvedCall();
        goto B172;

    B158:
        // cmp w1, #1
        if (ArmCondition.NE) goto B162;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        goto B170;

    B162:
        UnresolvedCall();
        goto B172;

    B163:
        // cmp w1, #1
        if (ArmCondition.NE) goto B167;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B62;
        goto B170;

    B167:
        UnresolvedCall();
        goto B172;

    B168:
        // cmp w1, #1
        if (ArmCondition.NE) goto B171;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B42;

    B170:
        UnresolvedCall();

    B171:
        UnresolvedCall();

    B172:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RebuildUI()
    {
        if (x0 == 0) goto B2;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerOptionUIBuilder.ClearElements(/* … */);

    B2:
        MusicScoreMaker.Ingame.Views.MusicScoreMakerOptionDialog.CreateUIComponents(/* … */);
        return;
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x8 != 0) goto B10;
        goto B25;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B25;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B12:
        if (x8 != 0) goto B16;
        goto B25;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B15:
        UnresolvedCall();
        if (x8 == 0) goto B25;

    B16:
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        MusicScoreMaker.Ingame.Views.MusicScoreMakerOptionDialog.CreateUIComponents(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Views.MusicScoreMakerOptionUIBuilder>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B25:
        UnresolvedCall();
    }

}
