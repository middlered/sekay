// Sekai.Core.VirtualLive.VirtualLiveStageSettings
namespace Sekai.Core.VirtualLive;

class VirtualLiveStageSettings
{
    public VirtualLiveStageSettings()
    {
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public bool CheckAvatarPositionIsActive(Vector3 avatarPosition)
    {
        // fcmp s0, s6
        if (ArmCondition.LE) goto B2;
        return Result();

    B2:
        // fcmp s1, s4
        if (ArmCondition.LE) goto B4;
        return Result();

    B4:
        // fcmp s2, s3
        // fcmp s2, s0
        return Result();
    }

    public VirtualLiveStageSettings.ItemSpawnParameter GetItemSpawnParameter(int itemId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public Vector3 get_AvatarActiveBoxCenter()
    {
        return Result();
    }

    public Vector3 get_AvatarActiveBoxSize()
    {
        return Result();
    }

    public bool get_IsViewFarAvatarPenlight()
    {
        return Result();
    }

    public Vector2 get_ItemSpawnAreaSize()
    {
        return Result();
    }

    public float get_ItemSpawnOffset()
    {
        return Result();
    }

    public float get_MessageCanvasFarScale()
    {
        return Result();
    }

    public float get_MessageCanvasNearScale()
    {
        return Result();
    }

    public Vector3 get_MessageCanvasPosition()
    {
        return Result();
    }

    public Color get_SpotLightOuterColor()
    {
        return Result();
    }

    public Vector3 get_SpotLightPosition()
    {
        return Result();
    }

    public float get_SpotLightRadiusFar()
    {
        return Result();
    }

    public float get_SpotLightRadiusNear()
    {
        return Result();
    }

    public float get_StampBaseScale()
    {
        return Result();
    }

    public float get_StampScaleAmplification()
    {
        return Result();
    }

}
