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

namespace go.k8s.io.api.coordination;

using fmt = fmt_package;
using io = io_package;
using k8s_io_api_coordination_v1 = global::go.k8s.io.api.coordination.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using math_bits = math.bits_package;
using reflect = reflect_package;
using strings = strings_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class v1alpha2_package {

internal static void Reset⁔(/*this*/ ref LeaseCandidate m) { m = new LeaseCandidate(); }

internal static void Reset⁔(/*this*/ ref LeaseCandidateList m) { m = new LeaseCandidateList(); }

internal static void Reset⁔(/*this*/ ref LeaseCandidateSpec m) { m = new LeaseCandidateSpec(); }

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<LeaseCandidate> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<LeaseCandidate> Ꮡm, slice<byte> dAtA) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<LeaseCandidate> Ꮡm, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<LeaseCandidateList> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<LeaseCandidateList> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref LeaseCandidateList m, slice<byte> dAtA) {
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

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<LeaseCandidateSpec> Ꮡm) {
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

internal static (nint, error) MarshalTo⁔(/*this*/ ж<LeaseCandidateSpec> Ꮡm, slice<byte> dAtA) {
    ref var m = ref Ꮡm.DerefOrNull();

    nint size = Ꮡm.Size();
    return m.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ref LeaseCandidateSpec m, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    i -= len(m.Strategy);
    copy(dAtA.slice(i), m.Strategy);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.Strategy));
    i--;
    dAtA[i] = 0x32;
    i -= len(m.EmulationVersion);
    copy(dAtA.slice(i), m.EmulationVersion);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.EmulationVersion));
    i--;
    dAtA[i] = 0x2a;
    i -= len(m.BinaryVersion);
    copy(dAtA.slice(i), m.BinaryVersion);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.BinaryVersion));
    i--;
    dAtA[i] = 0x22;
    if (m.RenewTime != nil) {
        {
            var (size, err) = m.RenewTime.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x1a;
    }
    if (m.PingTime != nil) {
        {
            var (size, err) = m.PingTime.MarshalToSizedBuffer(dAtA.slice(0, i));
            if (err != nil) {
                return (0, err);
            }
            i -= size;
            i = encodeVarintGenerated(dAtA, i, (uint64)size);
        }
        i--;
        dAtA[i] = 0x12;
    }
    i -= len(m.LeaseName);
    copy(dAtA.slice(i), m.LeaseName);
    i = encodeVarintGenerated(dAtA, i, (uint64)len(m.LeaseName));
    i--;
    dAtA[i] = 0xa;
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
internal static nint /*n*/ Size⁔(/*this*/ ж<LeaseCandidate> Ꮡm) {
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

internal static nint /*n*/ Size⁔(/*this*/ ж<LeaseCandidateList> Ꮡm) {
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
            ref var e = ref heap(new LeaseCandidate(), out var Ꮡe);
            e = vᴛ1;

            l = Ꮡe.Size();
            n += 1 + l + sovGenerated((uint64)l);
        }
    }
    return n;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<LeaseCandidateSpec> Ꮡm) {
    nint n = default;
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    l = len(m.LeaseName);
    n += 1 + l + sovGenerated((uint64)l);
    if (m.PingTime != nil) {
        l = m.PingTime.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    if (m.RenewTime != nil) {
        l = m.RenewTime.Size();
        n += 1 + l + sovGenerated((uint64)l);
    }
    l = len(m.BinaryVersion);
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.EmulationVersion);
    n += 1 + l + sovGenerated((uint64)l);
    l = len(m.Strategy);
    n += 1 + l + sovGenerated((uint64)l);
    return n;
}

internal static nint /*n*/ sovGenerated(uint64 x) {
    return (math_bits.Len64(x | 1) + 6) / 7;
}
internal static nint /*n*/ sozGenerated(uint64 x) {
    return sovGenerated((uint64)((x << 1) ^ (uint64)((int64)x >> 63)));
}
internal static @string String⁔(/*this*/ ж<LeaseCandidate> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&LeaseCandidate{",
        @"ObjectMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ObjectMeta), "ObjectMeta", "v1.ObjectMeta", 1), @"&", @"", 1) + @","u8,
        @"Spec:"u8 + strings.Replace(strings.Replace(Ꮡthis.ᏑSpec.String(), "LeaseCandidateSpec", "LeaseCandidateSpec", 1), @"&", @"", 1) + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<LeaseCandidateList> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string repeatedStringForItems = "[]LeaseCandidate{";
    foreach (var (_, vᴛ1) in range(@this.Items)) {
        ref var f = ref heap(new LeaseCandidate(), out var Ꮡf);
        f = vᴛ1;

        repeatedStringForItems += strings.Replace(strings.Replace(Ꮡf.String(), "LeaseCandidate", "LeaseCandidate", 1), @"&", @"", 1) + ","u8;
    }
    repeatedStringForItems += "}"u8;
    @string s = strings.Join(slice<@string>([@"&LeaseCandidateList{",
        @"ListMeta:"u8 + strings.Replace(strings.Replace(fmt.Sprintf("%v"u8, @this.ListMeta), "ListMeta", "v1.ListMeta", 1), @"&", @"", 1) + @","u8,
        @"Items:"u8 + repeatedStringForItems + @","u8,
        @"}"
    ]), "");
    return s;
}
internal static @string String⁔(/*this*/ ж<LeaseCandidateSpec> Ꮡthis) {
    ref var @this = ref Ꮡthis.DerefOrNull();

    if (Ꮡthis == nil) {
        return "nil";
    }
    @string s = strings.Join(slice<@string>([@"&LeaseCandidateSpec{",
        @"LeaseName:"u8 + fmt.Sprintf("%v"u8, @this.LeaseName) + @","u8,
        @"PingTime:"u8 + strings.Replace(fmt.Sprintf("%v"u8, @this.PingTime.OrTypedNil()), "MicroTime", "v1.MicroTime", 1) + @","u8,
        @"RenewTime:"u8 + strings.Replace(fmt.Sprintf("%v"u8, @this.RenewTime.OrTypedNil()), "MicroTime", "v1.MicroTime", 1) + @","u8,
        @"BinaryVersion:"u8 + fmt.Sprintf("%v"u8, @this.BinaryVersion) + @","u8,
        @"EmulationVersion:"u8 + fmt.Sprintf("%v"u8, @this.EmulationVersion) + @","u8,
        @"Strategy:"u8 + fmt.Sprintf("%v"u8, @this.Strategy) + @","u8,
        @"}"
    ]), "");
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
internal static error Unmarshal⁔(/*this*/ ref LeaseCandidate m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: LeaseCandidate: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: LeaseCandidate: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
internal static error Unmarshal⁔(/*this*/ ref LeaseCandidateList m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: LeaseCandidateList: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: LeaseCandidateList: illegal tag %d (wire type %d)"u8, fieldNum, wire);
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
            m.Items = append(m.Items, new LeaseCandidate());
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
internal static error Unmarshal⁔(/*this*/ ref LeaseCandidateSpec m, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: LeaseCandidateSpec: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: LeaseCandidateSpec: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field LeaseName"u8, wireType);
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
            m.LeaseName = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 2: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field PingTime"u8, wireType);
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
            if (m.PingTime == nil) {
                m.PingTime = Ꮡ(new v1.MicroTime());
            }
            {
                var err = m.PingTime.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 3: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field RenewTime"u8, wireType);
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
            if (m.RenewTime == nil) {
                m.RenewTime = Ꮡ(new v1.MicroTime());
            }
            {
                var err = m.RenewTime.Unmarshal(dAtA.slice(iNdEx, postIndex)); if (err != nil) {
                    return err;
                }
            }
            iNdEx = postIndex;
            break;
        }
        case 4: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field BinaryVersion"u8, wireType);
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
            m.BinaryVersion = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 5: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field EmulationVersion"u8, wireType);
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
            m.EmulationVersion = (@string)(dAtA.slice(iNdEx, postIndex));
            iNdEx = postIndex;
            break;
        }
        case 6: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Strategy"u8, wireType);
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
            m.Strategy = (k8s_io_api_coordination_v1.CoordinatedLeaseStrategy)(dAtA.slice(iNdEx, postIndex));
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

} // end v1alpha2_package
