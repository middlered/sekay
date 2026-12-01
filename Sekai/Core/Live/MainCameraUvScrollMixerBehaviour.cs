// Sekai.Core.Live.MainCameraUvScrollMixerBehaviour
namespace Sekai.Core.Live;

class MainCameraUvScrollMixerBehaviour
{
    public MainCameraUvScrollMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.PostEffectMixerBehaviourBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>..ctor);
    }

    protected override void DisablePostEffect(IPostEffect target, MainCameraUvScrollParamType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B4;
        return;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B26;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        TailJumpIndirect(x3);

    B26:
        UnresolvedCall();
    }

    protected override void OnSetupClip(TimelineClip[] clips)
    {
        // Generated implementations: 2, 48 bytes total.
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

    B2:
        if (x19 == 0) goto B17;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup);

    B17:
        TailCall(Unresolved);

    B18:
        UnresolvedCall();
    }

    protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, MainCameraUvScrollParamType paramType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 31)) != 0) goto B30;
        if (x8 == 0) goto B30;
        // cmp w9, w20
        if (ArmCondition.LE) goto B30;
        if (w21 != 0) goto B30;
        if (x22 == 0) goto B27;
        if (x0 == 0) goto B27;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x19 == 0) goto B27;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if (x0 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B27;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B29;

    B26:
        CallIndirect(x8);
        if (x0 != 0) goto B21;

    B27:
        UnresolvedCall();

    B28:

    B29:
        CallIndirect(x8);

    B30:
        return;
    }

}
