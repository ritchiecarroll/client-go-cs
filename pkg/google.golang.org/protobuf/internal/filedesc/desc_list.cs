// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using math = math_package;
using sort = sort_package;
using sync = sync_package;
using genid = global::go.google.golang.org.protobuf.@internal.genid_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using descfmt = global::go.google.golang.org.protobuf.@internal.descfmt_package;
using errors = global::go.google.golang.org.protobuf.@internal.errors_package;
using pragma = global::go.google.golang.org.protobuf.@internal.pragma_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;

partial class filedesc_package {

partial struct FileImports /*[]global::go.google.golang.org.protobuf.reflect.protoreflect_package.FileImport*/;

internal static nint Len⁔(/*this*/ ref FileImports p) { return len(p); }
internal static protoreflect.FileImport Get⁔(/*this*/ ref FileImports p, nint i) { return (p)[i]; }
internal static partial void Format⁔(/*this*/ ж<FileImports> Ꮡp, fmt.State s, rune r) { descfmt.FormatList(s, r, new FileImportsжlist(Ꮡp)); }
internal static void ProtoInternal⁔(/*this*/ ref FileImports p, pragma.DoNotImplement _) { }

partial struct Names {
    public slice<protoreflect.Name> List;
    internal sync.Once once;
    internal map<protoreflect.Name, nint> has;
}

internal static nint Len⁔(/*this*/ ref Names p) { return len(p.List); }
internal static protoreflect.Name Get⁔(/*this*/ ref Names p, nint i) { return p.List[i]; }
internal static bool Has⁔(/*this*/ ж<Names> Ꮡp, protoreflect.Name s) { return Ꮡp.lazyInit().has[s] > 0; }
internal static partial void Format⁔(/*this*/ ж<Names> Ꮡp, fmt.State s, rune r) { descfmt.FormatList(s, r, new Namesжlist(Ꮡp)); }
internal static void ProtoInternal⁔(/*this*/ ref Names p, pragma.DoNotImplement _) { }
internal static ж<Names> lazyInit⁔(/*this*/ ж<Names> Ꮡp) {
    Ꮡp.Ꮡonce.Do([GoFunc("(*Names).lazyInit.func1")] () => {
        if (len(Ꮡp.Value.List) > 0) {
            Ꮡp.Value.has = new map<protoreflect.Name, nint>(len(Ꮡp.Value.List));
            foreach (var (_, s) in range(Ꮡp.Value.List)) {
                Ꮡp.Value.has[s] = Ꮡp.Value.has[s] + 1;
            }
        }
    });
    return Ꮡp;
}

internal static error CheckValid⁔(/*this*/ ж<Names> Ꮡp) {
    foreach (var (s, n) in Ꮡp.lazyInit().has) {
        switch (ᐧ) {
        case {} when n is > 1: {
            return errors.New("duplicate name: %q", s);
        }
        case {} when false && !s.IsValid(): {
            return errors.New("invalid name: %q", s);
        }}

    }
    return default;
}

partial struct EnumRanges {
    public /*[2]*/ slice<array<protoreflect.EnumNumber>> List;
    internal sync.Once once;
    internal /*[2]*/ slice<array<protoreflect.EnumNumber>> sorted;
}

internal static nint Len⁔(/*this*/ ref EnumRanges p) { return len(p.List); }
internal static /*[2]*/ array<protoreflect.EnumNumber> Get⁔(/*this*/ ref EnumRanges p, nint i) { return p.List[i].Clone(); }
internal static bool Has⁔(/*this*/ ж<EnumRanges> Ꮡp, protoreflect.EnumNumber n) {
    for (var ls = Ꮡp.lazyInit().sorted; len(ls) > 0; ) {
        nint i = len(ls) / 2;
        var r = ((enumRange)ls[i]).Clone();
        switch (ᐧ) {
        case {} when n < r.Start(): {
            ls = GoReflect.WithElemDims(ls.slice(0, i), 2);
            break;
        }
        case {} when n > r.End(): {
            ls = GoReflect.WithElemDims(ls.slice(i + 1), 2);
            break;
        }
        default: {
            return true;
        }}

    }
    return false;
}
internal static partial void Format⁔(/*this*/ ж<EnumRanges> Ꮡp, fmt.State s, rune r) { descfmt.FormatList(s, r, new EnumRangesжlist(Ꮡp)); }
internal static void ProtoInternal⁔(/*this*/ ref EnumRanges p, pragma.DoNotImplement _) { }
internal static ж<EnumRanges> lazyInit⁔(/*this*/ ж<EnumRanges> Ꮡp) {
    Ꮡp.Ꮡonce.Do([GoFunc("(*EnumRanges).lazyInit.func1")] () => {
        Ꮡp.Value.sorted = appendꓸꓸꓸ(Ꮡp.Value.sorted, Ꮡp.Value.List);
        sort.Slice(Ꮡp.Value.sorted.OrTypedNil(2L), [GoFunc("(*EnumRanges).lazyInit.func1.1")] (nint i, nint j) => Ꮡp.Value.sorted[i][0] < Ꮡp.Value.sorted[j][0]);
    });
    return Ꮡp;
}

internal static error CheckValid⁔(/*this*/ ж<EnumRanges> Ꮡp) {
    enumRange rp = default;
    foreach (var (i, vᴛ1) in range(Ꮡp.lazyInit().sorted)) {
        var r = vᴛ1.Clone();

        var rΔ1 = ((enumRange)r).Clone();
        switch (ᐧ) {
        case {} when !(rΔ1.Start() <= rΔ1.End()): {
            return errors.New("invalid range: %v", rΔ1.Clone());
        }
        case {} when !(rp.End() < rΔ1.Start()) && i > 0: {
            return errors.New("overlapping ranges: %v with %v", rp.Clone(), rΔ1.Clone());
        }}

        rp.Assign(rΔ1);
    }
    return default;
}

partial struct enumRange /*[2]global::go.google.golang.org.protobuf.reflect.protoreflect_package.EnumNumber*/;

internal static protoreflect.EnumNumber Start⁔(/*this*/ enumRange r) {
    r = r.Clone();

    return r[0];
}

internal static protoreflect.EnumNumber End⁔(/*this*/ enumRange r) {
    r = r.Clone();

    return r[1];
}

internal static @string String⁔(/*this*/ enumRange r) {
    r = r.Clone();

    if (r.Start() == r.End()) {
        return fmt.Sprintf("%d"u8, r.Start());
    }
    return fmt.Sprintf("%d to %d"u8, r.Start(), r.End());
}

partial struct FieldRanges {
    public /*[2]*/ slice<array<protowire.Number>> List;
    internal sync.Once once;
    internal /*[2]*/ slice<array<protowire.Number>> sorted;
}

internal static nint Len⁔(/*this*/ ref FieldRanges p) { return len(p.List); }
internal static /*[2]*/ array<protowire.Number> Get⁔(/*this*/ ref FieldRanges p, nint i) { return p.List[i].Clone(); }
internal static bool Has⁔(/*this*/ ж<FieldRanges> Ꮡp, protowire.Number n) {
    for (var ls = Ꮡp.lazyInit().sorted; len(ls) > 0; ) {
        nint i = len(ls) / 2;
        var r = ((fieldRange)ls[i]).Clone();
        switch (ᐧ) {
        case {} when n < r.Start(): {
            ls = GoReflect.WithElemDims(ls.slice(0, i), 2);
            break;
        }
        case {} when n > r.End(): {
            ls = GoReflect.WithElemDims(ls.slice(i + 1), 2);
            break;
        }
        default: {
            return true;
        }}

    }
    return false;
}
internal static partial void Format⁔(/*this*/ ж<FieldRanges> Ꮡp, fmt.State s, rune r) { descfmt.FormatList(s, r, new FieldRangesжlist(Ꮡp)); }
internal static void ProtoInternal⁔(/*this*/ ref FieldRanges p, pragma.DoNotImplement _) { }
internal static ж<FieldRanges> lazyInit⁔(/*this*/ ж<FieldRanges> Ꮡp) {
    Ꮡp.Ꮡonce.Do([GoFunc("(*FieldRanges).lazyInit.func1")] () => {
        Ꮡp.Value.sorted = appendꓸꓸꓸ(Ꮡp.Value.sorted, Ꮡp.Value.List);
        sort.Slice(Ꮡp.Value.sorted.OrTypedNil(2L), [GoFunc("(*FieldRanges).lazyInit.func1.1")] (nint i, nint j) => Ꮡp.Value.sorted[i][0] < Ꮡp.Value.sorted[j][0]);
    });
    return Ꮡp;
}

internal static error CheckValid⁔(/*this*/ ж<FieldRanges> Ꮡp, bool isMessageSet) {
    fieldRange rp = default;
    foreach (var (i, vᴛ1) in range(Ꮡp.lazyInit().sorted)) {
        var r = vᴛ1.Clone();

        var rΔ1 = ((fieldRange)r).Clone();
        switch (ᐧ) {
        case {} when !isValidFieldNumber(rΔ1.Start(), isMessageSet): {
            return errors.New("invalid field number: %d", rΔ1.Start());
        }
        case {} when !isValidFieldNumber(rΔ1.End(), isMessageSet): {
            return errors.New("invalid field number: %d", rΔ1.End());
        }
        case {} when !(rΔ1.Start() <= rΔ1.End()): {
            return errors.New("invalid range: %v", rΔ1.Clone());
        }
        case {} when !(rp.End() < rΔ1.Start()) && i > 0: {
            return errors.New("overlapping ranges: %v with %v", rp.Clone(), rΔ1.Clone());
        }}

        rp.Assign(rΔ1);
    }
    return default;
}

internal static bool isValidFieldNumber(protowire.Number n, bool isMessageSet) {
    return protowire.MinValidNumber <= n && (n <= protowire.MaxValidNumber || isMessageSet);
}

internal static error CheckOverlap⁔(/*this*/ ж<FieldRanges> Ꮡp, ж<FieldRanges> q) {
    var rps = Ꮡp.lazyInit().sorted;
    var rqs = q.lazyInit().sorted;
    for ((nint pi, nint qi) = (0, 0); pi < len(rps) && qi < len(rqs); ) {
        var rp = ((fieldRange)rps[pi]).Clone();
        var rq = ((fieldRange)rqs[qi]).Clone();
        if (!(rp.End() < rq.Start() || rq.End() < rp.Start())) {
            return errors.New("overlapping ranges: %v with %v", rp.Clone(), rq.Clone());
        }
        if (rp.Start() < rq.Start()) {
            pi++;
        } else {
            qi++;
        }
    }
    return default;
}

partial struct fieldRange /*[2]protoreflectꓸFieldNumber*/;

internal static protowire.Number Start⁔(/*this*/ fieldRange r) {
    r = r.Clone();

    return r[0];
}

internal static protowire.Number End⁔(/*this*/ fieldRange r) {
    r = r.Clone();

    return r[1] - 1;
}

internal static @string String⁔(/*this*/ fieldRange r) {
    r = r.Clone();

    if (r.Start() == r.End()) {
        return fmt.Sprintf("%d"u8, r.Start());
    }
    return fmt.Sprintf("%d to %d"u8, r.Start(), r.End());
}

partial struct FieldNumbers {
    public slice<protowire.Number> List;
    internal sync.Once once;
    internal map<protowire.Number, EmptyStruct> has;
}

internal static nint Len⁔(/*this*/ ref FieldNumbers p) { return len(p.List); }
internal static protowire.Number Get⁔(/*this*/ ref FieldNumbers p, nint i) { return p.List[i]; }
internal static bool Has⁔(/*this*/ ж<FieldNumbers> Ꮡp, protowire.Number n) {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.Ꮡonce.Do([GoFunc("(*FieldNumbers).Has.func1")] () => {
        if (len(Ꮡp.Value.List) > 0) {
            Ꮡp.Value.has = new map<protowire.Number, EmptyStruct>(len(Ꮡp.Value.List));
            foreach (var (_, nΔ1) in range(Ꮡp.Value.List)) {
                Ꮡp.Value.has[nΔ1] = new EmptyStruct();
            }
        }
    });
    var (_, ok) = p.has[n, ꟷ];
    return ok;
}
internal static partial void Format⁔(/*this*/ ж<FieldNumbers> Ꮡp, fmt.State s, rune r) { descfmt.FormatList(s, r, new FieldNumbersжlist(Ꮡp)); }
internal static void ProtoInternal⁔(/*this*/ ref FieldNumbers p, pragma.DoNotImplement _) { }

partial struct OneofFields {
    public slice<protoreflect.FieldDescriptor> List;
    internal sync.Once once;
    internal map<protoreflect.Name, protoreflect.FieldDescriptor> byName;
    internal map<@string, protoreflect.FieldDescriptor> byJSON;
    internal map<@string, protoreflect.FieldDescriptor> byText;
    internal map<protowire.Number, protoreflect.FieldDescriptor> byNum;
}

internal static nint Len⁔(/*this*/ ref OneofFields p) { return len(p.List); }
internal static protoreflect.FieldDescriptor Get⁔(/*this*/ ref OneofFields p, nint i) { return p.List[i]; }
internal static protoreflect.FieldDescriptor ByName⁔(/*this*/ ж<OneofFields> Ꮡp, protoreflect.Name s) {
    return Ꮡp.lazyInit().byName[s];
}
internal static protoreflect.FieldDescriptor ByJSONName⁔(/*this*/ ж<OneofFields> Ꮡp, @string s) {
    return Ꮡp.lazyInit().byJSON[s];
}
internal static protoreflect.FieldDescriptor ByTextName⁔(/*this*/ ж<OneofFields> Ꮡp, @string s) {
    return Ꮡp.lazyInit().byText[s];
}
internal static protoreflect.FieldDescriptor ByNumber⁔(/*this*/ ж<OneofFields> Ꮡp, protowire.Number n) {
    return Ꮡp.lazyInit().byNum[n];
}
internal static partial void Format⁔(/*this*/ ж<OneofFields> Ꮡp, fmt.State s, rune r) { descfmt.FormatList(s, r, new OneofFieldsжlist(Ꮡp)); }
internal static void ProtoInternal⁔(/*this*/ ref OneofFields p, pragma.DoNotImplement _) { }

internal static ж<OneofFields> lazyInit⁔(/*this*/ ж<OneofFields> Ꮡp) {
    Ꮡp.Ꮡonce.Do([GoFunc("(*OneofFields).lazyInit.func1")] () => {
        if (len(Ꮡp.Value.List) > 0) {
            Ꮡp.Value.byName = new map<protoreflect.Name, protoreflect.FieldDescriptor>(len(Ꮡp.Value.List));
            Ꮡp.Value.byJSON = new map<@string, protoreflect.FieldDescriptor>(len(Ꮡp.Value.List));
            Ꮡp.Value.byText = new map<@string, protoreflect.FieldDescriptor>(len(Ꮡp.Value.List));
            Ꮡp.Value.byNum = new map<protowire.Number, protoreflect.FieldDescriptor>(len(Ꮡp.Value.List));
            foreach (var (_, f) in range(Ꮡp.Value.List)) {
                var evalᴛ1 = f.Name();
                Ꮡp.Value.byName[evalᴛ1] = f;
                var evalᴛ2 = f.JSONName();
                Ꮡp.Value.byJSON[evalᴛ2] = f;
                var evalᴛ3 = f.TextName();
                Ꮡp.Value.byText[evalᴛ3] = f;
                var evalᴛ4 = f.Number();
                Ꮡp.Value.byNum[evalᴛ4] = f;
            }
        }
    });
    return Ꮡp;
}

partial struct SourceLocations {
    public slice<protoreflect.SourceLocation> List;
    public protoreflect.FileDescriptor File;
    internal sync.Once once;
    internal map<pathKey, nint> byPath;
}

internal static nint Len⁔(/*this*/ ref SourceLocations p) { return len(p.List); }
internal static protoreflect.SourceLocation Get⁔(/*this*/ ж<SourceLocations> Ꮡp, nint i) { return Ꮡp.lazyInit().List[i]; }
internal static protoreflect.SourceLocation byKey⁔(/*this*/ ж<SourceLocations> Ꮡp, pathKey k) {
    k = k.ΔClone();
    ref var p = ref Ꮡp.DerefOrNull();

    var (i, ok) = Ꮡp.lazyInit().byPath[k, ꟷ]; if (ok) {
        return p.List[i];
    }
    return new protoreflect.SourceLocation();
}
internal static protoreflect.SourceLocation ByPath⁔(/*this*/ ж<SourceLocations> Ꮡp, protoreflect.SourcePath path) {
    return Ꮡp.byKey(newPathKey(path));
}
internal static protoreflect.SourceLocation ByDescriptor⁔(/*this*/ ж<SourceLocations> Ꮡp, protoreflect.Descriptor desc) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (p.File != nil && desc != nil && ((desc.ParentFile()) is var evalᴛ1 && !AreEqual(p.File, evalᴛ1))) {
        return new protoreflect.SourceLocation();
    }
    array<int32> pathArr = new(16);
    var path = pathArr[..0];
    for (;;) {
        switch (desc.type()) {
        case {} ᴛ0 when ᴛ0._<protoreflect.FileDescriptor>(out var _): {
            for ((nint i, nint j) = (0, len(path) - 1); i < j; (i, j) = (i + 1, j - 1)) {
                (path[i], path[j]) = (path[j], path[i]);
            }
            return Ꮡp.byKey(newPathKey(path));
        }
        case {} ᴛ0 when ᴛ0._<protoreflect.MessageDescriptor>(out var _): {
            path = append(path, (int32)desc.Index());
            desc = desc.Parent();
            switch (desc.type()) {
            case {} ᴛ1 when ᴛ1._<protoreflect.FileDescriptor>(out var _): {
                path = append(path, (int32)genid.FileDescriptorProto_MessageType_field_number);
                break;
            }
            case {} ᴛ1 when ᴛ1._<protoreflect.MessageDescriptor>(out var _): {
                path = append(path, (int32)genid.DescriptorProto_NestedType_field_number);
                break;
            }
            default: {
                return new protoreflect.SourceLocation();
            }}

            break;
        }
        case {} ᴛ0 when ᴛ0._<protoreflect.FieldDescriptor>(out var _): {
            var isExtension = desc._<protoreflect.FieldDescriptor>().IsExtension();
            path = append(path, (int32)desc.Index());
            desc = desc.Parent();
            if (isExtension) {
                switch (desc.type()) {
                case {} ᴛ1 when ᴛ1._<protoreflect.FileDescriptor>(out var _): {
                    path = append(path, (int32)genid.FileDescriptorProto_Extension_field_number);
                    break;
                }
                case {} ᴛ1 when ᴛ1._<protoreflect.MessageDescriptor>(out var _): {
                    path = append(path, (int32)genid.DescriptorProto_Extension_field_number);
                    break;
                }
                default: {
                    return new protoreflect.SourceLocation();
                }}

            } else {
                switch (desc.type()) {
                case {} ᴛ1 when ᴛ1._<protoreflect.MessageDescriptor>(out var _): {
                    path = append(path, (int32)genid.DescriptorProto_Field_field_number);
                    break;
                }
                default: {
                    return new protoreflect.SourceLocation();
                }}

            }
            break;
        }
        case {} ᴛ0 when ᴛ0._<protoreflect.OneofDescriptor>(out var _): {
            path = append(path, (int32)desc.Index());
            desc = desc.Parent();
            switch (desc.type()) {
            case {} ᴛ1 when ᴛ1._<protoreflect.MessageDescriptor>(out var _): {
                path = append(path, (int32)genid.DescriptorProto_OneofDecl_field_number);
                break;
            }
            default: {
                return new protoreflect.SourceLocation();
            }}

            break;
        }
        case {} ᴛ0 when ᴛ0._<protoreflect.EnumDescriptor>(out var _): {
            path = append(path, (int32)desc.Index());
            desc = desc.Parent();
            switch (desc.type()) {
            case {} ᴛ1 when ᴛ1._<protoreflect.FileDescriptor>(out var _): {
                path = append(path, (int32)genid.FileDescriptorProto_EnumType_field_number);
                break;
            }
            case {} ᴛ1 when ᴛ1._<protoreflect.MessageDescriptor>(out var _): {
                path = append(path, (int32)genid.DescriptorProto_EnumType_field_number);
                break;
            }
            default: {
                return new protoreflect.SourceLocation();
            }}

            break;
        }
        case {} ᴛ0 when ᴛ0._<protoreflect.EnumValueDescriptor>(out var _): {
            path = append(path, (int32)desc.Index());
            desc = desc.Parent();
            switch (desc.type()) {
            case {} ᴛ1 when ᴛ1._<protoreflect.EnumDescriptor>(out var _): {
                path = append(path, (int32)genid.EnumDescriptorProto_Value_field_number);
                break;
            }
            default: {
                return new protoreflect.SourceLocation();
            }}

            break;
        }
        case {} ᴛ0 when ᴛ0._<protoreflect.ServiceDescriptor>(out var _): {
            path = append(path, (int32)desc.Index());
            desc = desc.Parent();
            switch (desc.type()) {
            case {} ᴛ1 when ᴛ1._<protoreflect.FileDescriptor>(out var _): {
                path = append(path, (int32)genid.FileDescriptorProto_Service_field_number);
                break;
            }
            default: {
                return new protoreflect.SourceLocation();
            }}

            break;
        }
        case {} ᴛ0 when ᴛ0._<protoreflect.MethodDescriptor>(out var _): {
            path = append(path, (int32)desc.Index());
            desc = desc.Parent();
            switch (desc.type()) {
            case {} ᴛ1 when ᴛ1._<protoreflect.ServiceDescriptor>(out var _): {
                path = append(path, (int32)genid.ServiceDescriptorProto_Method_field_number);
                break;
            }
            default: {
                return new protoreflect.SourceLocation();
            }}

            break;
        }
        default: {
            return new protoreflect.SourceLocation();
        }}

    }
}
internal static ж<SourceLocations> lazyInit⁔(/*this*/ ж<SourceLocations> Ꮡp) {
    Ꮡp.Ꮡonce.Do([GoFunc("(*SourceLocations).lazyInit.func1")] () => {
        if (len(Ꮡp.Value.List) > 0) {
            var pathIdxs = new map<pathKey, slice<nint>>(len(Ꮡp.Value.List));
            foreach (var (i, l) in range(Ꮡp.Value.List)) {
                var k = newPathKey(l.Path);
                pathIdxs[k] = append(pathIdxs[k], i);
            }

            Ꮡp.Value.byPath = new map<pathKey, nint>(len(Ꮡp.Value.List));
            foreach (var (kᴛ1, idxs) in pathIdxs) {
                var k = kᴛ1.ΔClone();

                for (nint i = 0; i < len(idxs) - 1; i++) {
                    Ꮡp.Value.List[idxs[i]].Next = idxs[i + 1];
                }
                Ꮡp.Value.List[idxs[len(idxs) - 1]].Next = 0;
                Ꮡp.Value.byPath[k] = idxs[0];
            }
        }
    });
    return Ꮡp;
}
internal static void ProtoInternal⁔(/*this*/ ref SourceLocations p, pragma.DoNotImplement _) { }

partial struct pathKey {
    internal array<uint8> arr = new(16);
    internal @string str;
}

internal static pathKey /*k*/ newPathKey(protoreflect.SourcePath p) {
    pathKey k = new();

    if (len(p) < len(k.arr)) {
        foreach (var (i, ps) in range<int32>(p)) {
            if (ps < 0 || math.MaxUint8 <= ps) {
                return new pathKey(str: p.String());
            }
            k.arr[i] = (uint8)ps;
        }
        k.arr[len(k.arr) - 1] = (uint8)len(p);
        return k.ΔClone();
    }
    return new pathKey(str: p.String());
}

} // end filedesc_package
