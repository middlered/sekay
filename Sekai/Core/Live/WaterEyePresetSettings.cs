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
        if (x0 == 0) goto B14;
        Core.Live.PresetMapper.GetIndex(/* … */);
        if (x8 == 0) goto B14;
        if ((w0 & (1UL << 31)) != 0) goto B17;
        if (x8 == 0) goto B14;
        // cmp w0, w9
        if (ArmCondition.GE) goto B17;
        if (x8 == 0) goto B17;

    B12:
        return Result();

    B17:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    public static void Setup(WaterEyePresetTable presetTable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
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
