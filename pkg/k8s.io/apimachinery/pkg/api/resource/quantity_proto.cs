/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.api;

using fmt = fmt_package;
using io = io_package;
using bits = go.math.bits_package;
using go.math;

partial class resource_package {

internal static (slice<byte> data, error err) Marshal⁔(/*this*/ ж<Quantity> Ꮡm) {
    slice<byte> data = default;
    error err = default;

    nint size = Ꮡm.Size();
    data = new slice<byte>(size);
    (var n, err) = Ꮡm.MarshalToSizedBuffer(data.slice(0, size));
    if (err != nil) {
        return (default, err);
    }
    return (data.slice(0, n), default);
}

internal static (nint, error) MarshalTo⁔(/*this*/ ж<Quantity> Ꮡm, slice<byte> data) {
    nint size = Ꮡm.Size();
    return Ꮡm.MarshalToSizedBuffer(data.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<Quantity> Ꮡm, slice<byte> data) {
    nint i = len(data);
    _ = i;
    nint l = default;
    _ = l;

    @string @out = Ꮡm.String();
    i -= len(@out);
    copy(data.slice(i), @out);
    i = encodeVarintGenerated(data, i, (uint64)len(@out));
    i--;
    data[i] = 0xa;

    return (len(data) - i, default);
}

internal static nint encodeVarintGenerated(slice<byte> data, nint offset, uint64 v) {
    offset -= sovGenerated(v);
    nint @base = offset;
    while (v >= (uint64)1 << 7) {
        data[offset] = (uint8)(v & 0x7f | 0x80);
        v >>= 7;
        offset++;
    }
    data[offset] = (uint8)v;
    return @base;
}

internal static nint /*n*/ Size⁔(/*this*/ ж<Quantity> Ꮡm) {
    nint n = default;

    nint l = default;
    _ = l;

    l = len(Ꮡm.String());

    n += 1 + l + sovGenerated((uint64)l);
    return n;
}

internal static nint /*n*/ sovGenerated(uint64 x) {
    return (bits.Len64(x | 1) + 6) / 7;
}

internal static error Unmarshal⁔(/*this*/ ref Quantity m, slice<byte> data) {
    nint l = len(data);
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
            var b = data[iNdEx];
            iNdEx++;
            wire |= (uint64)(((uint64)b & 0x7F).Lsh(shift));
            if (b < 0x80) {
                break;
            }
        }
        var fieldNum = (int32)(wire >> 3);
        nint wireType = (nint)(wire & 0x7);
        if (wireType == 4) {
            return fmt.Errorf("proto: Quantity: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: Quantity: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field String_"u8, wireType);
            }
            uint64 stringLen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = data[iNdEx];
                iNdEx++;
                stringLen |= (uint64)(((uint64)b & 0x7F).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            nint intStringLen = (nint)stringLen;
            if (intStringLen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + intStringLen;
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }
            @string s = (@string)(data.slice(iNdEx, postIndex));

            var (p, err) = ParseQuantity(s);
            if (err != nil) {
                return err;
            }
            m = p;

            iNdEx = postIndex;
            break;
        }
        default: {
            iNdEx = preIndex;
            var (skippy, err) = skipGenerated(data.slice(iNdEx));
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

internal static (nint n, error err) skipGenerated(slice<byte> data) {
    nint l = len(data);
    nint iNdEx = 0;
    while (iNdEx < l) {
        uint64 wire = default;
        for (nuint shift = (nuint)0; ; shift += 7) {
            if (shift >= 64) {
                return (0, ErrIntOverflowGenerated);
            }
            if (iNdEx >= l) {
                return (0, io.ErrUnexpectedEOF);
            }
            var b = data[iNdEx];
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
                if (data[iNdEx - 1] < 0x80) {
                    break;
                }
            }
            return (iNdEx, default);
        }
        case 1: {
            iNdEx += 8;
            return (iNdEx, default);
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
                var b = data[iNdEx];
                iNdEx++;
                length |= (nint)(((nint)b & 0x7F).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            iNdEx += length;
            if (length < 0) {
                return (0, ErrInvalidLengthGenerated);
            }
            return (iNdEx, default);
        }
        case 3: {
            for (;;) {
                uint64 innerWire = default;
                nint start = iNdEx;
                for (nuint shift = (nuint)0; ; shift += 7) {
                    if (shift >= 64) {
                        return (0, ErrIntOverflowGenerated);
                    }
                    if (iNdEx >= l) {
                        return (0, io.ErrUnexpectedEOF);
                    }
                    var b = data[iNdEx];
                    iNdEx++;
                    innerWire |= (uint64)(((uint64)b & 0x7F).Lsh(shift));
                    if (b < 0x80) {
                        break;
                    }
                }
                nint innerWireType = (nint)(innerWire & 0x7);
                if (innerWireType == 4) {
                    break;
                }
                var (next, errΔ2) = skipGenerated(data.slice(start));
                if (errΔ2 != nil) {
                    return (0, errΔ2);
                }
                iNdEx = start + next;
            }
            return (iNdEx, default);
        }
        case 4: {
            return (iNdEx, default);
        }
        case 5: {
            iNdEx += 4;
            return (iNdEx, default);
        }
        default: {
            return (0, fmt.Errorf("proto: illegal wireType %d"u8, wireType));
        }}

    }
    throw panic("unreachable");
}

public static error ErrInvalidLengthGenerated = fmt.Errorf("proto: negative length found during unmarshaling"u8);
public static error ErrIntOverflowGenerated = fmt.Errorf("proto: integer overflow"u8);

} // end resource_package
