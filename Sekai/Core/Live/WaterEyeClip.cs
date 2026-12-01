// Sekai.Core.Live.WaterEyeClip
namespace Sekai.Core.Live;

class WaterEyeClip
{
    public WaterEyeClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    private void LoadPreset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Live.WaterEyePresetSettings.GetPreset(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B9:
        System.String.Concat(/* … */);
        if (w9 == 0) goto B11;
        TailCall(UnityEngine.Debug.LogError);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B7:
        return;

    B11:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.LogError);
    }

    private void Log(string s)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Debug.Log);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.Log);
    }

    public void SetPreset(string displayName, string presetId)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Core.Live.WaterEyeClip.LoadPreset);
    }

    public string get_DisplayName()
    {
        return Result();
    }

    public WaterEyePreset get_Preset()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        Core.Live.WaterEyeClip.LoadPreset(/* … */);
        return Result();
    }

    public string get_PresetId()
    {
        return Result();
    }

}
