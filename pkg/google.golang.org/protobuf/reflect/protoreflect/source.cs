// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.reflect;

using strconv = strconv_package;

partial class protoreflect_package {

partial interface SourceLocations :
    doNotImplement
{
    nint Len();
    SourceLocation Get(nint _);
    SourceLocation ByPath(SourcePath path);
    SourceLocation ByDescriptor(Descriptor desc);
}

partial struct SourceLocation {
    public SourcePath Path;
    public nint StartLine, StartColumn;
    public nint EndLine, EndColumn;
    public slice<@string> LeadingDetachedComments;
    public @string LeadingComments;
    public @string TrailingComments;
    public nint Next;
}

partial struct SourcePath /*[]int32*/;

internal static bool Equal⁔(/*this*/ SourcePath p1, SourcePath p2) {
    if (len(p1) != len(p2)) {
        return false;
    }
    foreach (var i in range(len(p1))) {
        if (p1[i] != p2[i]) {
            return false;
        }
    }
    return true;
}

internal static @string String⁔(/*this*/ SourcePath pʗp) {
    ref var p = ref heap(pʗp, out var Ꮡp);

    var b = Ꮡp.appendFileDescriptorProto(default);
    foreach (var (_, i) in range<int32>(p)) {
        b = append(b, (byte)'.');
        b = strconv.AppendInt(b, (int64)i, 10);
    }
    return (@string)b;
}

internal delegate slice<byte> appendFunc(ж<SourcePath> _Δp0, slice<byte> _Δp1);

internal static partial slice<byte> appendSingularField⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b, @string name, appendFunc f) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    b = append(b, (byte)'.');
    b = append(b, name.ꓸꓸꓸ);
    p = (p)[1..];
    if (f != nil) {
        b = f(Ꮡp, b);
    }
    return b;
}

internal static partial slice<byte> appendRepeatedField⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b, @string name, appendFunc f) {
    ref var p = ref Ꮡp.DerefOrNull();

    b = Ꮡp.appendSingularField(b, name, default);
    if (len(p) == 0 || (p)[0] < 0) {
        return b;
    }
    b = append(b, (byte)'[');
    b = strconv.AppendUint(b, (uint64)(p)[0], 10);
    b = append(b, (byte)']');
    p = (p)[1..];
    if (f != nil) {
        b = f(Ꮡp, b);
    }
    return b;
}

} // end protoreflect_package
