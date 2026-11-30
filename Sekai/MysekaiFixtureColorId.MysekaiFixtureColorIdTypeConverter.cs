// Sekai.MysekaiFixtureColorId.MysekaiFixtureColorIdTypeConverter
namespace Sekai;

class MysekaiFixtureColorId.MysekaiFixtureColorIdTypeConverter
{
    static MysekaiFixtureColorIdTypeConverter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        TailCall(Unresolved);
    }

    public MysekaiFixtureColorIdTypeConverter()
    {
        TailCall(System.ComponentModel.TypeConverter..ctor);
    }

    public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B11;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B8:
        if (w8 == 0) goto B12;
        if (w8 == 0) goto B13;

    B10:
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B11:
        return Result();

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B14:
        TailCall(System.ComponentModel.TypeConverter.CanConvertFrom);
    }

    public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B11;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B8:
        if (w8 == 0) goto B12;
        if (w8 == 0) goto B13;

    B10:
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B11:
        return Result();

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B14:
        TailCall(System.ComponentModel.TypeConverter.CanConvertTo);
    }

    public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        System.Object.GetType(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B8;
        // cmp x8, x9
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        goto B13;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B14;
        // cmp x8, x9
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        MysekaiFixtureColorId.Validate(/* … */);

    B13:
        UnresolvedCall();
        return Result();

    B14:
        TailCall(System.ComponentModel.TypeConverter.ConvertFrom);

    B15:
        UnresolvedCall();
    }

    public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        TailCall(System.ComponentModel.TypeConverter.ConvertTo);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 == 0) goto B10;
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B9:
        goto B18;

    B10:
        UnresolvedCall();
        System.Type.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B11:
        if (w8 == 0) goto B15;
        if (w8 == 0) goto B16;

    B13:
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B4;
        goto B17;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B16:
        UnresolvedCall();
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B17:

    B18:
        UnresolvedCall();
        return Result();
    }

}
