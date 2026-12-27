/*
Copyright The Kubernetes Authors.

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

namespace go.k8s.io.api.node;

using fmt = fmt_package;
using io = io_package;
using sort = sort_package;
using k8s_io_api_core_v1 = global::go.k8s.io.api.core.v1_package;
using v11 = global::go.k8s.io.api.core.v1_package;
using k8s_io_apimachinery_pkg_api_resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using math_bits = math.bits_package;
using reflect = reflect_package;
using strings = strings_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.api.core.v1_package;

partial class v1alpha1_package {

internal static void Reset⁔(/*this*/ ref Overhead m) { m = new Overhead(); }

internal static void Reset⁔(/*this*/ ref RuntimeClass m) { m = new RuntimeClass(); }

internal static void Reset⁔(/*this*/ ref RuntimeClassList m) { m = new RuntimeClassList(); }

internal static void Reset⁔(/*this*/ ref RuntimeClassSpec m) { m = new RuntimeClassSpec(); }

internal static void Reset⁔(/*this*/ ref Scheduling m) { m = new Scheduling(); }

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<Overhead> Ꮡm) {
    slice<byte> dAtA = default;
    error err = default;
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    dAtA = new slice<byte>(size);
    (var n, err) = m.MarshalToSizedBuffer(dAtA.slice(0, size));
    if (err != nil) {
        return (default, err);
    }
    return (dAtA.slice(0, n), default);
}

internal static (nint, error) MarshalTo⁔(/*this*/ ж<Overhead> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref Overhead m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.PodFixed) > 0) {
        var keysForPodFixed = new slice<@string>(0, len(m.PodFixed));
        foreach (var (k, _) in m.PodFixed) {
            keysForPodFixed = append(keysForPodFixed, (@string)k);
        }
        sort.Strings(keysForPodFixed);
        for (nint iNdEx = len(keysForPodFixed) - 1; iNdEx >= 0; iNdEx--) {
            ref var v = ref heap<resource.Quantity>(m.PodFixed[((v11.ResourceName)keysForPodFixed[iNdEx])], out var Ꮡv);
            nint baseI = i;
            {
                var (size, err) = ((Ꮡv)).MarshalToSizedBuffer(dAtA.slice(0, i));
                if (err != nil) {
                    return (0, err);
                }
                i -= size;
                i = encodeVarintGenerated(dAtA, i, (uint64)size);
            }
            i--;
            dAtA[i] = 0x12;
            i -= len(keysForPodFixed[iNdEx]);
            copy(dAtA.slice(i), keysForPodFixed[iNdEx]);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(keysForPodFixed[iNdEx]));
            i--;
            dAtA[i] = 0xa;
            i = encodeVarintGenerated(dAtA, i, (uint64)(baseI - i));
            i--;
            dAtA[i] = 0xa;
        }
    }
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<RuntimeClass> Ꮡm) {
    slice<byte> dAtA = default;
    error err = default;

    nint size = Ꮡm.Size();
    dAtA = new slice<byte>(size);
    (var n, err) = Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
    if (err != nil) {
        return (default, err);
    }
    return (dAtA.slice(0, n), default);
}

internal static (nint, error) MarshalTo⁔(/*this*/ ж<RuntimeClass> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<RuntimeClass> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    {
        var (size, err) = m.Spec.MarshalToSizedBuffer(dAtA.slice(0, i));
        if (err != nil) {
            return (0, err);
        }
        i -= size;
        i = encodeVarintGenerated(dAtA, i, (uint64)size);
    }
    i--;
    dAtA[i] = 0x12;
    {
        var (size, err) = Ꮡm.ᏑObjectMeta.MarshalToSizedBuffer(dAtA.slice(0, i));
        if (err != nil) {
            return (0, err);
        }
        i -= size;
        i = encodeVarintGenerated(dAtA, i, (uint64)size);
    }
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<RuntimeClassList> Ꮡm) {
    slice<byte> dAtA = default;
    error err = default;
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    dAtA = new slice<byte>(size);
    (var n, err) = m.MarshalToSizedBuffer(dAtA.slice(0, size));
    if (err != nil) {
        return (default, err);
    }
    return (dAtA.slice(0, n), default);
}

internal static (nint, error) MarshalTo⁔(/*this*/ ж<RuntimeClassList> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref RuntimeClassList m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.Items) > 0) {
        for (nint iNdEx = len(m.Items) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = Ꮡ(m.Items, iNdEx).MarshalToSizedBuffer(dAtA.slice(0, i));
                if (err != nil) {
                    return (0, err);
                }
                i -= size;
                i = encodeVarintGenerated(dAtA, i, (uint64)size);
            }
            i--;
            dAtA[i] = 0x12;
        }
    }
    {
        var (size, err) = m.ListMeta.MarshalToSizedBuffer(dAtA.slice(0, i));
        if (err != nil) {
            return (0, err);
        }
        i -= size;
        i = encodeVarintGenerated(dAtA, i, (uint64)size);
    }
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<RuntimeClassSpec> Ꮡm) {
    slice<byte> dAtA = default;
    error err = default;
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    dAtA = new slice<byte>(size);
    (var n, err) = m.MarshalToSizedBuffer(dAtA.slice(0, size));
    if (err != nil) {
        return (default, err);
    }
    return (dAtA.slice(0, n), default);
}

internal static (nint, error) MarshalTo⁔(/*this*/ ж<RuntimeClassSpec> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref RuntimeClassSpec m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (m.Scheduling != nil) {
        {
            var (size, err) = m.Scheduling.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x1a;
    }
    if (m.Overhead != nil) {
        {
            var (size, err) = m.Overhead.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x12;
    }
    i -= len(m.RuntimeHandler);
    copy(dAtA.slice(i), m.RuntimeHandler);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.RuntimeHandler));
    i--;
    dAtA[i] = 0xa;
    return (len(dAtA) - i, default);
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<Scheduling> Ꮡm) {
    slice<byte> dAtA = default;
    error err = default;
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    dAtA = new slice<byte>(size);
    (var n, err) = m.MarshalToSizedBuffer(dAtA.slice(0, size));
    if (err != nil) {
        return (default, err);
    }
    return (dAtA.slice(0, n), default);
}

internal static (nint, error) MarshalTo⁔(/*this*/ ж<Scheduling> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref Scheduling m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    if (len(m.Tolerations) > 0) {
        for (nint iNdEx = len(m.Tolerations) - 1; iNdEx >= 0; iNdEx--) {
            {
                var (size, err) = m.Tolerations[iNdEx].MarshalToSizedBuffer(dAtA.slice(0, i));
                if (err != nil) {
                    return (0, err);
                }
                i -= size;
                i = encodeVarintGenerated(dAtA, i, (uint64)size);
            }
            i--;
            dAtA[i] = 0x12;
        }
    }
    if (len(m.NodeSelector) > 0) {
        var keysForNodeSelector = new slice<@string>(0, len(m.NodeSelector));
        foreach (var (k, _) in m.NodeSelector) {
            keysForNodeSelector = append(keysForNodeSelector, (@string)k);
        }
        sort.Strings(keysForNodeSelector);
        for (nint iNdEx = len(keysForNodeSelector) - 1; iNdEx >= 0; iNdEx--) {
            @string v = m.NodeSelector[((@string)keysForNodeSelector[iNdEx])];
            nint baseI = i;
            i -= len(v);
            copy(dAtA.slice(i), v);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(v));
            i--;
            dAtA[i] = 0x12;
            i -= len(keysForNodeSelector[iNdEx]);
            copy(dAtA.slice(i), keysForNodeSelector[iNdEx]);
            i = encodeVarintGenerated(dAtA, i, (uint64)len(keysForNodeSelector[iNdEx]));
            i--;
            dAtA[i] = 0xa;
            i = encodeVarintGenerated(dAtA, i, (uint64)(baseI - i));
            i--;
            dAtA[i] = 0xa;
        }
    }
    return (len(dAtA) - i, default);
}

internal static nint encodeVarintGenerated(slice<byte> dAtA, nint offset, uint64 v) {
    offset -= sovGenerated(v);
    nint @base = offset;
    while (v >= (uint64)1 << 7) {
        dAtA[offset] = (uint8)(v & 0x7f | 0x80);
        v >>= 7;
        offset++;
    }
    dAtA[offset] = (uint8)v;
    return @base;
}
internal static nint /*n*/ Size⁔(/*this*/ ж<Overhead> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (len(m.PodFixed) > 0) {
        foreach (var (k, vᴛ1) in m.PodFixed) {
            ref var v = ref heap(new resource.Quantity(), out var Ꮡv);
            v = vᴛ1;

            _ = k;
            _ = v;
            l = ((Ꮡv)).Size();
            nint mapEntrySize = 1 + len(k) + sovGenerated((uint64)len(k)) + 1 + l + sovGenerated((uint64)l);
            n += mapEntrySize + 1 + sovGenerated((uint64)mapEntrySize);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<RuntimeClass> Ꮡm) {
    nint n = default;

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = Ꮡm.ᏑObjectMeta.Size();
    n += 1 + l + sovGenerated((uint64)l);
    l = Ꮡm.ᏑSpec.Size();
    n += 1 + l + sovGenerated((uint64)l);
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<RuntimeClassList> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = Ꮡm.ᏑListMeta.Size();
    n += 1 + l + sovGenerated((uint64)l);
    if (len(m.Items) > 0) {
        foreach (var (_, vᴛ1) in range(m.Items)) {
            ref var e = ref heap(new RuntimeClass(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<RuntimeClassSpec> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.RuntimeHandler);
    n += 1 + l + sovGenerated((uint64)l);
    if (m.Overhead != nil) {
        l = m.Overhead.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (m.Scheduling != nil) {
        l = m.Scheduling.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<Scheduling> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    if (len(m.NodeSelector) > 0) {
        foreach (var (k, v) in m.NodeSelector) {
            _ = k;
            _ = v;
            nint mapEntrySize = 1 + len(k) + sovGenerated((uint64)len(k)) + 1 + len(v) + sovGenerated((uint64)len(v));
            n += mapEntrySize + 1 + sovGenerated((uint64)mapEntrySize);
        }
    }
    if (len(m.Tolerations) > 0) {
        foreach (var (_, vᴛ1) in range(m.Tolerations)) {
            ref var e = ref heap(new v11.Toleration(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ sovGenerated(uint64 x) {
    return (math_bits.Len64(x | 1) + 6) / 7;
}
internal static nint /*n*/ sozGenerated(uint64 x) {
    return sovGenerated((uint64)((x << 1) ^ (uint64)((int64)x >> 63)));
}
internal static @string String⁔(/*this*/ ж<Overhead> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    var keysForPodFixed = new slice<@string>(0, len(@this.PodFixed));
    foreach (var (k, _) in @this.PodFixed) {
        keysForPodFixed = append(keysForPodFixed, (@string)k);
    }
    sort.Strings(keysForPodFixed);
    @string mapStringForPodFixed = "k8s_io_api_core_v1.ResourceList{";
    foreach (var (_, k) in range(keysForPodFixed)) {
        mapStringForPodFixed += fmt.Sprintf("%v: %v,"u8, k, @this.PodFixed[((v11.ResourceName)k)]);
    }
    mapStringForPodFixed += "}"u8;
    @string s = strings.Join([@"&Overhead{",
        @"PodFixed:"u8 + mapStringForPodFixed + @","u8,
        @"}"
    ], "");
    return s;
}
internal static @string String⁔(/*this*/ ж<RuntimeClass> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&RuntimeClass{",
        @"ObjectMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ObjectMeta), "ObjectMeta", "v1.ObjectMeta", 1), @"&", @"", 1) + @","u8,
        @"Spec:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑSpec.String(), "RuntimeClassSpec", "RuntimeClassSpec", 1), @"&", @"", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<RuntimeClassList> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForItems = "[]RuntimeClass{";
    foreach (var (_, vᴛ1) in range(@this.Items)) {
        ref var f = ref heap(new RuntimeClass(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForItems += strings.Replace(strings.Replace(Ꮡf.String(), "RuntimeClass", "RuntimeClass", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForItems += "}"u8;
    @string s = strings.Join(slice<@string>([@"&RuntimeClassList{",
        @"ListMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ListMeta), "ListMeta", "v1.ListMeta", 1), @"&", @"", 1) + @","u8,
        @"Items:"u8 + repeatedStringForItems + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<RuntimeClassSpec> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&RuntimeClassSpec{",
        @"RuntimeHandler:"u8 + fmt.Sprintf("%v"u8, @this.RuntimeHandler) + @","u8,
        @"Overhead:"u8 + strings.Replace(@this.Overhead.String(), "Overhead", "Overhead", 1) + @","u8,
        @"Scheduling:"u8 + strings.Replace(@this.Scheduling.String(), "Scheduling", "Scheduling", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<Scheduling> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForTolerations = "[]Toleration{";
    foreach (var (_, f) in range(@this.Tolerations)) {
        repeatedStringForTolerations += fmt.Sprintf("%v"u8, f) + ","u8;
    }
    repeatedStringForTolerations += "}"u8;
    var keysForNodeSelector = new slice<@string>(0, len(@this.NodeSelector));
    foreach (var (k, _) in @this.NodeSelector) {
        keysForNodeSelector = append(keysForNodeSelector, k);
    }
    sort.Strings(keysForNodeSelector);
    @string mapStringForNodeSelector = "map[string]string{";
    foreach (var (_, k) in range(keysForNodeSelector)) {
        mapStringForNodeSelector += fmt.Sprintf("%v: %v,"u8, k, @this.NodeSelector[k]);
    }
    mapStringForNodeSelector += "}"u8;
    @string s = strings.Join([@"&Scheduling{",
        @"NodeSelector:"u8 + mapStringForNodeSelector + @","u8,
        @"Tolerations:"u8 + repeatedStringForTolerations + @","u8,
        @"}"
    ], "");
    return s;
}
internal static @string valueToStringGenerated(any v) {
    var rv = reflect.ValueOf(v);
    if (rv.IsNil()) {
        return "nil";
    }
    var pv = reflect.Indirect(rv).Interface();
    return fmt.Sprintf("*%v"u8, pv);
}
internal static error Unmarshal⁔(/*this*/ ref Overhead m, slice<byte> dAtA) {
    nint l = len(dAtA);
    nint iNdEx = 0;
    while (iNdEx < l) {
        nint preIndex = iNdEx;
        uint64 wire = default;
        for (nuint shift = (nuint)0; ; shift += 7) {
            if (shift >= 64) {
                return ErrIntOverflowGenerated;
            }
            if (iNdEx >= l) {
                return io.ErrUnexpectedEOF;
            }
            var b = dAtA[iNdEx];
            iNdEx++;
            wire |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
            if (b < 0x80) {
                break;
            }
        }
        var fieldNum = (int32)(wire >> 3);
        nint wireType = (nint)(wire & 0x7);
        if (wireType == 4) {
            return fmt.Errorf("proto: Overhead: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: Overhead: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field PodFixed"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            if (m.PodFixed == nil) {
                m.PodFixed = new v11.ResourceList(0);
            }
            v11.ResourceName mapkey = default;
            var mapvalue = Ꮡ(new resource.Quantity());
            while (iNdEx < postIndex) {
                nint entryPreIndex = iNdEx;
                uint64 wireΔ2 = default;
                for (nuint shift = (nuint)0; ; shift += 7) {
                    if (shift >= 64) {
                        return ErrIntOverflowGenerated;
                    }
                    if (iNdEx >= l) {
                        return io.ErrUnexpectedEOF;
                    }
                    var b = dAtA[iNdEx];
                    iNdEx++;
                    wireΔ2 |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                    if (b < 0x80) {
                        break;
                    }
                }
                var fieldNumΔ2 = (int32)(wireΔ2 >> 3);
                if (fieldNumΔ2 == 1) {
                    uint64 stringLenmapkey = default;
                    for (nuint shift = (nuint)0; ; shift += 7) {
                        if (shift >= 64) {
                            return ErrIntOverflowGenerated;
                        }
                        if (iNdEx >= l) {
                            return io.ErrUnexpectedEOF;
                        }
                        var b = dAtA[iNdEx];
                        iNdEx++;
                        stringLenmapkey |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                        if (b < 0x80) {
                            break;
                        }
                    }
                    nint intStringLenmapkey = (nint)stringLenmapkey;
                    if (intStringLenmapkey < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    nint postStringIndexmapkey = iNdEx + intStringLenmapkey;
                    if (postStringIndexmapkey < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    if (postStringIndexmapkey > l) {
                        return io.ErrUnexpectedEOF;
                    }
                    mapkey = (v11.ResourceName)(dAtA.slice(iNdEx, postStringIndexmapkey));
                    iNdEx = postStringIndexmapkey;
                } else if (fieldNumΔ2 == 2) {
                    nint mapmsglen = default;
                    for (nuint shift = (nuint)0; ; shift += 7) {
                        if (shift >= 64) {
                            return ErrIntOverflowGenerated;
                        }
                        if (iNdEx >= l) {
                            return io.ErrUnexpectedEOF;
                        }
                        var b = dAtA[iNdEx];
                        iNdEx++;
                        mapmsglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                        if (b < 0x80) {
                            break;
                        }
                    }
                    if (mapmsglen < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    nint postmsgIndex = iNdEx + mapmsglen;
                    if (postmsgIndex < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    if (postmsgIndex > l) {
                        return io.ErrUnexpectedEOF;
                    }
                    mapvalue = Ꮡ(new resource.Quantity());
                    var err = mapvalue.Unmarshal(dAtA.slice(iNdEx, postmsgIndex)); if (err != nil) {
                        return err;
                    }
                    iNdEx = postmsgIndex;
                } else {
                    iNdEx = entryPreIndex;
                    var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
                    if (err != nil) {
                        return err;
                    }
                    if ((skippy < 0) || (iNdEx + skippy) < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    if ((iNdEx + skippy) > postIndex) {
                        return io.ErrUnexpectedEOF;
                    }
                    iNdEx += skippy;
                }
            }
            m.PodFixed[((v11.ResourceName)mapkey)] = (((resource.Quantity)(mapvalue.Value)));
            iNdEx = postIndex;
            break;
        }
        default: {
            iNdEx = preIndex;
            var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
            if (err != nil) {
                return err;
            }
            if ((skippy < 0) || (iNdEx + skippy) < 0) {
                return ErrInvalidLengthGenerated;
            }
            if ((iNdEx + skippy) > l) {
                return io.ErrUnexpectedEOF;
            }
            iNdEx += skippy;
            break;
        }}

    }

    if (iNdEx > l) {
        return io.ErrUnexpectedEOF;
    }
    return default;
}
internal static error Unmarshal⁔(/*this*/ ref RuntimeClass m, slice<byte> dAtA) {
    nint l = len(dAtA);
    nint iNdEx = 0;
    while (iNdEx < l) {
        nint preIndex = iNdEx;
        uint64 wire = default;
        for (nuint shift = (nuint)0; ; shift += 7) {
            if (shift >= 64) {
                return ErrIntOverflowGenerated;
            }
            if (iNdEx >= l) {
                return io.ErrUnexpectedEOF;
            }
            var b = dAtA[iNdEx];
            iNdEx++;
            wire |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
            if (b < 0x80) {
                break;
            }
        }
        var fieldNum = (int32)(wire >> 3);
        nint wireType = (nint)(wire & 0x7);
        if (wireType == 4) {
            return fmt.Errorf("proto: RuntimeClass: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: RuntimeClass: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field ObjectMeta"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            {
                var err = m.ObjectMeta.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Spec"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            {
                var err = m.Spec.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        default: {
            iNdEx = preIndex;
            var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
            if (err != nil) {
                return err;
            }
            if ((skippy < 0) || (iNdEx + skippy) < 0) {
                return ErrInvalidLengthGenerated;
            }
            if ((iNdEx + skippy) > l) {
                return io.ErrUnexpectedEOF;
            }
            iNdEx += skippy;
            break;
        }}

    }

    if (iNdEx > l) {
        return io.ErrUnexpectedEOF;
    }
    return default;
}
internal static error Unmarshal⁔(/*this*/ ref RuntimeClassList m, slice<byte> dAtA) {
    nint l = len(dAtA);
    nint iNdEx = 0;
    while (iNdEx < l) {
        nint preIndex = iNdEx;
        uint64 wire = default;
        for (nuint shift = (nuint)0; ; shift += 7) {
            if (shift >= 64) {
                return ErrIntOverflowGenerated;
            }
            if (iNdEx >= l) {
                return io.ErrUnexpectedEOF;
            }
            var b = dAtA[iNdEx];
            iNdEx++;
            wire |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
            if (b < 0x80) {
                break;
            }
        }
        var fieldNum = (int32)(wire >> 3);
        nint wireType = (nint)(wire & 0x7);
        if (wireType == 4) {
            return fmt.Errorf("proto: RuntimeClassList: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: RuntimeClassList: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field ListMeta"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            {
                var err = m.ListMeta.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Items"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            m.Items = append(m.Items, new RuntimeClass());
            {
                var err = m.Items[len(m.Items) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        default: {
            iNdEx = preIndex;
            var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
            if (err != nil) {
                return err;
            }
            if ((skippy < 0) || (iNdEx + skippy) < 0) {
                return ErrInvalidLengthGenerated;
            }
            if ((iNdEx + skippy) > l) {
                return io.ErrUnexpectedEOF;
            }
            iNdEx += skippy;
            break;
        }}

    }

    if (iNdEx > l) {
        return io.ErrUnexpectedEOF;
    }
    return default;
}
internal static error Unmarshal⁔(/*this*/ ref RuntimeClassSpec m, slice<byte> dAtA) {
    nint l = len(dAtA);
    nint iNdEx = 0;
    while (iNdEx < l) {
        nint preIndex = iNdEx;
        uint64 wire = default;
        for (nuint shift = (nuint)0; ; shift += 7) {
            if (shift >= 64) {
                return ErrIntOverflowGenerated;
            }
            if (iNdEx >= l) {
                return io.ErrUnexpectedEOF;
            }
            var b = dAtA[iNdEx];
            iNdEx++;
            wire |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
            if (b < 0x80) {
                break;
            }
        }
        var fieldNum = (int32)(wire >> 3);
        nint wireType = (nint)(wire & 0x7);
        if (wireType == 4) {
            return fmt.Errorf("proto: RuntimeClassSpec: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: RuntimeClassSpec: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field RuntimeHandler"u8, wireType);
            }
            uint64 stringLen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                stringLen |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            nint intStringLen = (nint)stringLen;
            if (intStringLen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + intStringLen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            m.RuntimeHandler = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Overhead"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            if (m.Overhead == nil) {
                m.Overhead = Ꮡ(new Overhead());
            }
            {
                var err = m.Overhead.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Scheduling"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            if (m.Scheduling == nil) {
                m.Scheduling = Ꮡ(new Scheduling());
            }
            {
                var err = m.Scheduling.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        default: {
            iNdEx = preIndex;
            var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
            if (err != nil) {
                return err;
            }
            if ((skippy < 0) || (iNdEx + skippy) < 0) {
                return ErrInvalidLengthGenerated;
            }
            if ((iNdEx + skippy) > l) {
                return io.ErrUnexpectedEOF;
            }
            iNdEx += skippy;
            break;
        }}

    }

    if (iNdEx > l) {
        return io.ErrUnexpectedEOF;
    }
    return default;
}
internal static error Unmarshal⁔(/*this*/ ref Scheduling m, slice<byte> dAtA) {
    nint l = len(dAtA);
    nint iNdEx = 0;
    while (iNdEx < l) {
        nint preIndex = iNdEx;
        uint64 wire = default;
        for (nuint shift = (nuint)0; ; shift += 7) {
            if (shift >= 64) {
                return ErrIntOverflowGenerated;
            }
            if (iNdEx >= l) {
                return io.ErrUnexpectedEOF;
            }
            var b = dAtA[iNdEx];
            iNdEx++;
            wire |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
            if (b < 0x80) {
                break;
            }
        }
        var fieldNum = (int32)(wire >> 3);
        nint wireType = (nint)(wire & 0x7);
        if (wireType == 4) {
            return fmt.Errorf("proto: Scheduling: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: Scheduling: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field NodeSelector"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            if (m.NodeSelector == nil) {
                m.NodeSelector = new map<@string, @string>();
            }
            @string mapkey = default;
            @string mapvalue = default;
            while (iNdEx < postIndex) {
                nint entryPreIndex = iNdEx;
                uint64 wireΔ2 = default;
                for (nuint shift = (nuint)0; ; shift += 7) {
                    if (shift >= 64) {
                        return ErrIntOverflowGenerated;
                    }
                    if (iNdEx >= l) {
                        return io.ErrUnexpectedEOF;
                    }
                    var b = dAtA[iNdEx];
                    iNdEx++;
                    wireΔ2 |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                    if (b < 0x80) {
                        break;
                    }
                }
                var fieldNumΔ2 = (int32)(wireΔ2 >> 3);
                if (fieldNumΔ2 == 1) {
                    uint64 stringLenmapkey = default;
                    for (nuint shift = (nuint)0; ; shift += 7) {
                        if (shift >= 64) {
                            return ErrIntOverflowGenerated;
                        }
                        if (iNdEx >= l) {
                            return io.ErrUnexpectedEOF;
                        }
                        var b = dAtA[iNdEx];
                        iNdEx++;
                        stringLenmapkey |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                        if (b < 0x80) {
                            break;
                        }
                    }
                    nint intStringLenmapkey = (nint)stringLenmapkey;
                    if (intStringLenmapkey < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    nint postStringIndexmapkey = iNdEx + intStringLenmapkey;
                    if (postStringIndexmapkey < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    if (postStringIndexmapkey > l) {
                        return io.ErrUnexpectedEOF;
                    }
                    mapkey = (@string)(dAtA.slice(iNdEx, postStringIndexmapkey));
                    iNdEx = postStringIndexmapkey;
                } else if (fieldNumΔ2 == 2) {
                    uint64 stringLenmapvalue = default;
                    for (nuint shift = (nuint)0; ; shift += 7) {
                        if (shift >= 64) {
                            return ErrIntOverflowGenerated;
                        }
                        if (iNdEx >= l) {
                            return io.ErrUnexpectedEOF;
                        }
                        var b = dAtA[iNdEx];
                        iNdEx++;
                        stringLenmapvalue |= (uint64)(((uint64)((byte)(b & 0x7F))).Lsh(shift));
                        if (b < 0x80) {
                            break;
                        }
                    }
                    nint intStringLenmapvalue = (nint)stringLenmapvalue;
                    if (intStringLenmapvalue < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    nint postStringIndexmapvalue = iNdEx + intStringLenmapvalue;
                    if (postStringIndexmapvalue < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    if (postStringIndexmapvalue > l) {
                        return io.ErrUnexpectedEOF;
                    }
                    mapvalue = (@string)(dAtA.slice(iNdEx, postStringIndexmapvalue));
                    iNdEx = postStringIndexmapvalue;
                } else {
                    iNdEx = entryPreIndex;
                    var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
                    if (err != nil) {
                        return err;
                    }
                    if ((skippy < 0) || (iNdEx + skippy) < 0) {
                        return ErrInvalidLengthGenerated;
                    }
                    if ((iNdEx + skippy) > postIndex) {
                        return io.ErrUnexpectedEOF;
                    }
                    iNdEx += skippy;
                }
            }
            m.NodeSelector[mapkey] = mapvalue;
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Tolerations"u8, wireType);
            }
            nint msglen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                msglen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (msglen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + msglen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            m.Tolerations = append(m.Tolerations, new v11.Toleration());
            {
                var err = m.Tolerations[len(m.Tolerations) - 1].Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        default: {
            iNdEx = preIndex;
            var (skippy, err) = skipGenerated(dAtA.slice(iNdEx));
            if (err != nil) {
                return err;
            }
            if ((skippy < 0) || (iNdEx + skippy) < 0) {
                return ErrInvalidLengthGenerated;
            }
            if ((iNdEx + skippy) > l) {
                return io.ErrUnexpectedEOF;
            }
            iNdEx += skippy;
            break;
        }}

    }

    if (iNdEx > l) {
        return io.ErrUnexpectedEOF;
    }
    return default;
}
internal static (nint n, error err) skipGenerated(slice<byte> dAtA) {
    nint l = len(dAtA);
    nint iNdEx = 0;
    nint depth = 0;
    while (iNdEx < l) {
        uint64 wire = default;
        for (nuint shift = (nuint)0; ; shift += 7) {
            if (shift >= 64) {
                return (0, ErrIntOverflowGenerated);
            }
            if (iNdEx >= l) {
                return (0, io.ErrUnexpectedEOF);
            }
            var b = dAtA[iNdEx];
            iNdEx++;
            wire |= (uint64)(((uint64)b & 0x7F).Lsh(shift));
            if (b < 0x80) {
                break;
            }
        }
        nint wireType = (nint)(wire & 0x7);
        switch (wireType) {
        case 0: {
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return (0, ErrIntOverflowGenerated);
                }
                if (iNdEx >= l) {
                    return (0, io.ErrUnexpectedEOF);
                }
                iNdEx++;
                if (dAtA[iNdEx - 1] < 0x80) {
                    break;
                }
            }
            break;
        }
        case 1: {
            iNdEx += 8;
            break;
        }
        case 2: {
            nint length = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return (0, ErrIntOverflowGenerated);
                }
                if (iNdEx >= l) {
                    return (0, io.ErrUnexpectedEOF);
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                length |= (nint)(((nint)b & 0x7F).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (length < 0) {
                return (0, ErrInvalidLengthGenerated);
            }
            iNdEx += length;
            break;
        }
        case 3: {
            depth++;
            break;
        }
        case 4: {
            if (depth == 0) {
                return (0, ErrUnexpectedEndOfGroupGenerated);
            }
            depth--;
            break;
        }
        case 5: {
            iNdEx += 4;
            break;
        }
        default: {
            return (0, fmt.Errorf("proto: illegal wireType %d"u8, wireType));
        }}

        if (iNdEx < 0) {
            return (0, ErrInvalidLengthGenerated);
        }
        if (depth == 0) {
            return (iNdEx, default);
        }
    }
    return (0, io.ErrUnexpectedEOF);
}

public static error ErrInvalidLengthGenerated = fmt.Errorf("proto: negative length found during unmarshaling"u8);
public static error ErrIntOverflowGenerated = fmt.Errorf("proto: integer overflow"u8);
public static error ErrUnexpectedEndOfGroupGenerated = fmt.Errorf("proto: unexpected end of group"u8);

} // end v1alpha1_package
