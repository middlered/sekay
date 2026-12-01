// Sekai.WaterEyePresetLoader
namespace Sekai;

class WaterEyePresetLoader
{
    public static void LoadPresetTable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        if ((w8 & (1UL << 0)) == 0) goto B35;
        if (w8 == 0) goto B13;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B36;

    B31:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        AssetBundleNames.GetLiveCharacterWaterEyePresetTableName(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;
        goto B38;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B31;

    B36:
        return;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B38;

    B16:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B18:
        if (w8 == 0) goto B26;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.LogUtility.LogError(/* … */);

    B38:
        TailCall(Sekai.Core.Live.WaterEyePresetSettings.Setup);

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;
    }

}
