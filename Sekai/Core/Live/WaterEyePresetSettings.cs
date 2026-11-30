// Sekai.Core.Live.WaterEyePresetSettings
namespace Sekai.Core.Live;

class WaterEyePresetSettings
{
    public WaterEyePresetSettings()
    {
        TailCall(System.Object..ctor);
    }

    public static WaterEyePreset GetPreset(string presetId)
    {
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
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B16;
        Core.Live.PresetMapper.GetIndex(/* … */);
        if (x8 == 0) goto B16;
        if ((w0 & (1UL << 31)) != 0) goto B13;
        if (x8 == 0) goto B16;
        // cmp w0, w9
        if (ArmCondition.GE) goto B13;
        if (x8 == 0) goto B13;

    B12:
        return Result();

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    public static void Setup(WaterEyePresetTable presetTable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.Live.PresetMapper>(/* … */);
        TailCall(Unresolved);
    }

    public static PresetMapper get_Mapper()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static WaterEyePresetTable get_PresetTable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
