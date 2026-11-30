// Sekai.UI.ResourceIconLoader
namespace Sekai.UI;

class ResourceIconLoader
{
    public ResourceIconLoader()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Load(ResourceType resourceType, int resourceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, #7
        if (ArmCondition.LE) goto B10;
        // cmp w21, #0xf
        if (ArmCondition.EQ) goto B29;
        // cmp w21, #0x3e8
        if (ArmCondition.NE) goto B21;
        return;

    B10:
        // cmp w21, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B37;
        goto B20;

    B15:
        // cmp w8, #6
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B37;

    B20:
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B21:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B23:
        if (w8 == 0) goto B35;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);
        return;

    B29:
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        GachaUtility.GetTicketResourceTex(/* … */);
        if (x19 == 0) goto B37;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B37:
        UnresolvedCall();
    }

}
