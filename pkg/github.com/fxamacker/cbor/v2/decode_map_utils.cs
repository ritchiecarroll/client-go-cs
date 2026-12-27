// Copyright (c) Faye Amacker. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace go.github.com.fxamacker.cbor.v2;

using strings = strings_package;

partial class cbor_package {

partial struct mapAction /*num:nint*/;

internal static mapAction mapActionParseValueAndContinue => /* iota */ 0;
internal static mapAction mapActionSkipValueAndContinue => 1;
internal static mapAction mapActionSkipAllAndReturnError => 2;

internal static mapAction checkDupField(ref decMode dm, slice<bool> foundFldIdx, nint i) {
    if (!foundFldIdx[i]) {
        foundFldIdx[i] = true;
        return mapActionParseValueAndContinue;
    }
    if (dm.dupMapKey == DupMapKeyEnforcedAPF) {
        return mapActionSkipAllAndReturnError;
    }
    return mapActionSkipValueAndContinue;
}

internal static (nint, bool) findStructFieldByKey(ref decodingStructType structType, slice<byte> keyBytes, bool caseInsensitive) {
    var (fldIdx, ok) = structType.fieldIndicesByName[builtin.tmpstring(keyBytes), ꟷ]; if (ok) {
        return (fldIdx, true);
    }
    if (caseInsensitive) {
        return findFieldCaseInsensitive(structType.fields, (@string)keyBytes);
    }
    return (-1, false);
}

internal static (nint, bool) findFieldCaseInsensitive(decodingFields flds, @string key) {
    nint keyLen = len(key);
    foreach (var (i, f) in range<ж<decodingField>>(flds)) {
        if (f.keyAsInt) {
            continue;
        }
        if (len(f.name) == keyLen && strings.EqualFold(f.name, key)) {
            return (i, true);
        }
    }
    return (-1, false);
}

internal static error handleUnmatchedMapKey(ж<decoder> Ꮡd, any key, nint i, nint count, bool hasSize, ref map<any, EmptyStruct> uks) {
    ref var d = ref Ꮡd.DerefOrNull();

    var errOnUnknownField = ((ExtraDecErrorCond)(d.dm.extraReturnErrors & ExtraDecErrorUnknownField)) > 0;

    if (errOnUnknownField) {
        return d.skipMapForUnknownField(i, count, hasSize);
    }

    if (d.dm.dupMapKey == DupMapKeyEnforcedAPF) {
        if (uks == nil) {
            uks = new map<any, EmptyStruct>();
        }
        var (_, dup) = (uks)[key, ꟷ]; if (dup) {
            return d.skipMapForDupKey(key, i, count, hasSize);
        }
        (uks)[key] = new EmptyStruct();
    }

    d.skip();
    return default;
}

} // end cbor_package
