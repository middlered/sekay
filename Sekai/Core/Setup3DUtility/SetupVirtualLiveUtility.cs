// Sekai.Core.Setup3DUtility.SetupVirtualLiveUtility
namespace Sekai.Core.Setup3DUtility;

class SetupVirtualLiveUtility
{
    public static void MuteMVPerformTracks(List<PlayableDirector> playableDirectors, MainCamera mainCamera, ReadOnlyCollection<string> postEffectTrackNames)
    {
        if ((w8 & (1UL << 0)) != 0) goto B122;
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

    B122:
        if (x0 == 0) goto B101;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B4:
        UnresolvedCall();

    B5:
        CallIndirect(x8);

    B6:
        if (x21 != 0) goto B99;

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B93;
        if ((w9 & (1UL << 0)) != 0) goto B124;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B124:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B96;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.HS) goto B18;

    B16:
        if (w8 != 0) goto B20;
        goto B19;

    B18:
        // cmp x9, x8
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B93;
        if (x21 == 0) goto B98;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (x0 == 0) goto B97;
        if (x9 == 0) goto B126;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B126:
        UnresolvedCall();
        goto B127;

    B28:

    B127:
        CallIndirect(x9);
        if (x0 != 0) goto B33;

    B30:
        UnresolvedCall();
        goto B100;

    B31:

    B32:
        if (x21 == 0) goto B30;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B69;
        if (x21 == 0) goto B76;
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);
        if (x0 == 0) goto B32;
        // cmp w11, w10
        if (ArmCondition.LO) goto B58;
        // cmp x9, x8
        if (ArmCondition.NE) goto B58;
        if (x8 == 0) goto B77;
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B58;
        if (x19 == 0) goto B78;

    B56:
        _ = System.Collections.ObjectModel.ReadOnlyCollection<__Il2CppFullySharedGenericType>.Count;
        // cmp w22, w0
        if (ArmCondition.GE) goto B58;
        _ = UnityEngine.Object.name;
        System.Collections.ObjectModel.ReadOnlyCollection<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.op_Inequality(/* … */);
        goto B56;

    B58:
        // cmp w9, w11
        if (ArmCondition.LO) goto B60;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B31;

    B60:
        // cmp w9, w11
        if (ArmCondition.LO) goto B62;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B31;

    B62:
        // cmp w9, w11
        if (ArmCondition.LO) goto B64;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B31;

    B64:
        // cmp w9, w11
        if (ArmCondition.LO) goto B66;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B31;

    B66:
        // cmp w9, w11
        if (ArmCondition.LO) goto B130;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B31;

    B130:
        // cmp w9, w11
        if (ArmCondition.LO) goto B133;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B31;

    B133:
        // cmp w9, w11
        if (ArmCondition.LO) goto B135;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B31;

    B135:
        // cmp w9, w11
        if (ArmCondition.LO) goto B138;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B31;

    B138:
        // cmp w9, w11
        if (ArmCondition.LO) goto B140;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B31;

    B140:
        // cmp w9, w11
        if (ArmCondition.LO) goto B32;
        // cmp x8, x10
        if (ArmCondition.NE) goto B32;
        goto B31;

    B69:
        if (x22 == 0) goto B6;

    B70:
        if (x9 == 0) goto B4;

    B72:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B75;
        if (ArmCondition.NE) goto B72;
        goto B4;

    B75:
        goto B5;

    B76:
        UnresolvedCall();
        goto B100;

    B77:
        UnresolvedCall();
        goto B100;

    B78:
        UnresolvedCall();
        goto B100;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;

    B90:
        // cmp w21, #1
        if (ArmCondition.NE) goto B103;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B70;
        goto B6;

    B93:

    B94:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B102;
        return;

    B96:
        UnresolvedCall();
        goto B100;

    B97:
        UnresolvedCall();
        goto B100;

    B98:
        UnresolvedCall();
        goto B100;

    B99:
        UnresolvedCall();

    B100:

    B101:
        UnresolvedCall();

    B102:
        UnresolvedCall();

    B103:
        UnresolvedCall();
        goto B116;
        goto B115;
        goto B115;
        goto B115;
        goto B115;
        goto B115;
        goto B115;
        goto B115;
        goto B115;
        goto B115;
        goto B115;
        goto B115;

    B115:

    B116:
        // cmp w21, #1
        if (ArmCondition.NE) goto B119;
        UnresolvedCall();
        UnresolvedCall();
        goto B94;

    B119:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
