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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using fmt = fmt_package;
using io = io_package;

partial class v1_package {

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ FieldsV1 _) {
    return new map<@string, @string>{
        [""] = "FieldsV1 stores a set of fields in a data structure like a Trie, in JSON format.\n\nEach key is either a '.' representing the field itself, and will always map to an empty set, or a string representing a sub-field or item. The string will follow one of these four formats: 'f:<name>', where <name> is the name of a field in a struct, or key in a map 'v:<value>', where <value> is the exact json formatted value of a list item 'i:<index>', where <index> is position of a item in a list 'k:<keys>', where <keys> is a map of  a list item's key fields to their unique values If a key maps to an empty Fields value, the field that key represents is part of the set.\n\nThe exact format is defined in sigs.k8s.io/structured-merge-diff"
    };
}

partial interface FieldsV1Reader :
    io.Reader,
    io.ReaderAt
{
    int64 Size();
}

internal static ж<FieldsV1> DeepCopy⁔(/*this*/ ж<FieldsV1> Ꮡf) {
    if (Ꮡf == nil) {
        return default;
    }
    var @out = @new<FieldsV1>();
    Ꮡf.DeepCopyInto(@out);
    return @out;
}

internal static (slice<byte> dAtA, error err) Marshal⁔(/*this*/ ж<FieldsV1> Ꮡf) {
    slice<byte> dAtA = default;
    error err = default;

    nint size = Ꮡf.Size();
    dAtA = new slice<byte>(size);
    (var n, err) = Ꮡf.MarshalToSizedBuffer(dAtA.slice(0, size));
    if (err != nil) {
        return (default, err);
    }
    return (dAtA.slice(0, n), default);
}

internal static (nint, error) MarshalTo⁔(/*this*/ ж<FieldsV1> Ꮡf, slice<byte> dAtA) {
    nint size = Ꮡf.Size();
    return Ꮡf.MarshalToSizedBuffer(dAtA.slice(0, size));
}

internal static (nint, error) MarshalToSizedBuffer⁔(/*this*/ ж<FieldsV1> Ꮡf, slice<byte> dAtA) {
    nint i = len(dAtA);
    _ = i;
    nint l = default;
    _ = l;
    var rawBytes = Ꮡf.GetRawBytes();
    if (len(rawBytes) > 0) {
        i -= len(rawBytes);
        copy(dAtA.slice(i), rawBytes);
        i = encodeVarintGenerated(dAtA, i, (uint64)len(rawBytes));
        i--;
        dAtA[i] = 0xa;
    }
    return (len(dAtA) - i, default);
}

internal static partial nint /*n*/ Size⁔(/*this*/ ж<FieldsV1> Ꮡf) {
    nint n = default;

    if (Ꮡf == nil) {
        return 0;
    }
    nint l = default;
    _ = l;
    nint lΔ1 = (nint)Ꮡf.GetRawReader().Size(); if (lΔ1 > 0) {
        n += 1 + lΔ1 + sovGenerated((uint64)lΔ1);
    }
    return n;
}

internal static error Unmarshal⁔(/*this*/ ж<FieldsV1> Ꮡf, slice<byte> dAtA) {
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
            return fmt.Errorf("proto: FieldsV1: wiretype end group for non-group"u8);
        }
        if (fieldNum <= 0) {
            return fmt.Errorf("proto: FieldsV1: illegal tag %d (wire type %d)"u8, fieldNum, wire);
        }
        switch (fieldNum) {
        case 1: {
            if (wireType != 2) {
                return fmt.Errorf("proto: wrong wireType = %d for field Raw"u8, wireType);
            }
            nint byteLen = default;
            for (nuint shift = (nuint)0; ; shift += 7) {
                if (shift >= 64) {
                    return ErrIntOverflowGenerated;
                }
                if (iNdEx >= l) {
                    return io.ErrUnexpectedEOF;
                }
                var b = dAtA[iNdEx];
                iNdEx++;
                byteLen |= (nint)(((nint)((byte)(b & 0x7F))).Lsh(shift));
                if (b < 0x80) {
                    break;
                }
            }
            if (byteLen < 0) {
                return ErrInvalidLengthGenerated;
            }
            nint postIndex = iNdEx + byteLen;
            if (postIndex < 0) {
                return ErrInvalidLengthGenerated;
            }
            if (postIndex > l) {
                return io.ErrUnexpectedEOF;
            }

            Ꮡf.SetRawBytes(dAtA.slice(iNdEx, postIndex));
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

} // end v1_package
