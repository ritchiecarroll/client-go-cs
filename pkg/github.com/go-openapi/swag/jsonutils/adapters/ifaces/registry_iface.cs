// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag.jsonutils.adapters;

using strings = strings_package;

partial class ifaces_package {

partial struct Capability /*num:uint8*/;

public static Capability CapabilityMarshalJSON => /* 1 << iota */ 1;
public static Capability CapabilityUnmarshalJSON => 2;
public static Capability CapabilityOrderedMarshalJSON => 4;
public static Capability CapabilityOrderedUnmarshalJSON => 8;
public static Capability CapabilityOrderedMap => 16;

internal static @string String⁔(/*this*/ Capability c) {
    switch (c) {
    case var ᴛ when ᴛ == CapabilityMarshalJSON: {
        return "MarshalJSON";
    }
    case var ᴛ when ᴛ == CapabilityUnmarshalJSON: {
        return "UnmarshalJSON";
    }
    case var ᴛ when ᴛ == CapabilityOrderedMarshalJSON: {
        return "OrderedMarshalJSON";
    }
    case var ᴛ when ᴛ == CapabilityOrderedUnmarshalJSON: {
        return "OrderedUnmarshalJSON";
    }
    case var ᴛ when ᴛ == CapabilityOrderedMap: {
        return "OrderedMap";
    }
    default: {
        return "<unknown>";
    }}

}

partial struct Capabilities /*num:uint8*/;

internal static bool Has⁔(/*this*/ Capabilities c, Capability capability) {
    return (Capability)(((Capability)(uint8)c) & capability) > 0;
}

internal static @string String⁔(/*this*/ Capabilities c) {
    ref var w = ref heap(new strings.Builder(), out var Ꮡw);

    var first = true;
    foreach (var (_, capability) in range(slice<Capability>([
        CapabilityMarshalJSON,
        CapabilityUnmarshalJSON,
        CapabilityOrderedMarshalJSON,
        CapabilityOrderedUnmarshalJSON,
        CapabilityOrderedMap
    ]))) {
        if (c.Has(capability)) {
            if (!first) {
                Ꮡw.WriteByte((byte)'|');
            } else {
                first = false;
            }
            Ꮡw.WriteString(capability.String());
        }
    }

    return w.String();
}

public static Capabilities AllCapabilities => /* Capabilities(uint8(CapabilityMarshalJSON) |
	uint8(CapabilityUnmarshalJSON) |
	uint8(CapabilityOrderedMarshalJSON) |
	uint8(CapabilityOrderedUnmarshalJSON) |
	uint8(CapabilityOrderedMap)) */ 31;
public static Capabilities AllUnorderedCapabilities => /* Capabilities(uint8(CapabilityMarshalJSON) | uint8(CapabilityUnmarshalJSON)) */ 3;

partial struct RegistryEntry {
    public @string Who;
    public Capabilities What;
    public Func<Adapter> Constructor;
    public Func<Capability, any, bool> Support;
}

partial interface Registrar {
    void RegisterFor(RegistryEntry _);
}

} // end ifaces_package
