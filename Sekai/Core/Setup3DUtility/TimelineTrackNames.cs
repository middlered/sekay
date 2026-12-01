// Sekai.Core.Setup3DUtility.TimelineTrackNames
namespace Sekai.Core.Setup3DUtility;

class TimelineTrackNames
{
    public static string GetCharacterAmbientLightName(int characterNumber, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public static string GetCharacterPartsAmbientLight(int trackCharacterIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        // cmp w19, #0
        System.String.Concat(/* … */);
        return Result();
    }

    public static string GetCharacterRimLightName(int characterNumber, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public static string GetCharacterTrackName(int trackCharacterIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B4;
        System.String.Concat(/* … */);
        return Result();

    B4:
        System.String.Concat(/* … */);
        return Result();
    }

    public static string GetCharacterTrackNameForMV(GameObject characterObj, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if ((w19 & (1UL << 0)) == 0) goto B13;
        if (x0 == 0) goto B8;
        goto B14;

    B13:
        if (x0 == 0) goto B8;

    B14:
        _ = UnityEngine.Object.name;
        TailCall(System.String.Concat);

    B8:
        UnresolvedCall();
    }

    public static string GetCharacterWindVolumeTrackName(int trackCharacterIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B4;
        System.String.Concat(/* … */);
        return Result();

    B4:
        System.String.Concat(/* … */);
        return Result();
    }

    public static string GetCharaterOverrideTrackName(int characterIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public static string GetDrawCameraSelectTrackName(int trackCharacterIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        // cmp w19, #0
        System.String.Concat(/* … */);
        return Result();
    }

    public static string GetEyeFlipbookTrackName(int characterIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public static string GetHeelOffsetOffTrackName(int trackCharacterIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        // cmp w19, #0
        System.String.Concat(/* … */);
        return Result();
    }

    public static string GetHeightOverrideTrackName(int trackCharacterIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        // cmp w19, #0
        System.String.Concat(/* … */);
        return Result();
    }

    public static string GetMeshOffTrackName(int trackCharacterIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        // cmp w19, #0
        System.String.Concat(/* … */);
        return Result();
    }

    public static string GetMusicItemOpacityTrackName(int characterNumber, int musicItemIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w21 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public static string GetMusicItemScaleOverrideTrackName(int characterNumber, int musicItemIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public static string GetMusicItemUVScrollTrackName(int characterNumber, int musicItemIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w21 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public static string GetPositionUpdateTrackName(int trackCharacterIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        // cmp w19, #0
        System.String.Concat(/* … */);
        return Result();
    }

    public static string GetReflectionOffTrackName(int trackCharacterIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        // cmp w19, #0
        System.String.Concat(/* … */);
        return Result();
    }

    public static string GetSpringBoneControlTrackName(int trackCharacterIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B4;
        System.String.Concat(/* … */);
        return Result();

    B4:
        System.String.Concat(/* … */);
        return Result();
    }

    public static string GetSpringBoneSlowTrackName(int trackCharacterIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B4;
        System.String.Concat(/* … */);
        return Result();

    B4:
        System.String.Concat(/* … */);
        return Result();
    }

    public static string GetWaterEyeTrackName(int characterIndex, bool isInsert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

}
