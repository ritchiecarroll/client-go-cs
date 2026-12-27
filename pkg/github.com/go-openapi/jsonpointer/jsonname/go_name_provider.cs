// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.jsonpointer;

using reflect = reflect_package;
using strings = strings_package;
using sync = sync_package;

partial class jsonname_package {

internal static providerIface _ᴛ1ʗ = new GoNameProviderжproviderIface(((ж<GoNameProvider>)nil));

partial struct GoNameProvider {
    internal sync.Mutex @lock;
    internal map<reflect.Type, nameIndex> index;
}

public static ж<GoNameProvider> NewGoNameProvider() {
    return Ꮡ(new GoNameProvider(
        index: new map<reflect.Type, nameIndex>()
    ));
}

internal static slice<@string> GetJSONNames⁔(/*this*/ ж<GoNameProvider> Ꮡn, any subject) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var n = ref Ꮡn.DerefOrNull();

    n.@lock.Lock();
    /* defer n.lock.Unlock() */ ᒐd1 = true;

    var tpe = reflect.Indirect(reflect.ValueOf(subject)).Type();
    var names = n.nameIndexFor(tpe);

    var res = new slice<@string>(0, len(names.jsonNames));
    foreach (var (k, _) in names.jsonNames) {
        res = append(res, k);
    }

    return res;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡn.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static (@string, bool) GetJSONName⁔(/*this*/ ж<GoNameProvider> Ꮡn, any subject, @string name) {
    var tpe = reflect.Indirect(reflect.ValueOf(subject)).Type();

    return Ꮡn.GetJSONNameForType(tpe, name);
}

internal static (@string, bool) GetJSONNameForType⁔(/*this*/ ж<GoNameProvider> Ꮡn, reflect.Type tpe, @string name) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var n = ref Ꮡn.DerefOrNull();

    n.@lock.Lock();
    /* defer n.lock.Unlock() */ ᒐd1 = true;

    var names = n.nameIndexFor(tpe);
    var (nme, ok) = names.goNames[name, ꟷ];

    return (nme, ok);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡn.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static (@string, bool) GetGoName⁔(/*this*/ ж<GoNameProvider> Ꮡn, any subject, @string name) {
    var tpe = reflect.Indirect(reflect.ValueOf(subject)).Type();

    return Ꮡn.GetGoNameForType(tpe, name);
}

internal static (@string, bool) GetGoNameForType⁔(/*this*/ ж<GoNameProvider> Ꮡn, reflect.Type tpe, @string name) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var n = ref Ꮡn.DerefOrNull();

    n.@lock.Lock();
    /* defer n.lock.Unlock() */ ᒐd1 = true;

    var names = n.nameIndexFor(tpe);
    var (nme, ok) = names.jsonNames[name, ꟷ];

    return (nme, ok);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡn.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static nameIndex nameIndexFor⁔(/*this*/ ref GoNameProvider n, reflect.Type tpe) {
    var (namesΔ1, ok) = n.index[tpe, ꟷ]; if (ok) {
        return namesΔ1;
    }

    var names = buildGoNameIndex(tpe);
    n.index[tpe] = names;

    return names;
}

partial struct fieldEntry {
    internal @string goName;
    internal @string jsonName;
    internal slice<nint> index;
    internal bool tagged;
}

internal static nameIndex buildGoNameIndex(reflect.Type tpe) {
    var fields = collectGoFields(tpe);

    var idx = new map<@string, @string>(len(fields));
    var reverseIdx = new map<@string, @string>(len(fields));
    foreach (var (_, f) in range(fields)) {
        idx[f.jsonName] = f.goName;
        reverseIdx[f.goName] = f.jsonName;
    }

    return new nameIndex(jsonNames: idx, goNames: reverseIdx);
}

internal partial struct collectGoFields_queued /*dyn*/ {
    internal reflect.Type typ;
    internal slice<nint> index;
}

internal static slice<fieldEntry> collectGoFields(reflect.Type tpe) {
    if (tpe.Kind() != reflect.Struct) {
        return default;
    }

    var current = slice<collectGoFields_queued>([]);
    var next = slice<collectGoFields_queued>([new(typ: tpe)]);
    var visited = new map<reflect.Type, bool>{[tpe] = true};

    slice<fieldEntry> candidates = default;
    map<@string, nint> count = new map<@string, nint>{};
    map<@string, nint> nextCount = new map<@string, nint>{};

    while (len(next) > 0) {
        (current, next) = (next, current[..0]);
        (count, nextCount) = (nextCount, count);
        foreach (var (k, _) in nextCount) {
            delete(nextCount, k);
        }

        foreach (var (_, q) in range(current)) {
            foreach (var i in range(q.typ.NumField())) {
                var sf = q.typ.Field(i);

                if (sf.Anonymous) {
                    var ftΔ1 = sf.Type;
                    if (ftΔ1.Kind() == reflect.Pointer) {
                        ftΔ1 = ftΔ1.Elem();
                    }
                    if (!sf.IsExported() && ftΔ1.Kind() != reflect.Struct) {
                        continue;
                    }
                } else if (!sf.IsExported()) {
                    continue;
                }

                @string tag = sf.Tag.Get("json");
                if (tag == "-"u8) {
                    continue;
                }
                var (jsonName, _) = parseJSONTag(tag);
                var tagged = jsonName != ""u8;

                var ft = sf.Type;
                if (ft.Kind() == reflect.Pointer) {
                    ft = ft.Elem();
                }

                if (sf.Anonymous && ft.Kind() == reflect.Struct && !tagged) {
                    if (visited[ft]) {
                        continue;
                    }
                    visited[ft] = true;

                    var indexΔ1 = new slice<nint>(len(q.index) + 1);
                    copy(indexΔ1, q.index);
                    indexΔ1[len(q.index)] = i;
                    next = append(next, new collectGoFields_queued(typ: ft, index: indexΔ1));

                    continue;
                }

                @string name = jsonName;
                if (name == ""u8) {
                    name = sf.Name;
                }

                var index = new slice<nint>(len(q.index) + 1);
                copy(index, q.index);
                index[len(q.index)] = i;

                candidates = append(candidates, new fieldEntry(
                    goName: sf.Name,
                    jsonName: name,
                    index: index,
                    tagged: tagged
                ));
                nextCount[name]++;
            }
        }
    }

    return dominantFields(candidates);
}

internal static slice<fieldEntry> dominantFields(slice<fieldEntry> candidates) {
    var byName = new map<@string, slice<fieldEntry>>(len(candidates));
    foreach (var (_, c) in range(candidates)) {
        byName[c.jsonName] = append(byName[c.jsonName], c);
    }

    var @out = new slice<fieldEntry>(0, len(byName));
    foreach (var (_, group) in byName) {
        if (len(group) == 1) {
            @out = append(@out, group[0]);

            continue;
        }

        nint minDepth = len(group[0].index);
        foreach (var (_, c) in range(group[1..])) {
            if (len(c.index) < minDepth) {
                minDepth = len(c.index);
            }
        }

        slice<fieldEntry> shallow = default;
        foreach (var (_, c) in range(group)) {
            if (len(c.index) == minDepth) {
                shallow = append(shallow, c);
            }
        }

        if (len(shallow) == 1) {
            @out = append(@out, shallow[0]);

            continue;
        }

        slice<fieldEntry> tagged = default;
        foreach (var (_, c) in range(shallow)) {
            if (c.tagged) {
                tagged = append(tagged, c);
            }
        }
        if (len(tagged) == 1) {
            @out = append(@out, tagged[0]);
        }
    }

    return @out;
}

internal static (@string, @string) parseJSONTag(@string tag) {
    if (tag == ""u8) {
        return ("", "");
    }
    var (before, after, ok) = strings.Cut(tag, ","); if (ok) {
        return (before, after);
    }

    return (tag, "");
}

} // end jsonname_package
