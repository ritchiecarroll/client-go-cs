// SPDX-FileCopyrightText: Copyright (c) 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi;

using sync = sync_package;
using jsonname = go.github.com.go_openapi.jsonpointer.jsonname_package;
using go.github.com.go_openapi.jsonpointer;

partial class jsonpointer_package {

public delegate void Option(ж<options> _);

internal static options defaultOptions = new options(
    provider: new jsonname_NameProviderжNameProvider(jsonname.DefaultJSONNameProvider)
);
internal static readonly ж<sync.RWMutex> ᏑdefaultOptionsMu = new StaticBox<sync.RWMutex>(default(sync.RWMutex));
internal static ref sync.RWMutex defaultOptionsMu => ref ((StaticBox<sync.RWMutex>)ᏑdefaultOptionsMu).ValueSlot;

public static void SetDefaultNameProvider(NameProvider provider) { GoFrame ᒐ = default; try {
    if (provider == nil) {
        return;
    }

    ᏑdefaultOptionsMu.Lock();
    defer(ᏑdefaultOptionsMu.Unlock, ref ᒐ);

    defaultOptions.provider = provider;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static void UseGoNameProvider() {
    SetDefaultNameProvider(new jsonname_GoNameProviderжNameProvider(jsonname.NewGoNameProvider()));
}

public static NameProvider DefaultNameProvider() { GoFrame ᒐ = default; try {
    ᏑdefaultOptionsMu.RLock();
    defer(ᏑdefaultOptionsMu.RUnlock, ref ᒐ);

    return defaultOptions.provider;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static Option WithNameProvider(NameProvider provider) {
    return [GoFunc("WithNameProvider.func1")] (ж<options> o) => {
        o.provider = provider;
    };
}

public partial struct options {
    internal NameProvider provider;
}

internal static options optionsWithDefaults(slice<Option> opts) {
    ref var o = ref heap(new options(), out var Ꮡo);
    o.provider = DefaultNameProvider();

    foreach (var (_, apply) in range(opts)) {
        apply(Ꮡo);
    }

    return o;
}

} // end jsonpointer_package
