/*
Copyright 2018 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.sigs.k8s.io.structured_merge_diff.v6;

using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using strconv = strconv_package;
using strings = strings_package;
using jsoniter = github.com.json_iterator.go.jsoniter_package;
using value = global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;
using github.com.json_iterator.go;
using global::go.sigs.k8s.io.structured_merge_diff.v6;

partial class fieldpath_package {

public static error ErrUnknownPathElementType = errors.New("unknown path element type");

internal static readonly @string peField = "f"u8;
internal static readonly @string peValue = "v"u8;
internal static readonly @string peIndex = "i"u8;
internal static readonly @string peKey = "k"u8;
internal static readonly @string peSeparator = ":"u8;

internal static slice<byte> peFieldSepBytes = slice<byte>(peField + peSeparator);
internal static slice<byte> peValueSepBytes = slice<byte>(peValue + peSeparator);
internal static slice<byte> peIndexSepBytes = slice<byte>(peIndex + peSeparator);
internal static slice<byte> peKeySepBytes = slice<byte>(peKey + peSeparator);
internal static slice<byte> peSepBytes = slice<byte>(peSeparator);

internal static (value.Value, error) readJSONIter(ж<jsoniter.Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    var v = Ꮡiter.Read();
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        return (default, iter.Error);
    }
    return (value.NewValueInterface(v), default);
}

internal static partial void writeJSONStream(value.Value v, ж<jsoniter.Stream> stream) {
    stream.WriteVal(v.Unstructured());
}

public static (PathElement, error) DeserializePathElement(@string s) { GoFrame ᒐ = default; try {
    var b = slice<byte>(s);
    if (len(b) < 2) {
        return (new PathElement(), errors.New("key must be 2 characters long:"));
    }
    var typeSep = b[..2];
    b = b[2..];
    if (typeSep[1] != peSepBytes[0]) {
        return (new PathElement(), fmt.Errorf("missing colon: %v"u8, s));
    }
    switch (typeSep[0]) {
    case var ᴛ when ᴛ == peFieldSepBytes[0]: {
        ref var str = ref heap<@string>(s[2..], out var Ꮡstr);
        return (new PathElement(
            FieldName: Ꮡstr
        ), default);
    }
    case var ᴛ when ᴛ == peValueSepBytes[0]: {
        var iter = readPool.BorrowIterator(b);
        defer(readPool.ReturnIterator, iter, ref ᒐ);
        ref var v = ref heap<value.Value>(out var Ꮡv);
        (v, var err) = readJSONIter(iter);
        if (err != nil) {
            return (new PathElement(), err);
        }
        iter.WhatIsNext(); if (!AreEqual(iter.Error, io.EOF)) {
            if (iter.Error == nil) {
                iter.ReportError("managedFields parsing", "unexpected trailing data after JSON object");
            }
            return (new PathElement(), iter.Error);
        }
        return (new PathElement(Value: Ꮡv), default);
    }
    case var ᴛ when ᴛ == peKeySepBytes[0]: {
        var iter = readPool.BorrowIterator(b);
        defer(readPool.ReturnIterator, iter, ref ᒐ);
        ref var fields = ref heap<value.FieldList>(new value.FieldList(new value.Field[]{}.slice()), out var Ꮡfields);

        iter.ReadObjectCB([GoFunc("DeserializePathElement.func1")] (ж<jsoniter.Iterator> iterΔ1, @string key) => {
            var (v, err) = readJSONIter(iterΔ1);
            if (err != nil) {
                iterΔ1.Error = err;
                return false;
            }
            Ꮡfields.ValueSlot = append(Ꮡfields.ValueSlot, new value.Field(Name: key, Value: v));
            return true;
        });
        iter.WhatIsNext(); if (!AreEqual(iter.Error, io.EOF)) {
            if (iter.Error == nil) {
                iter.ReportError("managedFields parsing", "unexpected trailing data after JSON object");
            }
            return (new PathElement(), iter.Error);
        }
        fields.Sort();
        return (new PathElement(Key: Ꮡfields), default);
    }
    case var ᴛ when ᴛ == peIndexSepBytes[0]: {
        ref var i = ref heap<nint>(out var Ꮡi);
        (i, var err) = strconv.Atoi(s[2..]);
        if (err != nil) {
            return (new PathElement(), err);
        }
        return (new PathElement(
            Index: Ꮡi
        ), default);
    }
    default: {
        return (new PathElement(), ErrUnknownPathElementType);
    }}

} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static jsoniter.IteratorPool readPool = jsoniter.NewIterator(jsoniter.ConfigCompatibleWithStandardLibrary).Pool();
internal static jsoniter.StreamPool writePool = jsoniter.NewStream(jsoniter.ConfigCompatibleWithStandardLibrary, default, 1024).Pool();

public static (@string, error) SerializePathElement(PathElement pe) {
    ref var buf = ref heap<strings.Builder>(new strings.Builder(), out var Ꮡbuf);
    var err = serializePathElementToWriter(new strings_BuilderжWriter(Ꮡbuf), pe);
    return (buf.String(), err);
}

internal static error serializePathElementToWriter(io.Writer w, PathElement pe) { GoFrame ᒐ = default; try {
    var stream = writePool.BorrowStream(w);
    defer(writePool.ReturnStream, stream, ref ᒐ);
    switch (ᐧ) {
    case {} when pe.FieldName != nil: {
        var (_, errΔ5) = stream.Write(peFieldSepBytes); if (errΔ5 != nil) {
            return errΔ5;
        }
        stream.WriteRaw(pe.FieldName.Value);
        break;
    }
    case {} when pe.Key != nil: {
        var (_, errΔ6) = stream.Write(peKeySepBytes); if (errΔ6 != nil) {
            return errΔ6;
        }
        stream.WriteObjectStart();

        foreach (var (i, field) in range<value.Field>(pe.Key.ValueSlot)) {
            if (i > 0) {
                stream.WriteMore();
            }
            stream.WriteObjectField(field.Name);
            writeJSONStream(field.Value, stream);
        }
        stream.WriteObjectEnd();
        break;
    }
    case {} when pe.Value != nil: {
        var (_, errΔ7) = stream.Write(peValueSepBytes); if (errΔ7 != nil) {
            return errΔ7;
        }
        writeJSONStream(pe.Value.ValueSlot, stream);
        break;
    }
    case {} when pe.Index != nil: {
        var (_, errΔ8) = stream.Write(peIndexSepBytes); if (errΔ8 != nil) {
            return errΔ8;
        }
        stream.WriteInt(pe.Index.Value);
        break;
    }
    default: {
        return errors.New("invalid PathElement");
    }}

    var b = stream.Buffer();
    var err = stream.Flush();
    stream.SetBuffer(b[..0]);
    return err;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end fieldpath_package
