// Sekai.Mysekai.FootSEController
namespace Sekai.Mysekai;

class FootSEController
{
    public FootSEController(MeshFilter meshFilter, GridData[] gridData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B15;
        _ = UnityEngine.MeshFilter.mesh;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Mesh.colors;
        UnresolvedCall();
        _ = UnityEngine.MeshFilter.mesh;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Mesh.vertices;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x22 == 0) goto B16;

    B9:
        // cmp x24, x8
        if (ArmCondition.GE) goto B17;
        _ = UnityEngine.Component.transform;
        // cmp x24, x8
        if (ArmCondition.HS) goto B19;
        if (x0 == 0) goto B15;
        UnityEngine.Transform.TransformPoint(/* … */);
        if (x27 == 0) goto B15;
        // cmp x24, x8
        if (ArmCondition.HS) goto B19;
        if (x8 != 0) goto B9;

    B15:
        UnresolvedCall();

    B16:
        // cmp w8, #1
        if (ArmCondition.GE) goto B20;

    B17:
        Mysekai.FootSEController.GetWaterColor(/* … */);
        if (x0 == 0) goto B15;
        return Result();

    B19:
        UnresolvedCall();

    B20:
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
    }

    public int GetGroundFixture(Vector3 position)
    {
        // Generated implementations: 3, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B236;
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
        UnresolvedCall();

    B236:
        CallConstructor<Mysekai.FieldPosition>(/* … */);
        Mysekai.FieldPosition.ToGridPosition(/* … */);
        if (w8 == 0) goto B239;
        if (x1 == 0) goto B7;

    B238:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B240;
        goto B177;

    B239:
        UnresolvedCall();
        if (x1 != 0) goto B238;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B177;

    B240:
        if (x9 == 0) goto B241;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B241:
        UnresolvedCall();
        goto B242;

    B15:

    B242:
        CallIndirect(x9);
        if (x0 == 0) goto B167;
        goto B19;

    B18:
        if (x22 == 0) goto B167;

    B19:
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x22 == 0) goto B169;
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
        if (x0 == 0) goto B168;
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = Mysekai.TileData.IsNullOrEmpty;
        if (w0 != 0) goto B18;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        _ = Mysekai.TileData.FixtureId;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        Mysekai.MysekaiFixtureUtility.IsTransparentBlock(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        _ = Mysekai.TileData.FixtureId;
        if (x23 != 0) goto B47;
        goto B54;

    B46:
        if (x23 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x22 != 0) goto B178;
        // cmp w24, #6
        if (ArmCondition.EQ) goto B58;
        // cmp w24, #5
        if (ArmCondition.EQ) goto B166;
        if (w24 != 0) goto B166;

    B58:
        if (w8 == 0) goto B245;
        if (x1 == 0) goto B62;

    B244:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B247;
        goto B177;

    B245:
        UnresolvedCall();
        if (x1 != 0) goto B244;

    B62:
        if (w9 != 0) goto B246;
        UnresolvedCall();

    B246:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B177;

    B247:
        if (x9 == 0) goto B248;

    B68:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B250;
        if (ArmCondition.NE) goto B68;

    B248:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B73;
        goto B170;

    B250:
        CallIndirect(x9);
        if (x0 == 0) goto B170;

    B73:
        goto B75;

    B74:
        if (x23 == 0) goto B170;

    B75:
        if (x9 == 0) goto B79;

    B77:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B77;

    B79:
        UnresolvedCall();
        goto B81;

    B80:

    B81:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B101;
        if (x23 == 0) goto B171;
        if (x9 == 0) goto B87;

    B85:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B88;
        if (ArmCondition.NE) goto B85;

    B87:
        UnresolvedCall();
        goto B89;

    B88:

    B89:
        CallIndirect(x8);
        if (x0 == 0) goto B172;
        Mysekai.GridData.GetTileData(/* … */);
        if (w9 == 0) goto B252;
        if ((w0 & (1UL << 0)) == 0) goto B74;
        goto B94;

    B252:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B74;

    B94:
        if (w8 != 0) goto B96;
        UnresolvedCall();

    B96:
        _ = Mysekai.TileData.IsExists;
        if ((w0 & (1UL << 0)) == 0) goto B74;
        if (w8 != 0) goto B99;
        UnresolvedCall();

    B99:
        _ = Mysekai.TileData.FixtureId;
        if (x23 != 0) goto B102;
        goto B109;

    B101:
        if (x23 == 0) goto B109;

    B102:
        if (x9 == 0) goto B106;

    B104:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B107;
        if (ArmCondition.NE) goto B104;

    B106:
        UnresolvedCall();
        goto B108;

    B107:

    B108:
        CallIndirect(x8);

    B109:
        if (x22 != 0) goto B178;
        // cmp w24, #0xa
        if (ArmCondition.EQ) goto B113;
        // cmp w24, #5
        if (ArmCondition.EQ) goto B166;
        if (w24 != 0) goto B166;

    B113:
        if (w8 == 0) goto B116;
        if (x22 != 0) goto B120;
        goto B117;

    B116:
        UnresolvedCall();
        if (x22 != 0) goto B120;

    B117:
        if (w9 != 0) goto B119;
        UnresolvedCall();

    B119:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B120:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B177;
        if (x9 == 0) goto B254;

    B123:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B256;
        if (ArmCondition.NE) goto B123;

    B254:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B128;
        goto B173;

    B256:
        CallIndirect(x9);
        if (x0 == 0) goto B173;

    B128:
        goto B130;

    B129:
        if (x21 == 0) goto B173;

    B130:
        if (x9 == 0) goto B134;

    B132:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B135;
        if (ArmCondition.NE) goto B132;

    B134:
        UnresolvedCall();
        goto B136;

    B135:

    B136:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B155;
        if (x21 == 0) goto B174;
        if (x9 == 0) goto B142;

    B140:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B143;
        if (ArmCondition.NE) goto B140;

    B142:
        UnresolvedCall();
        goto B144;

    B143:

    B144:
        CallIndirect(x8);
        if (x0 == 0) goto B175;
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 != 0) goto B147;
        UnresolvedCall();

    B147:
        _ = Mysekai.TileData.IsJointExists;
        if ((w0 & (1UL << 0)) == 0) goto B129;
        if (w8 != 0) goto B150;
        UnresolvedCall();

    B150:
        _ = Mysekai.TileData.JointFixtureUIDs;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B176;
        Mysekai.FixtureManager.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B129;
        if (x21 == 0) goto B180;
        _ = Mysekai.FixtureController.FixtureId;
        if (x21 != 0) goto B156;
        goto B163;

    B155:
        if (x21 == 0) goto B163;

    B156:
        if (x9 == 0) goto B160;

    B158:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B161;
        if (ArmCondition.NE) goto B158;

    B160:
        UnresolvedCall();
        goto B162;

    B161:

    B162:
        CallIndirect(x8);

    B163:
        if (x20 != 0) goto B179;
        if ((w22 & (1UL << 0)) != 0) goto B166;

    B166:
        return Result();

    B167:
        UnresolvedCall();
        goto B181;

    B168:
        UnresolvedCall();
        goto B181;

    B169:
        UnresolvedCall();
        goto B181;

    B170:
        UnresolvedCall();
        goto B181;

    B171:
        UnresolvedCall();
        goto B181;

    B172:
        UnresolvedCall();
        goto B181;

    B173:
        UnresolvedCall();
        goto B181;

    B174:
        UnresolvedCall();
        goto B181;

    B175:
        UnresolvedCall();
        goto B181;

    B176:
        UnresolvedCall();
        goto B181;

    B177:
        UnresolvedCall();

    B178:
        UnresolvedCall();

    B179:
        UnresolvedCall();

    B180:
        UnresolvedCall();

    B181:
        goto B218;
        goto B206;
        goto B206;
        goto B229;
        goto B218;
        goto B229;
        goto B206;
        goto B206;
        goto B218;
        goto B206;
        goto B206;
        goto B206;
        goto B206;
        goto B206;
        goto B206;
        goto B229;
        goto B218;
        goto B206;
        goto B206;
        goto B206;
        goto B206;
        goto B218;
        goto B206;
        goto B229;
        goto B206;

    B206:
        // cmp w1, #1
        if (ArmCondition.NE) goto B210;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B156;
        goto B163;

    B210:
        UnresolvedCall();
        goto B233;
        goto B229;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B229;
        goto B218;

    B218:
        // cmp w1, #1
        if (ArmCondition.NE) goto B222;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B102;
        goto B109;

    B222:
        UnresolvedCall();
        goto B233;
        goto B229;
        goto B229;
        goto B229;
        goto B229;
        goto B229;
        goto B229;

    B229:
        // cmp w1, #1
        if (ArmCondition.NE) goto B232;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B47;
        goto B54;

    B232:
        UnresolvedCall();

    B233:
        UnresolvedCall();
        UnresolvedCall();
    }

    public Color GetNearestVertexColor(Vector3 position)
    {
        if (x8 == 0) goto B15;
        goto B3;

    B17:

    B2:
        if (x8 == 0) goto B15;

    B3:
        // cmp x23, x8
        if (ArmCondition.GE) goto B14;
        if (x8 == 0) goto B15;
        // cmp x23, x9
        if (ArmCondition.HS) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // fcmp s0, s15
        if (ArmCondition.PL) goto B2;
        if (x8 == 0) goto B15;
        // cmp x23, x9
        if (ArmCondition.LO) goto B17;

    B23:
        UnresolvedCall();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private MasterMysekaiSiteFootstep GetWaterColor()
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterMysekaiSiteFootSteps(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public bool IsWater(Vector3 position)
    {
        Mysekai.FootSEController.GetNearestVertexColor(/* … */);
        // fcmp s0, s4
        // fcmp s0, s4
        // cmp w10, w11
        if (ArmCondition.NE) goto B3;
        // fcmp s0, s1
        // cmp w9, w10
        if (ArmCondition.NE) goto B3;
        // cmp w8, w9
        return Result();

    B3:
        return Result();
    }

}
