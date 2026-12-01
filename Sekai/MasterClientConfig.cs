// Sekai.MasterClientConfig
namespace Sekai;

class MasterClientConfig
{
    static MasterClientConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Globalization.CultureInfo.CreateSpecificCulture(/* … */);
        TailCall(Unresolved);
    }

    public MasterClientConfig()
    {
        TailCall(System.Object..ctor);
    }

    private void AddToClientConfig()
    {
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B64;
        if (w8 == 0) goto B70;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B6:
        if (w8 == 0) goto B36;

    B7:
        if (x0 != 0) goto B37;
        goto B65;

    B9:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B65;
        CallIndirect(x9);
        System.Single.TryParse(/* … */);
        if (w0 == 0) goto B64;
        if (w8 == 0) goto B72;
        if ((w8 & (1UL << 0)) == 0) goto B51;

    B16:
        if (w8 == 0) goto B52;

    B17:
        if (x0 != 0) goto B53;
        goto B65;

    B19:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B71;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B22:
        if (w8 == 0) goto B48;

    B23:
        if (x0 != 0) goto B49;
        goto B65;

    B25:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        System.Boolean.TryParse(/* … */);
        if (w0 == 0) goto B64;
        if (w8 == 0) goto B73;
        if ((w8 & (1UL << 0)) == 0) goto B59;

    B31:
        if (w8 == 0) goto B60;

    B32:
        if (x0 != 0) goto B61;
        goto B65;

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B36:
        UnresolvedCall();
        if (x0 == 0) goto B65;

    B37:
        goto B62;

    B38:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B54;
        if ((w8 & (1UL << 0)) == 0) goto B55;

    B40:
        if (w8 == 0) goto B56;

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        TailCall(CP.LogUtility.LogError);

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B48:
        UnresolvedCall();
        if (x0 == 0) goto B65;

    B49:
        goto B63;

    B72:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B51:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B52:
        UnresolvedCall();
        if (x0 == 0) goto B65;

    B53:
        goto B62;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B73:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B60:
        UnresolvedCall();
        if (x0 == 0) goto B65;

    B61:

    B62:

    B63:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B64:
        return;

    B65:
        UnresolvedCall();
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        TailCall(Sekai.MasterClientConfig.AddToClientConfig);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

}
