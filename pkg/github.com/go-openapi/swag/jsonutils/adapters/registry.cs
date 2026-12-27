// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag.jsonutils;

using fmt = fmt_package;
using reflect = reflect_package;
using slices = slices_package;
using sync = sync_package;
using ifaces = go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package;
using stdlib = go.github.com.go_openapi.swag.jsonutils.adapters.stdlib.json_package;
using go.github.com.go_openapi.swag.jsonutils.adapters;
using json = go.github.com.go_openapi.swag.jsonutils.adapters.stdlib.json_package;

partial class adapters_package {

public static ж<Registrar> Registry;
internal static void initᴛRegistry() { Registry = NewRegistrar(); }

internal static Actionꓸꓸꓸ<ifaces.Registrar, stdlib.Option> defaultRegistered = stdlib.Register;
internal static ifaces.Registrar _ᴛ1ʗ = new RegistrarжRegistrar(Ꮡ(new Registrar()));

public partial struct registryError /*@string*/;

internal static @string Error⁔(/*this*/ registryError e) {
    return (@string)e;
}

public static readonly ж<registryError> ᏑErrRegistry = new StaticBox<registryError>((@string)"JSON adapters registry error");
public static ref registryError ErrRegistry => ref ((StaticBox<registryError>)ᏑErrRegistry).ValueSlot;

partial struct registry /*[]ж<global::go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package.RegistryEntry>*/;

partial struct Registrar {
    internal registry marshalerRegistry;
    internal registry unmarshalerRegistry;
    internal registry orderedMarshalerRegistry;
    internal registry orderedUnmarshalerRegistry;
    internal registry orderedMapRegistry;
    internal sync.RWMutex gmx;
    internal map<reflect.Type, ж<ifaces.RegistryEntry>> marshalerCache;
    internal map<reflect.Type, ж<ifaces.RegistryEntry>> unmarshalerCache;
    internal map<reflect.Type, ж<ifaces.RegistryEntry>> orderedMarshalerCache;
    internal map<reflect.Type, ж<ifaces.RegistryEntry>> orderedUnmarshalerCache;
    internal map<reflect.Type, ж<ifaces.RegistryEntry>> orderedMapCache;
}

public static partial ж<Registrar> NewRegistrar() {
    var r = Ꮡ(new Registrar());

    r.marshalerRegistry = new registry(0, 1);
    r.unmarshalerRegistry = new registry(0, 1);
    r.orderedMarshalerRegistry = new registry(0, 1);
    r.orderedUnmarshalerRegistry = new registry(0, 1);
    r.orderedMapRegistry = new registry(0, 1);

    r.marshalerCache = new map<reflect.Type, ж<ifaces.RegistryEntry>>();
    r.unmarshalerCache = new map<reflect.Type, ж<ifaces.RegistryEntry>>();
    r.orderedMarshalerCache = new map<reflect.Type, ж<ifaces.RegistryEntry>>();
    r.orderedUnmarshalerCache = new map<reflect.Type, ж<ifaces.RegistryEntry>>();
    r.orderedMapCache = new map<reflect.Type, ж<ifaces.RegistryEntry>>();

    defaultRegistered(new RegistrarжRegistrar(r));

    return r;
}

internal static void ClearCache⁔(/*this*/ ж<Registrar> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    Ꮡr.Ꮡgmx.Lock();
    r.clearCache();
    Ꮡr.Ꮡgmx.Unlock();
}

internal static partial void Reset⁔(/*this*/ ж<Registrar> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    Ꮡr.Ꮡgmx.Lock();
    r.clearCache();
    r.marshalerRegistry = r.marshalerRegistry[..0];
    r.unmarshalerRegistry = r.unmarshalerRegistry[..0];
    r.orderedMarshalerRegistry = r.orderedMarshalerRegistry[..0];
    r.orderedUnmarshalerRegistry = r.orderedUnmarshalerRegistry[..0];
    r.orderedMapRegistry = r.orderedMapRegistry[..0];
    Ꮡr.Ꮡgmx.Unlock();

    defaultRegistered(new RegistrarжRegistrar(Ꮡr));
}

internal static void RegisterFor⁔(/*this*/ ж<Registrar> Ꮡr, ifaces.RegistryEntry entry) {
    ref var r = ref Ꮡr.DerefOrNull();

    Ꮡr.Ꮡgmx.Lock();
    if (entry.What.Has(ifaces.CapabilityMarshalJSON)) {
        ref var e = ref heap<ifaces.RegistryEntry>(entry, out var Ꮡe);
        e.What &= (ifaces.Capabilities)(((ifaces.Capabilities)(uint8)ifaces.CapabilityMarshalJSON));
        r.marshalerRegistry = slices.Insert(r.marshalerRegistry, 0, Ꮡe);
    }
    if (entry.What.Has(ifaces.CapabilityUnmarshalJSON)) {
        ref var e = ref heap<ifaces.RegistryEntry>(entry, out var Ꮡe);
        e.What &= (ifaces.Capabilities)(((ifaces.Capabilities)(uint8)ifaces.CapabilityUnmarshalJSON));
        r.unmarshalerRegistry = slices.Insert(r.unmarshalerRegistry, 0, Ꮡe);
    }
    if (entry.What.Has(ifaces.CapabilityOrderedMarshalJSON)) {
        ref var e = ref heap<ifaces.RegistryEntry>(entry, out var Ꮡe);
        e.What &= (ifaces.Capabilities)(((ifaces.Capabilities)(uint8)ifaces.CapabilityOrderedMarshalJSON));
        r.orderedMarshalerRegistry = slices.Insert(r.orderedMarshalerRegistry, 0, Ꮡe);
    }
    if (entry.What.Has(ifaces.CapabilityOrderedUnmarshalJSON)) {
        ref var e = ref heap<ifaces.RegistryEntry>(entry, out var Ꮡe);
        e.What &= (ifaces.Capabilities)(((ifaces.Capabilities)(uint8)ifaces.CapabilityOrderedUnmarshalJSON));
        r.orderedUnmarshalerRegistry = slices.Insert(r.orderedUnmarshalerRegistry, 0, Ꮡe);
    }
    if (entry.What.Has(ifaces.CapabilityOrderedMap)) {
        ref var e = ref heap<ifaces.RegistryEntry>(entry, out var Ꮡe);
        e.What &= (ifaces.Capabilities)(((ifaces.Capabilities)(uint8)ifaces.CapabilityOrderedMap));
        r.orderedMapRegistry = slices.Insert(r.orderedMapRegistry, 0, Ꮡe);
    }
    Ꮡr.Ꮡgmx.Unlock();
}

internal static partial ifaces.Adapter AdapterFor⁔(/*this*/ ж<Registrar> Ꮡr, ifaces.Capability capability, any value) {
    var entry = Ꮡr.findFirstFor(capability, value);
    if (entry == nil) {
        return default;
    }

    return entry.Constructor();
}

internal static void clearCache⁔(/*this*/ ref Registrar r) {
    clear(r.marshalerCache);
    clear(r.unmarshalerCache);
    clear(r.orderedMarshalerCache);
    clear(r.orderedUnmarshalerCache);
    clear(r.orderedMapCache);
}

internal static ж<ifaces.RegistryEntry> findFirstFor⁔(/*this*/ ж<Registrar> Ꮡr, ifaces.Capability capability, any value) {
    ref var r = ref Ꮡr.DerefOrNull();

    switch (capability) {
    case var ᴛ when ᴛ == ifaces.CapabilityMarshalJSON: {
        return Ꮡr.findFirstInRegistryFor(r.marshalerRegistry, r.marshalerCache, capability, value);
    }
    case var ᴛ when ᴛ == ifaces.CapabilityUnmarshalJSON: {
        return Ꮡr.findFirstInRegistryFor(r.unmarshalerRegistry, r.unmarshalerCache, capability, value);
    }
    case var ᴛ when ᴛ == ifaces.CapabilityOrderedMarshalJSON: {
        return Ꮡr.findFirstInRegistryFor(r.orderedMarshalerRegistry, r.orderedMarshalerCache, capability, value);
    }
    case var ᴛ when ᴛ == ifaces.CapabilityOrderedUnmarshalJSON: {
        return Ꮡr.findFirstInRegistryFor(r.orderedUnmarshalerRegistry, r.orderedUnmarshalerCache, capability, value);
    }
    case var ᴛ when ᴛ == ifaces.CapabilityOrderedMap: {
        return Ꮡr.findFirstInRegistryFor(r.orderedMapRegistry, r.orderedMapCache, capability, value);
    }
    default: {
        throw panic(fmt.Errorf("unsupported capability %d: %w"u8, capability, ErrRegistry));
        break;
    }}

}

internal static ж<ifaces.RegistryEntry> findFirstInRegistryFor⁔(/*this*/ ж<Registrar> Ꮡr, registry reg, map<reflect.Type, ж<ifaces.RegistryEntry>> cache, ifaces.Capability capability, any value) {
    Ꮡr.Ꮡgmx.RLock();
    if (len(reg) > 1) {
        var (entry, ok) = cache[reflect.TypeOf(value), ꟷ]; if (ok) {
            Ꮡr.Ꮡgmx.RUnlock();
            return entry;
        }
    }

    foreach (var (_, entry) in range<ж<ifaces.RegistryEntry>>(reg)) {
        if (!entry.Support(capability, value)) {
            continue;
        }

        Ꮡr.Ꮡgmx.RUnlock();

        Ꮡr.Ꮡgmx.Lock();
        cache[reflect.TypeOf(value)] = entry;
        Ꮡr.Ꮡgmx.Unlock();

        return entry;
    }

    Ꮡr.Ꮡgmx.RUnlock();

    return default;
}

public static partial ifaces.MarshalAdapter MarshalAdapterFor(any value) {
    return Registry.AdapterFor(ifaces.CapabilityMarshalJSON, value);
}

public static partial ifaces.OrderedMarshalAdapter OrderedMarshalAdapterFor(ifaces.Ordered value) {
    return Registry.AdapterFor(ifaces.CapabilityOrderedMarshalJSON, value);
}

public static partial ifaces.UnmarshalAdapter UnmarshalAdapterFor(any value) {
    return Registry.AdapterFor(ifaces.CapabilityUnmarshalJSON, value);
}

public static partial ifaces.OrderedUnmarshalAdapter OrderedUnmarshalAdapterFor(ifaces.SetOrdered value) {
    return Registry.AdapterFor(ifaces.CapabilityOrderedUnmarshalJSON, value);
}

public static ifaces.OrderedMap NewOrderedMap(nint capacity) { GoFrame ᒐ = default; try {
    any v = default;
    var adapter = Registry.AdapterFor(ifaces.CapabilityOrderedUnmarshalJSON, v);
    if (adapter == nil) {
        return default;
    }

    defer(adapter.Redeem, ref ᒐ);
    return adapter.NewOrderedMap(capacity);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void noopRedeemer() { }

} // end adapters_package
