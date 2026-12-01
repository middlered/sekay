// Sekai.MusicScoreMaker.Common.GZipJsonHelper
namespace Sekai.MusicScoreMaker.Common;

class GZipJsonHelper
{
    public static string CompressJsonToString(string json)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B26;
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.IO.MemoryStream>(/* … */);
        UnresolvedCall();
        CallConstructor<System.IO.Compression.GZipStream>(/* … */);
        // cmp x19, #0
        // ccmp x20, #0, #4, ne
        if (ArmCondition.EQ) goto B28;
        CallIndirect(x9);
        if (x20 == 0) goto B13;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);

    B13:
        if (x19 != 0) goto B29;
        // cmp w21, #5
        if (ArmCondition.EQ) goto B16;
        if (w21 != 0) goto B45;

    B16:
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B31;
        // cmp w9, #0xa
        if (ArmCondition.LT) goto B22;
        // cmp w9, #0x1f
        if (ArmCondition.NE) goto B22;
        // cmp w9, #0x8b
        if (ArmCondition.NE) goto B22;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        System.Convert.ToBase64String(/* … */);
        if (x20 != 0) goto B46;
        goto B53;

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        goto B32;

    B29:
        UnresolvedCall();
        goto B32;

    B30:
        UnresolvedCall();
        goto B32;

    B31:
        UnresolvedCall();

    B32:
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        // cmp w20, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B6;
        goto B13;

    B40:
        UnresolvedCall();
        goto B43;
        goto B42;

    B42:

    B43:
        // cmp w20, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();

    B45:
        if (x20 == 0) goto B53;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x0 != 0) goto B55;
        return Result();

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string DecompressStringToJson(string compressedBase64)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Convert.FromBase64String(/* … */);
        UnresolvedCall();
        CallConstructor<System.IO.MemoryStream>(/* … */);
        UnresolvedCall();
        CallConstructor<System.IO.Compression.GZipStream>(/* … */);
        UnresolvedCall();
        CallConstructor<System.IO.MemoryStream>(/* … */);
        if (x0 == 0) goto B37;
        System.IO.Stream.CopyTo(/* … */);
        if (x0 == 0) goto B38;
        CallIndirect(x9);
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B41;
        CallIndirect(x9);
        if (x20 == 0) goto B16;

    B9:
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

    B16:
        if (x0 != 0) goto B40;

    B17:
        if (x20 == 0) goto B25;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);

    B25:
        if (x0 != 0) goto B39;

    B26:
        if (x20 == 0) goto B34;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);

    B34:
        if (x0 != 0) goto B36;

    B35:
        return Result();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        goto B42;

    B38:
        UnresolvedCall();
        goto B42;

    B39:
        UnresolvedCall();
        goto B42;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;

    B47:
        // cmp w21, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B9;
        goto B16;

    B51:
        UnresolvedCall();
        goto B53;

    B53:
        goto B56;
        goto B61;

    B56:
        // cmp w21, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        goto B17;

    B59:
        UnresolvedCall();
        goto B61;

    B61:
        // cmp w21, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        goto B26;

    B64:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void NormalizeGZipHeader(byte[] gzipBytes)
    {
        if (x0 == 0) goto B6;
        // cmp w8, #0xa
        if (ArmCondition.LT) goto B5;
        // cmp w8, #0x1f
        if (ArmCondition.NE) goto B5;
        // cmp w8, #0x8b
        if (ArmCondition.NE) goto B5;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

}
