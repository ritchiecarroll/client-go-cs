// Copyright (c) Faye Amacker. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace go.github.com.fxamacker.cbor.v2;

using bytes = bytes_package;
using errors = errors_package;
using fmt = fmt_package;
using reflect = reflect_package;
using sort = sort_package;
using strconv = strconv_package;
using strings = strings_package;
using sync = sync_package;

partial class cbor_package {

partial struct encodeFuncs {
    internal encodeFunc ef;
    internal isEmptyFunc ief;
    internal isZeroFunc izf;
}

internal static readonly ж<sync.Map> ᏑdecodingStructTypeCache = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map decodingStructTypeCache => ref ((StaticBox<sync.Map>)ᏑdecodingStructTypeCache).ValueSlot;
internal static readonly ж<sync.Map> ᏑencodingStructTypeCache = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map encodingStructTypeCache => ref ((StaticBox<sync.Map>)ᏑencodingStructTypeCache).ValueSlot;
internal static readonly ж<sync.Map> ᏑencodeFuncCache = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map encodeFuncCache => ref ((StaticBox<sync.Map>)ᏑencodeFuncCache).ValueSlot;
internal static readonly ж<sync.Map> ᏑtypeInfoCache = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map typeInfoCache => ref ((StaticBox<sync.Map>)ᏑtypeInfoCache).ValueSlot;

partial struct specialType /*num:nint*/;

internal static specialType specialTypeNone => /* iota */ 0;
internal static specialType specialTypeUnmarshalerIface => 1;
internal static specialType specialTypeUnexportedUnmarshalerIface => 2;
internal static specialType specialTypeEmptyIface => 3;
internal static specialType specialTypeIface => 4;
internal static specialType specialTypeTag => 5;
internal static specialType specialTypeTime => 6;
internal static specialType specialTypeJSONUnmarshalerIface => 7;

partial struct typeInfo {
    internal ж<typeInfo> elemTypeInfo;
    internal ж<typeInfo> keyTypeInfo;
    internal reflect.Type typ;
    internal reflect.Kind kind;
    internal reflect.Type nonPtrType;
    internal reflect.Kind nonPtrKind;
    internal specialType spclType;
}

internal static ж<typeInfo> newTypeInfo(reflect.Type t) {
    ref var tInfo = ref heap<typeInfo>(new typeInfo(typ: t, kind: t.Kind()), out var ᏑtInfo);

    while (t.Kind() == reflect.Pointer) {
        t = t.Elem();
    }

    reflect.Kind k = t.Kind();

    tInfo.nonPtrType = t;
    tInfo.nonPtrKind = k;

    if (k == reflect.Interface) {
        if (t.NumMethod() == 0) {
            tInfo.spclType = specialTypeEmptyIface;
        } else {
            tInfo.spclType = specialTypeIface;
        }
    } else if (AreEqual(t, typeTag)) {
        tInfo.spclType = specialTypeTag;
    } else if (AreEqual(t, typeTime)) {
        tInfo.spclType = specialTypeTime;
    } else if (reflect.PointerTo(t).Implements(typeUnexportedUnmarshaler)) {
        tInfo.spclType = specialTypeUnexportedUnmarshalerIface;
    } else if (reflect.PointerTo(t).Implements(typeUnmarshaler)) {
        tInfo.spclType = specialTypeUnmarshalerIface;
    } else if (reflect.PointerTo(t).Implements(typeJSONUnmarshaler)) {
        tInfo.spclType = specialTypeJSONUnmarshalerIface;
    }

    switch (k) {
    case var ᴛ when ᴛ == reflect.Array || ᴛ == reflect.Slice: {
        tInfo.elemTypeInfo = getTypeInfo(t.Elem());
        break;
    }
    case var ᴛ when ᴛ == reflect.Map: {
        tInfo.keyTypeInfo = getTypeInfo(t.Key());
        tInfo.elemTypeInfo = getTypeInfo(t.Elem());
        break;
    }}

    return ᏑtInfo;
}

partial struct decodingStructType {
    internal decodingFields fields;
    internal map<@string, nint> fieldIndicesByName;
    internal map<int64, nint> fieldIndicesByIntKey;
    internal error err;
    internal bool toArray;
}

internal static (ж<decodingStructType>, error) getDecodingStructType(reflect.Type t) {
    var (v, _) = ᏑdecodingStructTypeCache.Load(t); if (v != nil) {
        var structTypeΔ1 = v._<ж<decodingStructType>>();
        if (structTypeΔ1.err != nil) {
            return (default, structTypeΔ1.err);
        }
        return (structTypeΔ1, default);
    }

    var (flds, structOptions) = getFields(t);

    var toArray = hasToArrayOption(structOptions);

    if (toArray) {
        return getDecodingStructToArrayType(t, flds);
    }

    var fieldIndicesByName = new map<@string, nint>(len(flds));
    map<int64, nint> fieldIndicesByIntKey = default;

    var decFlds = new decodingFields(len(flds));
    foreach (var (i, f) in range<ж<field>>(flds)) {
        if (f.keyAsInt && f.nameAsInt == 0) {
            var (_, numErr) = strconv.Atoi(f.name); if (numErr != nil) {
                var evalᴛ1 = numErr.Error();
                var structTypeΔ2 = Ꮡ(new decodingStructType(
                    err: errors.New("cbor: failed to parse field name \""u8 + f.name + "\" to int ("u8 + evalᴛ1 + ")"u8)
                ));
                ᏑdecodingStructTypeCache.Store(t, structTypeΔ2.OrTypedNil());
                return (default, structTypeΔ2.err);
            }
        }

        if (f.keyAsInt) {
            if (fieldIndicesByIntKey == nil) {
                fieldIndicesByIntKey = new map<int64, nint>(len(flds));
            }
            var (_, ok) = fieldIndicesByIntKey[f.nameAsInt, ꟷ]; if (ok) {
                var structTypeΔ3 = Ꮡ(new decodingStructType(
                    err: fmt.Errorf("cbor: two or more fields of %v have the same keyasint value %d"u8, t, f.nameAsInt)
                ));
                ᏑdecodingStructTypeCache.Store(t, structTypeΔ3.OrTypedNil());
                return (default, structTypeΔ3.err);
            }
            fieldIndicesByIntKey[f.nameAsInt] = i;
        } else {
            var (_, ok) = fieldIndicesByName[f.name, ꟷ]; if (ok) {
                var structTypeΔ4 = Ꮡ(new decodingStructType(
                    err: fmt.Errorf("cbor: two or more fields of %v have the same name %q"u8, t, f.name)
                ));
                ᏑdecodingStructTypeCache.Store(t, structTypeΔ4.OrTypedNil());
                return (default, structTypeΔ4.err);
            }
            fieldIndicesByName[f.name] = i;
        }

        var evalᴛ2 = getTypeInfo(f.typ);
        decFlds[i] = Ꮡ(new decodingField(
            field: f.Value,
            typInfo: evalᴛ2
        ));
    }

    var structType = Ꮡ(new decodingStructType(
        fields: decFlds,
        fieldIndicesByName: fieldIndicesByName,
        fieldIndicesByIntKey: fieldIndicesByIntKey
    ));
    ᏑdecodingStructTypeCache.Store(t, structType.OrTypedNil());
    return (structType, default);
}

internal static (ж<decodingStructType>, error) getDecodingStructToArrayType(reflect.Type t, fields flds) {
    var decFlds = new decodingFields(len(flds));
    foreach (var (i, f) in range<ж<field>>(flds)) {
        if (f.keyAsInt && f.nameAsInt == 0) {
            var (_, numErr) = strconv.Atoi(f.name); if (numErr != nil) {
                var evalᴛ1 = numErr.Error();
                var structTypeΔ1 = Ꮡ(new decodingStructType(
                    err: errors.New("cbor: failed to parse field name \""u8 + f.name + "\" to int ("u8 + evalᴛ1 + ")"u8)
                ));
                ᏑdecodingStructTypeCache.Store(t, structTypeΔ1.OrTypedNil());
                return (default, structTypeΔ1.err);
            }
        }

        var evalᴛ2 = getTypeInfo(f.typ);
        decFlds[i] = Ꮡ(new decodingField(
            field: f.Value,
            typInfo: evalᴛ2
        ));
    }

    var structType = Ꮡ(new decodingStructType(
        fields: decFlds,
        toArray: true
    ));
    ᏑdecodingStructTypeCache.Store(t, structType.OrTypedNil());
    return (structType, default);
}

partial struct encodingStructType {
    internal encodingFields fields;
    internal encodingFields bytewiseFields;
    internal encodingFields lengthFirstFields;
    internal slice<nint> omitEmptyFieldsIdx;
    internal error err;
    internal bool toArray;
}

internal static encodingFields getFields⁔(/*this*/ ref encodingStructType st, ж<encMode> Ꮡem) {
    ref var em = ref Ꮡem.DerefOrNull();

    switch (em.sort) {
    case var ᴛ when ᴛ == SortNone || ᴛ == SortFastShuffle: {
        return st.fields;
    }
    case var ᴛ when ᴛ == SortLengthFirst: {
        return st.lengthFirstFields;
    }
    default: {
        return st.bytewiseFields;
    }}

}

partial struct bytewiseFieldSorter {
    internal encodingFields fields;
}

internal static nint Len⁔(/*this*/ ref bytewiseFieldSorter x) {
    return len(x.fields);
}

internal static void Swap⁔(/*this*/ ref bytewiseFieldSorter x, nint i, nint j) {
    (x.fields[i], x.fields[j]) = (x.fields[j], x.fields[i]);
}

internal static bool Less⁔(/*this*/ ref bytewiseFieldSorter x, nint i, nint j) {
    return bytes.Compare(x.fields[i].cborName, x.fields[j].cborName) < 0;
}

partial struct lengthFirstFieldSorter {
    internal encodingFields fields;
}

internal static nint Len⁔(/*this*/ ref lengthFirstFieldSorter x) {
    return len(x.fields);
}

internal static void Swap⁔(/*this*/ ref lengthFirstFieldSorter x, nint i, nint j) {
    (x.fields[i], x.fields[j]) = (x.fields[j], x.fields[i]);
}

internal static bool Less⁔(/*this*/ ref lengthFirstFieldSorter x, nint i, nint j) {
    if (len(x.fields[i].cborName) != len(x.fields[j].cborName)) {
        return len(x.fields[i].cborName) < len(x.fields[j].cborName);
    }
    return bytes.Compare(x.fields[i].cborName, x.fields[j].cborName) < 0;
}

internal static (ж<encodingStructType>, error) getEncodingStructType(reflect.Type t) { GoFrame ᒐ = default; try {
    var (v, _) = ᏑencodingStructTypeCache.Load(t); if (v != nil) {
        var structTypeΔ1 = v._<ж<encodingStructType>>();
        if (structTypeΔ1.err != nil) {
            return (default, structTypeΔ1.err);
        }
        return (structTypeΔ1, default);
    }

    var (flds, structOptions) = getFields(t);

    if (hasToArrayOption(structOptions)) {
        return getEncodingStructToArrayType(t, flds);
    }

    bool hasKeyAsInt = default;
    bool hasKeyAsStr = default;
    slice<nint> omitEmptyIdx = default;

    var encFlds = new encodingFields(len(flds));

    var e = getEncodeBuffer();
    defer(putEncodeBuffer, e, ref ᒐ);

    foreach (var (i, f) in range<ж<field>>(flds)) {
        encFlds[i] = Ꮡ(new encodingField(field: f.Value));
        var ef = encFlds[i];

        (ef.ef, ef.ief, ef.izf) = getEncodeFunc(f.typ);
        if (ef.ef == nil) {
            var structTypeΔ2 = Ꮡ(new encodingStructType(err: new UnsupportedTypeErrorжerror(Ꮡ(new UnsupportedTypeError(t)))));
            ᏑencodingStructTypeCache.Store(t, structTypeΔ2.OrTypedNil());
            return (default, structTypeΔ2.err);
        }

        if (f.keyAsInt) {
            if (f.nameAsInt == 0) {
                var (_, numErr) = strconv.Atoi(f.name); if (numErr != nil) {
                    var evalᴛ1 = numErr.Error();
                    var structTypeΔ3 = Ꮡ(new encodingStructType(
                        err: errors.New("cbor: failed to parse field name \""u8 + f.name + "\" to int ("u8 + evalᴛ1 + ")"u8)
                    ));
                    ᏑencodingStructTypeCache.Store(t, structTypeΔ3.OrTypedNil());
                    return (default, structTypeΔ3.err);
                }
            }
            var nameAsInt = f.nameAsInt;
            if (nameAsInt >= 0) {
                encodeHead(e, (byte)cborTypePositiveInt, (uint64)nameAsInt);
            } else {
                var n = nameAsInt * (-1) - 1;
                encodeHead(e, (byte)cborTypeNegativeInt, (uint64)n);
            }
            ef.cborName = new slice<byte>(e.Len());
            var evalᴛ2 = e.Bytes();
            copy(ef.cborName, evalᴛ2);
            e.Reset();

            hasKeyAsInt = true;
        } else {
            encodeHead(e, (byte)cborTypeTextString, (uint64)len(f.name));
            ef.cborName = new slice<byte>(e.Len() + len(f.name));
            var evalᴛ3 = e.Bytes();
            nint n = copy(ef.cborName, evalᴛ3);
            copy(ef.cborName.slice(n), f.name);
            e.Reset();

            ef.cborNameByteString = new slice<byte>(len(ef.cborName));
            copy(ef.cborNameByteString, ef.cborName);
            var evalᴛ4 = getAdditionalInformation(ef.cborNameByteString[0]);
            ef.cborNameByteString[0] = (byte)((byte)cborTypeByteString | evalᴛ4);

            hasKeyAsStr = true;
        }

        if (f.omitEmpty) {
            omitEmptyIdx = append(omitEmptyIdx, i);
        }
    }

    var bytewiseFields = new encodingFields(len(encFlds));
    copy(bytewiseFields, encFlds);
    sort.Sort(new bytewiseFieldSorterжInterface(Ꮡ(new bytewiseFieldSorter(bytewiseFields))));

    var lengthFirstFields = bytewiseFields;
    if (hasKeyAsInt && hasKeyAsStr) {
        lengthFirstFields = new encodingFields(len(encFlds));
        copy(lengthFirstFields, encFlds);
        sort.Sort(new lengthFirstFieldSorterжInterface(Ꮡ(new lengthFirstFieldSorter(lengthFirstFields))));
    }

    var structType = Ꮡ(new encodingStructType(
        fields: encFlds,
        bytewiseFields: bytewiseFields,
        lengthFirstFields: lengthFirstFields,
        omitEmptyFieldsIdx: omitEmptyIdx
    ));

    ᏑencodingStructTypeCache.Store(t, structType.OrTypedNil());
    return (structType, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (ж<encodingStructType>, error) getEncodingStructToArrayType(reflect.Type t, fields flds) {
    var encFlds = new encodingFields(len(flds));
    foreach (var (i, f) in range<ж<field>>(flds)) {
        encFlds[i] = Ꮡ(new encodingField(field: f.Value));
        var (ᴛ1, ᴛ2, ᴛ3) = getEncodeFunc(f.typ);
        (encFlds[i].ef, encFlds[i].ief, encFlds[i].izf) = (ᴛ1, ᴛ2, ᴛ3);
        if (encFlds[i].ef == nil) {
            var structTypeΔ1 = Ꮡ(new encodingStructType(err: new UnsupportedTypeErrorжerror(Ꮡ(new UnsupportedTypeError(t)))));
            ᏑencodingStructTypeCache.Store(t, structTypeΔ1.OrTypedNil());
            return (default, structTypeΔ1.err);
        }
    }

    var structType = Ꮡ(new encodingStructType(
        fields: encFlds,
        toArray: true
    ));
    ᏑencodingStructTypeCache.Store(t, structType.OrTypedNil());
    return (structType, default);
}

internal static (encodeFunc, isEmptyFunc, isZeroFunc) getEncodeFunc(reflect.Type t) {
    var (v, _) = ᏑencodeFuncCache.Load(t); if (v != nil) {
        var fs = v._<encodeFuncs>();
        return (fs.ef, fs.ief, fs.izf);
    }
    var (ef, ief, izf) = getEncodeFuncInternal(t);
    ᏑencodeFuncCache.Store(t, new encodeFuncs(ef, ief, izf));
    return (ef, ief, izf);
}

internal static ж<typeInfo> getTypeInfo(reflect.Type t) {
    var (v, _) = ᏑtypeInfoCache.Load(t); if (v != nil) {
        return v._<ж<typeInfo>>();
    }
    var tInfo = newTypeInfo(t);
    ᏑtypeInfoCache.Store(t, tInfo.OrTypedNil());
    return tInfo;
}

internal static bool hasToArrayOption(@string tag) {
    @string s = ",toarray";
    nint idx = strings.Index(tag, s);
    return idx >= 0 && (len(tag) == idx + len(s) || tag[idx + len(s)] == ',');
}

} // end cbor_package
