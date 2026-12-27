// Copyright 2013 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.k8s.io.apimachinery.third_party.forked.golang;

using bytes = bytes_package;
using fmt = fmt_package;
using reflect = reflect_package;
using sort = sort_package;
using strings = strings_package;
using sync = sync_package;
using unicode = unicode_package;
using utf8 = go.unicode.utf8_package;
using go.unicode;

partial class json_package {

internal static readonly @string patchStrategyTagKey = "patchStrategy"u8;
internal static readonly @string patchMergeKeyTagKey = "patchMergeKey"u8;

public static (reflect.Type elemType, slice<@string> patchStrategies, @string patchMergeKey, error e) LookupPatchMetadataForStruct(reflect.Type t, @string jsonField) {
    reflect.Type elemType = default;
    slice<@string> patchStrategies = default;
    @string patchMergeKey = default;
    error e = default;

    if (t.Kind() == reflect.Pointer) {
        t = t.Elem();
    }

    if (t.Kind() != reflect.Struct) {
        e = fmt.Errorf("merging an object in json but data type is not struct, instead is: %s"u8,
            t.Kind().String());
        return (elemType, patchStrategies, patchMergeKey, e);
    }
    var jf = slice<byte>(jsonField);
    ж<field> f = default;
    var fields = cachedTypeFields(t);
    foreach (var i in range(len(fields))) {
        var ff = Ꮡ(fields, i);
        if (bytes.Equal(ff.nameBytes, jf)) {
            f = ff;
            break;
        }
        if (f == nil && ff.equalFold(ff.nameBytes, jf)) {
            f = ff;
        }
    }
    if (f != nil) {
        var tjf = t.Field(f.index[0]);
        for (nint i = 1; i < len(f.index); i++) {
            tjf = tjf.Type.Field(f.index[i]);
        }
        @string patchStrategy = tjf.Tag.Get(patchStrategyTagKey);
        patchMergeKey = tjf.Tag.Get(patchMergeKeyTagKey);
        patchStrategies = strings.Split(patchStrategy, ",");
        elemType = tjf.Type;
        return (elemType, patchStrategies, patchMergeKey, e);
    }
    e = fmt.Errorf("unable to find api field in struct %s for the json field %q"u8, t.Name(), jsonField);
    return (elemType, patchStrategies, patchMergeKey, e);
}

partial struct field {
    internal @string name;
    internal slice<byte> nameBytes;
    internal Func<slice<byte>, slice<byte>, bool> equalFold;
    internal bool tag;
    internal slice<nint> index;
    internal reflect.Type typ;
    internal bool omitEmpty;
    internal bool quoted;
}

internal static @string String⁔(/*this*/ field f) {
    return fmt.Sprintf("{name: %s, type: %v, tag: %v, index: %v, omitEmpty: %v, quoted: %v}"u8, f.name, f.typ, f.tag, f.index, f.omitEmpty, f.quoted);
}

internal static field fillField(field f) {
    f.nameBytes = slice<byte>(f.name);
    f.equalFold = foldFunc(f.nameBytes);
    return f;
}

partial struct byName /*[]field*/;

internal static nint Len⁔(/*this*/ byName x) { return len(x); }

internal static void Swap⁔(/*this*/ byName x, nint i, nint j) { (x[i], x[j]) = (x[j], x[i]); }

internal static bool Less⁔(/*this*/ byName x, nint i, nint j) {
    if (x[i].name != x[j].name) {
        return x[i].name < x[j].name;
    }
    if (len(x[i].index) != len(x[j].index)) {
        return len(x[i].index) < len(x[j].index);
    }
    if (x[i].tag != x[j].tag) {
        return x[i].tag;
    }
    return ((byIndex)(slice<field>)(x)).Less(i, j);
}

partial struct byIndex /*[]field*/;

internal static nint Len⁔(/*this*/ byIndex x) { return len(x); }

internal static void Swap⁔(/*this*/ byIndex x, nint i, nint j) { (x[i], x[j]) = (x[j], x[i]); }

internal static bool Less⁔(/*this*/ byIndex x, nint i, nint j) {
    foreach (var (k, xik) in range(x[i].index)) {
        if (k >= len(x[j].index)) {
            return false;
        }
        if (xik != x[j].index[k]) {
            return xik < x[j].index[k];
        }
    }
    return len(x[i].index) < len(x[j].index);
}

internal static slice<field> typeFields(reflect.Type t) {
    var current = slice<field>([]);
    var next = slice<field>([new(typ: t)]);

    var count = new map<reflect.Type, nint>{};
    var nextCount = new map<reflect.Type, nint>{};

    var visited = new map<reflect.Type, bool>{};

    slice<field> fields = default;

    while (len(next) > 0) {
        (current, next) = (next, current[..0]);
        (count, nextCount) = (nextCount, new map<reflect.Type, nint>{});

        foreach (var (_, f) in range(current)) {
            if (visited[f.typ]) {
                continue;
            }
            visited[f.typ] = true;

            for (nint i = 0; i < f.typ.NumField(); i++) {
                var sf = f.typ.Field(i);
                if (sf.PkgPath != ""u8) {
                    continue;
                }
                @string tag = sf.Tag.Get("json");
                if (tag == "-"u8) {
                    continue;
                }
                var (name, opts) = parseTag(tag);
                if (!isValidTag(name)) {
                    name = "";
                }
                var index = new slice<nint>(len(f.index) + 1);
                copy(index, f.index);
                index[len(f.index)] = i;

                var ft = sf.Type;
                if (ft.Name() == ""u8 && ft.Kind() == reflect.Pointer) {
                    ft = ft.Elem();
                }

                if (name != ""u8 || !sf.Anonymous || ft.Kind() != reflect.Struct) {
                    var tagged = name != ""u8;
                    if (name == ""u8) {
                        name = sf.Name;
                    }
                    fields = append(fields, fillField(new field(
                        name: name,
                        tag: tagged,
                        index: index,
                        typ: ft,
                        omitEmpty: opts.Contains("omitempty"),
                        quoted: opts.Contains("string")
                    )));
                    if (count[f.typ] > 1) {
                        fields = append(fields, fields[len(fields) - 1]);
                    }
                    continue;
                }

                nextCount[ft]++;
                if (nextCount[ft] == 1) {
                    next = append(next, fillField(new field(name: ft.Name(), index: index, typ: ft)));
                }
            }
        }
    }

    sort.Sort((byName)fields);

    var @out = fields[..0];
    for ((nint advance, nint i) = (0, 0); i < len(fields); i += advance) {
        var fi = fields[i];
        @string name = fi.name;
        for (advance = 1; i + advance < len(fields); advance++) {
            var fj = fields[i + advance];
            if (fj.name != name) {
                break;
            }
        }
        if (advance == 1) {
            @out = append(@out, fi);
            continue;
        }
        var (dominant, ok) = dominantField(fields.slice(i, i + advance));
        if (ok) {
            @out = append(@out, dominant);
        }
    }

    fields = @out;
    sort.Sort((byIndex)fields);

    return fields;
}

internal static (field, bool) dominantField(slice<field> fields) {
    nint length = len(fields[0].index);
    nint tagged = -1;
    foreach (var (i, f) in range(fields)) {
        if (len(f.index) > length) {
            fields = fields.slice(0, i);
            break;
        }
        if (f.tag) {
            if (tagged >= 0) {
                return (new field(), false);
            }
            tagged = i;
        }
    }
    if (tagged >= 0) {
        return (fields[tagged], true);
    }
    if (len(fields) > 1) {
        return (new field(), false);
    }
    return (fields[0], true);
}


partial struct fieldCacheᴛ1 /*dyn*/ {
    /*embed*/ public sync_package.RWMutex RWMutex;
    internal map<reflect.Type, slice<field>> m;
}
internal static readonly ж<fieldCacheᴛ1> ᏑfieldCache = new StaticBox<fieldCacheᴛ1>(new fieldCacheᴛ1(nil));
internal static ref fieldCacheᴛ1 fieldCache => ref ((StaticBox<fieldCacheᴛ1>)ᏑfieldCache).ValueSlot;

internal static slice<field> cachedTypeFields(reflect.Type t) {
    ᏑfieldCache.of(fieldCacheᴛ1.ᏑRWMutex).RLock();
    var f = fieldCache.m[t];
    ᏑfieldCache.of(fieldCacheᴛ1.ᏑRWMutex).RUnlock();
    if (f != nil) {
        return f;
    }

    f = typeFields(t);
    if (f == nil) {
        f = [];
    }

    ᏑfieldCache.of(fieldCacheᴛ1.ᏑRWMutex).Lock();
    if (fieldCache.m == nil) {
        fieldCache.m = new map<reflect.Type, slice<field>>{};
    }
    fieldCache.m[t] = f;
    ᏑfieldCache.of(fieldCacheᴛ1.ᏑRWMutex).Unlock();
    return f;
}

internal static bool isValidTag(@string s) {
    if (s == ""u8) {
        return false;
    }
    foreach (var (_, c) in s) {
        switch (ᐧ) {
        case {} when strings.ContainsRune("!#$%&()*+-./:<=>?@[]^_{|}~ ", c): {
            break;
        }
        default: {
            if (!unicode.IsLetter(c) && !unicode.IsDigit(c)) {
                return false;
            }
            break;
        }}

    }
    return true;
}

internal const byte caseMask = /* ^byte(0x20) */ 223;
internal static UntypedInt kelvin => /* '\u212a' */ 8490;
internal static UntypedInt smallLongEss => /* '\u017f' */ 383;

internal static Func<slice<byte>, slice<byte>, bool> foldFunc(slice<byte> s) {
    var nonLetter = false;
    var special = false;
    foreach (var (_, b) in range(s)) {
        if (b >= utf8.RuneSelf) {
            return bytes.EqualFold;
        }
        var upper = (byte)(b & caseMask);
        if (upper < 'A' || upper > 'Z') {
            nonLetter = true;
        } else if (upper == 'K' || upper == 'S') {
            special = true;
        }
    }
    if (special) {
        return equalFoldRight;
    }
    if (nonLetter) {
        return asciiEqualFold;
    }
    return simpleLetterEqualFold;
}

internal static bool equalFoldRight(slice<byte> s, slice<byte> t) {
    foreach (var (_, sb) in range(s)) {
        if (len(t) == 0) {
            return false;
        }
        var tb = t[0];
        if (tb < utf8.RuneSelf) {
            if (sb != tb) {
                var sbUpper = (byte)(sb & caseMask);
                if ('A' <= sbUpper && sbUpper <= 'Z') {
                    if (sbUpper != (byte)(tb & caseMask)) {
                        return false;
                    }
                } else {
                    return false;
                }
            }
            t = t[1..];
            continue;
        }
        var (tr, size) = utf8.DecodeRune(t);
        switch (sb) {
        case (byte)'s' or (byte)'S': {
            if (tr != smallLongEss) {
                return false;
            }
            break;
        }
        case (byte)'k' or (byte)'K': {
            if (tr != kelvin) {
                return false;
            }
            break;
        }
        default: {
            return false;
        }}

        t = t.slice(size);
    }
    if (len(t) > 0) {
        return false;
    }
    return true;
}

internal static bool asciiEqualFold(slice<byte> s, slice<byte> t) {
    if (len(s) != len(t)) {
        return false;
    }
    foreach (var (i, sb) in range(s)) {
        var tb = t[i];
        if (sb == tb) {
            continue;
        }
        if (('a' <= sb && sb <= 'z') || ('A' <= sb && sb <= 'Z')) {
            if ((byte)(sb & caseMask) != (byte)(tb & caseMask)) {
                return false;
            }
        } else {
            return false;
        }
    }
    return true;
}

internal static bool simpleLetterEqualFold(slice<byte> s, slice<byte> t) {
    if (len(s) != len(t)) {
        return false;
    }
    foreach (var (i, b) in range(s)) {
        if ((byte)(b & caseMask) != (byte)(t[i] & caseMask)) {
            return false;
        }
    }
    return true;
}

partial struct tagOptions /*@string*/;

internal static (@string, tagOptions) parseTag(@string tag) {
    nint idx = strings.Index(tag, ","); if (idx != -1) {
        return (tag.slice(0, idx), (tagOptions)(tag.slice(idx + 1)));
    }
    return (tag, (tagOptions)(@string)""u8);
}

internal static bool Contains⁔(/*this*/ tagOptions o, @string optionName) {
    if (len(o) == 0) {
        return false;
    }
    @string s = (@string)o;
    while (s != ""u8) {
        @string next = default;
        nint i = strings.Index(s, ",");
        if (i >= 0) {
            (s, next) = (s.slice(0, i), s.slice(i + 1));
        }
        if (s == optionName) {
            return true;
        }
        s = next;
    }
    return false;
}

} // end json_package
