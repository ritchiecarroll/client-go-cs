namespace go.golang.org.x.net;

partial class idna_package {

partial struct info /*num:uint16*/;

internal static UntypedInt catSmallMask => 0x3;
internal static UntypedInt catBigMask => 0xF8;
internal static UntypedInt indexShift => 3;
internal static UntypedInt xorBit => 0x4;
internal static UntypedInt inlineXOR => 0xE000;
internal static UntypedInt joinShift => 8;
internal static UntypedInt joinMask => 0x07;
internal static UntypedInt attributesMask => 0x1800;
internal static UntypedInt viramaModifier => 0x1800;
internal static UntypedInt modifier => 0x1000;
internal static UntypedInt rtl => 0x0800;
internal static UntypedInt mayNeedNorm => 0x2000;

partial struct category /*num:uint16*/;

internal static category unknown => 0;
internal static category mapped => 1;
internal static category disallowedSTD3Mapped => 2;
internal static category deviation => 3;

internal static category valid => 0x08;
internal static category validNV8 => 0x18;
internal static category validXV8 => 0x28;
internal static category disallowed => 0x40;
internal static category disallowedSTD3Valid => 0x80;
internal static category ignored => 0xC0;

internal static UntypedInt joiningL => /* (iota + 1) */ 1;
internal static UntypedInt joiningD => 2;
internal static UntypedInt joiningT => 3;
internal static UntypedInt joiningR => 4;
internal static UntypedInt joinZWJ => 5;
internal static UntypedInt joinZWNJ => 6;
internal static UntypedInt joinVirama => 7;
internal static UntypedInt numJoinTypes => 8;

internal static bool isMapped⁔(/*this*/ info c) {
    return (info)(c & 0x3) != 0;
}

internal static category category⁔(/*this*/ info c) {
    var small = (info)(c & (uint16)catSmallMask);
    if (small != 0) {
        return (category)(uint16)small;
    }
    return (category)(uint16)((info)(c & (uint16)catBigMask));
}

internal static info joinType⁔(/*this*/ info c) {
    if (c.isMapped()) {
        return 0;
    }
    return (info)((c >> (int)(joinShift)) & (uint16)joinMask);
}

internal static bool isModifier⁔(/*this*/ info c) {
    return (info)(c & ((info)((uint16)modifier | (uint16)catSmallMask))) == modifier;
}

internal static bool isViramaModifier⁔(/*this*/ info c) {
    return (info)(c & ((info)((uint16)attributesMask | (uint16)catSmallMask))) == viramaModifier;
}

} // end idna_package
