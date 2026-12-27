// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.jsonpointer;

using reflect = reflect_package;
using strings = strings_package;
using sync = sync_package;

partial class jsonname_package {

public static ж<NameProvider> DefaultJSONNameProvider = NewNameProvider();

internal static providerIface _ᴛ2ʗ = new NameProviderжproviderIface(((ж<NameProvider>)nil));

partial struct NameProvider {
    internal ж<sync.Mutex> @lock;
    internal map<reflect.Type, nameIndex> index;
}

partial struct nameIndex {
    internal map<@string, @string> jsonNames;
    internal map<@string, @string> goNames;
}

public static ж<NameProvider> NewNameProvider() {
    return Ꮡ(new NameProvider(
        @lock: Ꮡ(new sync.Mutex()),
        index: new map<reflect.Type, nameIndex>()
    ));
}

internal static void buildnameIndex(reflect.Type tpe, map<@string, @string> idx, map<@string, @string> reverseIdx) {
    foreach (var i in range(tpe.NumField())) {
        var targetDes = tpe.Field(i);

        if (targetDes.PkgPath != ""u8) {
            continue;
        }

        if (targetDes.Anonymous) {
            buildnameIndex(targetDes.Type, idx, reverseIdx);
            continue;
        }

        @string tag = targetDes.Tag.Get("json"); if (tag != ""u8) {
            var parts = strings.Split(tag, ",");
            if (len(parts) == 0) {
                continue;
            }

            @string nm = parts[0];
            if (nm == "-"u8) {
                continue;
            }
            if (nm == ""u8) {
                nm = targetDes.Name;
            }

            idx[nm] = targetDes.Name;
            reverseIdx[targetDes.Name] = nm;
        }
    }
}

internal static partial nameIndex newNameIndex(reflect.Type tpe) {
    var idx = new map<@string, @string>(tpe.NumField());
    var reverseIdx = new map<@string, @string>(tpe.NumField());

    buildnameIndex(tpe, idx, reverseIdx);
    return new nameIndex(jsonNames: idx, goNames: reverseIdx);
}

internal static slice<@string> GetJSONNames⁔(/*this*/ ж<NameProvider> Ꮡn, any subject) { GoFrame ᒐ = default; try {
    ref var n = ref Ꮡn.DerefOrNull();

    n.@lock.Lock();
    defer(Ꮡn.Value.@lock.Unlock, ref ᒐ);
    var tpe = reflect.Indirect(reflect.ValueOf(subject)).Type();
    var (names, ok) = n.index[tpe, ꟷ];
    if (!ok) {
        names = n.makeNameIndex(tpe);
    }

    var res = new slice<@string>(0, len(names.jsonNames));
    foreach (var (k, _) in names.jsonNames) {
        res = append(res, k);
    }
    return res;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (@string, bool) GetJSONName⁔(/*this*/ ж<NameProvider> Ꮡn, any subject, @string name) {
    var tpe = reflect.Indirect(reflect.ValueOf(subject)).Type();
    return Ꮡn.GetJSONNameForType(tpe, name);
}

internal static (@string, bool) GetJSONNameForType⁔(/*this*/ ж<NameProvider> Ꮡn, reflect.Type tpe, @string name) { GoFrame ᒐ = default; try {
    ref var n = ref Ꮡn.DerefOrNull();

    n.@lock.Lock();
    defer(Ꮡn.Value.@lock.Unlock, ref ᒐ);
    var (names, ok) = n.index[tpe, ꟷ];
    if (!ok) {
        names = n.makeNameIndex(tpe);
    }
    (var nme, ok) = names.goNames[name, ꟷ];
    return (nme, ok);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (@string, bool) GetGoName⁔(/*this*/ ж<NameProvider> Ꮡn, any subject, @string name) {
    var tpe = reflect.Indirect(reflect.ValueOf(subject)).Type();
    return Ꮡn.GetGoNameForType(tpe, name);
}

internal static (@string, bool) GetGoNameForType⁔(/*this*/ ж<NameProvider> Ꮡn, reflect.Type tpe, @string name) { GoFrame ᒐ = default; try {
    ref var n = ref Ꮡn.DerefOrNull();

    n.@lock.Lock();
    defer(Ꮡn.Value.@lock.Unlock, ref ᒐ);
    var (names, ok) = n.index[tpe, ꟷ];
    if (!ok) {
        names = n.makeNameIndex(tpe);
    }
    (var nme, ok) = names.jsonNames[name, ꟷ];
    return (nme, ok);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static nameIndex makeNameIndex⁔(/*this*/ ref NameProvider n, reflect.Type tpe) {
    var names = newNameIndex(tpe);
    n.index[tpe] = names;
    return names;
}

} // end jsonname_package
