// Copyright (c) Faye Amacker. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace go.github.com.fxamacker.cbor.v2;

using reflect = reflect_package;
using sort = sort_package;
using strconv = strconv_package;
using strings = strings_package;

partial class cbor_package {

partial struct field {
    internal @string name;
    internal int64 nameAsInt;
    internal slice<nint> idx;
    internal reflect.Type typ;
    internal bool keyAsInt;
    internal bool tagged;
    internal bool omitEmpty;
    internal bool omitZero;
}

partial struct fields /*[]ж<field>*/;

partial struct encodingField {
    /*embed*/ internal field field;
    internal slice<byte> cborName;
    internal slice<byte> cborNameByteString;
    internal encodeFunc ef;
    internal isEmptyFunc ief;
    internal isZeroFunc izf;
}

partial struct encodingFields /*[]ж<encodingField>*/;

partial struct decodingField {
    /*embed*/ internal field field;
    internal ж<typeInfo> typInfo;
}

partial struct decodingFields /*[]ж<decodingField>*/;

partial struct indexFieldSorter {
    internal fields fields;
}

internal static nint Len⁔(/*this*/ ref indexFieldSorter x) {
    return len(x.fields);
}

internal static void Swap⁔(/*this*/ ref indexFieldSorter x, nint i, nint j) {
    (x.fields[i], x.fields[j]) = (x.fields[j], x.fields[i]);
}

internal static bool Less⁔(/*this*/ ref indexFieldSorter x, nint i, nint j) {
    var (iIdx, jIdx) = (x.fields[i].idx, x.fields[j].idx);
    for (nint k = 0; k < len(iIdx) && k < len(jIdx); k++) {
        if (iIdx[k] != jIdx[k]) {
            return iIdx[k] < jIdx[k];
        }
    }
    return len(iIdx) < len(jIdx);
}

partial struct nameLevelAndTagFieldSorter {
    internal fields fields;
}

internal static nint Len⁔(/*this*/ ref nameLevelAndTagFieldSorter x) {
    return len(x.fields);
}

internal static void Swap⁔(/*this*/ ref nameLevelAndTagFieldSorter x, nint i, nint j) {
    (x.fields[i], x.fields[j]) = (x.fields[j], x.fields[i]);
}

internal static bool Less⁔(/*this*/ ref nameLevelAndTagFieldSorter x, nint i, nint j) {
    var (fi, fj) = (x.fields[i], x.fields[j]);
    if (fi.name != fj.name) {
        return fi.name < fj.name;
    }
    if (fi.keyAsInt != fj.keyAsInt) {
        return fi.keyAsInt;
    }
    if (len(fi.idx) != len(fj.idx)) {
        return len(fi.idx) < len(fj.idx);
    }
    if (fi.tagged != fj.tagged) {
        return fi.tagged;
    }
    return i < j;
}

internal static (fields flds, @string structOptions) getFields(reflect.Type t) {
    fields flds = default;
    @string structOptions = default;

    {
        var (f, ok) = t.FieldByName("_"); if (ok) {
            @string tag = f.Tag.Get("cbor");
            if (tag != "-"u8) {
                structOptions = tag;
            }
        }
    }

    (flds, var nTypes) = appendFields(t, default, default, default);

    if (len(nTypes) > 0) {
        map<reflect.Type, slice<slice<nint>>> cTypes = default;
        var vTypes = new map<reflect.Type, bool>{[t] = true};

        while (len(nTypes) > 0) {
            (cTypes, nTypes) = (nTypes, default);

            foreach (var (tΔ1, idx) in cTypes) {
                if (len(idx) > 1) {
                    continue;
                }

                if (vTypes[tΔ1]) {
                    continue;
                }
                vTypes[tΔ1] = true;

                (flds, nTypes) = appendFields(tΔ1, idx[0], flds, nTypes);
            }
        }
    }

    foreach (var (_, f) in range<ж<field>>(flds)) {
        if (f.keyAsInt) {
            var (nameAsInt, err) = strconv.Atoi(f.name);
            if (err != nil) {
                continue;
            }
            f.nameAsInt = (int64)nameAsInt;
            f.name = strconv.Itoa(nameAsInt);
        }
    }

    sort.Sort(new nameLevelAndTagFieldSorterжInterface(Ꮡ(new nameLevelAndTagFieldSorter(flds))));

    nint j = 0;
    for (nint i = 0; i < len(flds); ) {
        @string name = flds[i].name;
        var keyAsInt = flds[i].keyAsInt;
        if (i == len(flds) - 1 || name != flds[i + 1].name || flds[i + 1].keyAsInt != keyAsInt || len(flds[i].idx) < len(flds[i + 1].idx) || (flds[i].tagged && !flds[i + 1].tagged)) {
            flds[j] = flds[i];
            j++;
        }

        for (i++; i < len(flds) && name == flds[i].name && keyAsInt == flds[i].keyAsInt; i++) {
        }
    }
    if (j != len(flds)) {
        flds = flds.slice(0, j);
    }

    sort.Sort(new indexFieldSorterжInterface(Ꮡ(new indexFieldSorter(flds))));

    return (flds, structOptions);
}

internal static (fields _flds, map<reflect.Type, slice<slice<nint>>> _nTypes) appendFields(reflect.Type t, slice<nint> idx, fields flds, map<reflect.Type, slice<slice<nint>>> nTypes) {
    for (nint i = 0; i < t.NumField(); i++) {
        var f = t.Field(i);

        var ft = f.Type;
        while (ft.Kind() == reflect.Pointer) {
            ft = ft.Elem();
        }

        if (!isFieldExportable(f, ft.Kind())) {
            continue;
        }

        var cborTag = true;
        @string tag = f.Tag.Get("cbor");
        if (tag == ""u8) {
            tag = f.Tag.Get("json");
            cborTag = false;
        }
        if (tag == "-"u8) {
            continue;
        }

        ref var tagged = ref heap<bool>(tag != ""u8, out var Ꮡtagged);

        @string tagFieldName = default;
        ref var omitempty = ref heap(new bool(), out var Ꮡomitempty);
        ref var omitzero = ref heap(new bool(), out var Ꮡomitzero);
        ref var keyasint = ref heap(new bool(), out var Ꮡkeyasint);
        for (nint j = 0; tag != ""u8; j++) {
            @string token = default;
            nint idxΔ1 = strings.IndexByte(tag, (byte)',');
            if (idxΔ1 == -1) {
                (token, tag) = (tag, "");
            } else {
                (token, tag) = (tag.slice(0, idxΔ1), tag.slice(idxΔ1 + 1));
            }
            if (j == 0) {
                tagFieldName = token;
            } else {
                switch (ᐧ) {
                case {} when token == "omitempty"u8: {
                    omitempty = true;
                    break;
                }
                case {} when token == "omitzero"u8: {
                    if (cborTag || jsonStdlibSupportsOmitzero) {
                        omitzero = true;
                    }
                    break;
                }
                case {} when token == "keyasint"u8: {
                    keyasint = true;
                    break;
                }}

            }
        }

        ref var fieldName = ref heap<@string>(tagFieldName, out var ᏑfieldName);
        if (tagFieldName == ""u8) {
            fieldName = f.Name;
        }

        var fIdx = new slice<nint>(len(idx) + 1);
        copy(fIdx, idx);
        fIdx[len(fIdx) - 1] = i;

        if (!f.Anonymous || ft.Kind() != reflect.Struct || tagFieldName != ""u8) {
            flds = append(flds, Ꮡ(new field(
                name: fieldName,
                idx: fIdx,
                typ: f.Type,
                omitEmpty: omitempty,
                omitZero: omitzero,
                keyAsInt: keyasint,
                tagged: tagged)));
        } else {
            if (nTypes == nil) {
                nTypes = new map<reflect.Type, slice<slice<nint>>>();
            }
            nTypes[ft] = append(nTypes[ft], fIdx);
        }
    }

    return (flds, nTypes);
}

internal static bool isFieldExportable(reflect.StructField f, reflect.Kind fk) {
    return f.IsExported() || (f.Anonymous && fk == reflect.Struct);
}

internal delegate (reflect.Value, error) embeddedFieldNullPtrFunc(reflect.Value _);

internal static (reflect.Value fv, error err) getFieldValue(reflect.Value v, slice<nint> idx, embeddedFieldNullPtrFunc f) {
    reflect.Value fv = new(nil);
    error err = default;

    fv = v;
    foreach (var (i, n) in range(idx)) {
        fv = fv.Field(n);

        if (i < len(idx) - 1) {
            if (fv.Kind() == reflect.Pointer && fv.Type().Elem().Kind() == reflect.Struct) {
                if (fv.IsNil()) {
                    (fv, err) = f(fv);
                    if (err != nil || !fv.IsValid()) {
                        return (fv, err);
                    }
                }
                fv = fv.Elem();
            }
        }
    }
    return (fv, default);
}

} // end cbor_package
