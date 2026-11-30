// Sekai.Core.SekaiCameraAspect
namespace Sekai.Core;

class SekaiCameraAspect
{
    static SekaiCameraAspect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static float CalculateInvertVerticalFov(float currentFov)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B3:
        if (w8 == 0) goto B11;

    B4:
        _ = Core.SekaiCameraAspect.CurrentAspect;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B12;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = Core.SekaiCameraAspect.CurrentAspect;
        TailCall(CP.CameraAspectUtility.CalculateFOV);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        _ = Core.SekaiCameraAspect.CurrentAspect;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B5;

    B12:
        return Result();
    }

    public static float CalculateVerticalFov(float currentFov)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B3:
        if (w8 == 0) goto B11;

    B4:
        _ = Core.SekaiCameraAspect.CurrentAspect;
        // fcmp s0, s9
        if (ArmCondition.PL) goto B12;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = Core.SekaiCameraAspect.CurrentAspect;
        TailCall(CP.CameraAspectUtility.CalculateFOV);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        _ = Core.SekaiCameraAspect.CurrentAspect;
        // fcmp s0, s9
        if (ArmCondition.MI) goto B5;

    B12:
        return Result();
    }

    public static float get_CurrentAspect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Screen.height;
        // cmp w19, w0
        if (ArmCondition.EQ) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Screen.height;
        // cmp w19, w0
        if (ArmCondition.NE) goto B11;

    B6:
        if (w8 == 0) goto B10;
        _ = UnityEngine.Screen.width;
        // cmp w19, w0
        if (ArmCondition.NE) goto B11;

    B8:
        if (w8 != 0) goto B14;
        goto B15;

    B10:
        UnresolvedCall();
        _ = UnityEngine.Screen.width;
        // cmp w19, w0
        if (ArmCondition.EQ) goto B8;

    B11:
        _ = UnityEngine.Screen.height;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (w8 == 0) goto B15;

    B14:
        return Result();

    B15:
        UnresolvedCall();
        return Result();
    }

    public static bool get_IsHorizontal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = Core.SekaiCameraAspect.CurrentAspect;
        // fcmp s8, s0
        return Result();
    }

    public static bool get_IsVertical()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = Core.SekaiCameraAspect.CurrentAspect;
        // fcmp s0, s1
        return Result();
    }

}
