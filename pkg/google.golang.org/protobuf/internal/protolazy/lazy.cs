// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using sort = sort_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;
using piface = go.google.golang.org.protobuf.runtime.protoiface_package;
using go.google.golang.org.protobuf.encoding;

partial class protolazy_package {

partial struct IndexEntry {
    public uint32 FieldNum;
    public uint32 Start;
    public uint32 End;
    public bool MultipleContiguous;
}

partial struct XXX_lazyUnmarshalInfo {
    internal ж<slice<IndexEntry>> index;
    public slice<byte> Protobuf;
    internal protoifaceꓸUnmarshalInputFlags unmarshalFlags;
}

internal static slice<byte> Buffer⁔(/*this*/ ref XXX_lazyUnmarshalInfo lazy) {
    return lazy.Protobuf;
}

internal static void SetBuffer⁔(/*this*/ ref XXX_lazyUnmarshalInfo lazy, slice<byte> b) {
    lazy.Protobuf = b;
}

internal static void SetUnmarshalFlags⁔(/*this*/ ref XXX_lazyUnmarshalInfo lazy, protoifaceꓸUnmarshalInputFlags f) {
    lazy.unmarshalFlags = f;
}

internal static protoifaceꓸUnmarshalInputFlags UnmarshalFlags⁔(/*this*/ ref XXX_lazyUnmarshalInfo lazy) {
    return lazy.unmarshalFlags;
}

internal static bool AllowedPartial⁔(/*this*/ ref XXX_lazyUnmarshalInfo lazy) {
    return ((protoifaceꓸUnmarshalInputFlags)(lazy.unmarshalFlags & piface.UnmarshalCheckRequired)) == 0;
}

internal static uint32 protoFieldNumber(uint32 tag) {
    return tag >> 3;
}

internal static (slice<IndexEntry>, error) buildIndex(slice<byte> buf) {
    var index = new slice<IndexEntry>(0, 16);
    uint32 lastProtoFieldNum = default;
    bool outOfOrder = default;

    BufferReader r = NewBufferReader(buf);

    while (!r.Done()) {
        uint32 tag = default;
        error err = default;
        nint curPos = r.Pos;
        {
            nint i = r.Pos;
            var bufΔ1 = r.Buf;

            if (i >= len(bufΔ1)) {
                return (default, errOutOfBounds);
            } else if (bufΔ1[i] < 0x80) {
                r.Pos++;
                tag = (uint32)bufΔ1[i];
            } else if (r.Remaining() < 5) {
                uint64 v = default;
                (v, err) = r.DecodeVarintSlow();
                tag = (uint32)v;
            } else {
                uint32 v = default;
                tag = (uint32)bufΔ1[i] & 127;
                i++;

                v = (uint32)bufΔ1[i];
                i++;
                tag |= (uint32)(((v & 127) << 7));
                if (v < 128) {
                    goto done;
                }

                v = (uint32)bufΔ1[i];
                i++;
                tag |= (uint32)(((v & 127) << 14));
                if (v < 128) {
                    goto done;
                }

                v = (uint32)bufΔ1[i];
                i++;
                tag |= (uint32)(((v & 127) << 21));
                if (v < 128) {
                    goto done;
                }

                v = (uint32)bufΔ1[i];
                i++;
                tag |= (uint32)(((v & 127) << 28));
                if (v < 128) {
                    goto done;
                }

                return (default, errOutOfBounds);

done:
                r.Pos = i;
            }
        }

        var fieldNum = protoFieldNumber(tag);
        if (fieldNum < lastProtoFieldNum) {
            outOfOrder = true;
        }

        var wireType = tag & 0x7;
        switch (((protowire.Type)(int8)wireType)) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            nint i = r.Pos;

            if (len(r.Buf) - i < 10) {
                (_, err) = r.DecodeVarintSlow();
                goto out2;
            }
            if (r.Buf[i] < 0x80) {
                goto @out;
            }
            i++;

            if (r.Buf[i] < 0x80) {
                goto @out;
            }
            i++;

            if (r.Buf[i] < 0x80) {
                goto @out;
            }
            i++;

            if (r.Buf[i] < 0x80) {
                goto @out;
            }
            i++;

            if (r.Buf[i] < 0x80) {
                goto @out;
            }
            i++;

            if (r.Buf[i] < 0x80) {
                goto @out;
            }
            i++;

            if (r.Buf[i] < 0x80) {
                goto @out;
            }
            i++;

            if (r.Buf[i] < 0x80) {
                goto @out;
            }
            i++;

            if (r.Buf[i] < 0x80) {
                goto @out;
            }
            i++;

            if (r.Buf[i] < 0x80) {
                goto @out;
            }
            return (default, errOverflow);
@out:
            r.Pos = i + 1;
            break;
        }
        case var ᴛ when ᴛ == protowire.Fixed64Type: {
            err = r.SkipFixed64();
            break;
        }
        case var ᴛ when ᴛ == protowire.BytesType: {
            uint32 n = default;
            (n, err) = r.DecodeVarint32();
            if (err == nil) {
                err = r.Skip((nint)n);
            }
            break;
        }
        case var ᴛ when ᴛ == protowire.StartGroupType: {
            err = r.SkipGroup(tag);
            break;
        }
        case var ᴛ when ᴛ == protowire.Fixed32Type: {
            err = r.SkipFixed32();
            break;
        }
        default: {
            err = fmt.Errorf("Unexpected wire type (%d)"u8, wireType);
            break;
        }}

out2:
        if (err != nil) {
            return (default, err);
        }
        if (fieldNum != lastProtoFieldNum) {
            index = append(index, new IndexEntry(FieldNum: fieldNum,
                Start: (uint32)curPos,
                End: (uint32)r.Pos));
        } else {
            index[len(index) - 1].End = (uint32)r.Pos;
            index[len(index) - 1].MultipleContiguous = true;
        }
        lastProtoFieldNum = fieldNum;
    }
    if (outOfOrder) {
        var indexʗ1 = index;
        sort.Slice(index, [GoFunc("buildIndex.func1")] (nint i, nint j) => indexʗ1[i].FieldNum < indexʗ1[j].FieldNum || (indexʗ1[i].FieldNum == indexʗ1[j].FieldNum && indexʗ1[i].Start < indexʗ1[j].Start));
    }
    return (index, default);
}

internal static nint /*size*/ SizeField⁔(/*this*/ ж<XXX_lazyUnmarshalInfo> Ꮡlazy, uint32 num) {
    nint size = default;

    var (start, end, found, _, multipleEntries) = Ꮡlazy.FindFieldInProto(num);
    if (multipleEntries != nil) {
        foreach (var (_, entry) in range(multipleEntries)) {
            size += (nint)(entry.End - entry.Start);
        }
        return size;
    }
    if (!found) {
        return 0;
    }
    return (nint)(end - start);
}

internal static (slice<byte>, bool) AppendField⁔(/*this*/ ж<XXX_lazyUnmarshalInfo> Ꮡlazy, slice<byte> b, uint32 num) {
    ref var lazy = ref Ꮡlazy.DerefOrNull();

    var (start, end, found, _, multipleEntries) = Ꮡlazy.FindFieldInProto(num);
    if (multipleEntries != nil) {
        foreach (var (_, entry) in range(multipleEntries)) {
            b = appendꓸꓸꓸ(b, lazy.Protobuf.slice((nint)(entry.Start), (nint)(entry.End)));
        }
        return (b, true);
    }
    if (!found) {
        return (default, false);
    }
    b = appendꓸꓸꓸ(b, lazy.Protobuf.slice((nint)(start), (nint)(end)));
    return (b, true);
}

internal static void SetIndex⁔(/*this*/ ж<XXX_lazyUnmarshalInfo> Ꮡlazy, slice<IndexEntry> indexʗp) {
    ref var index = ref heap(indexʗp, out var Ꮡindex);

    atomicStoreIndex(Ꮡlazy.Ꮡindex, Ꮡindex);
}

internal static (uint32 start, uint32 end, bool found, bool multipleContiguous, slice<IndexEntry> multipleEntries) FindFieldInProto⁔(/*this*/ ж<XXX_lazyUnmarshalInfo> Ꮡlazy, uint32 fieldNum) {
    ref var lazy = ref Ꮡlazy.DerefOrNull();

    if (lazy.Protobuf == nil) {
        return (0, 0, false, false, default);
    }
    var index = atomicLoadIndex(Ꮡlazy.Ꮡindex);
    if (index == nil) {
        ref var r = ref heap<slice<IndexEntry>>(out var Ꮡr);
        (r, var err) = buildIndex(lazy.Protobuf);
        if (err != nil) {
            throw panic(fmt.Sprintf("findFieldInfo: error building index when looking for field %d: %v"u8, fieldNum, err));
        }
        index = Ꮡr;
        atomicStoreIndex(Ꮡlazy.Ꮡindex, index);
    }
    return lookupField(ref (index).DerefOrNull(), fieldNum);
}

internal static (uint32 start, uint32 end, bool found, bool multipleContiguous, slice<IndexEntry> multipleEntries) lookupField(ref slice<IndexEntry> indexp, uint32 fieldNum) {
    var index = indexp;
    foreach (var (iᴛ1, entry) in range(index)) {
        var i = iᴛ1;

        if (fieldNum == entry.FieldNum) {
            if (i < len(index) - 1 && entry.FieldNum == index[i + 1].FieldNum) {
                var multiple = new slice<IndexEntry>(1, 2);
                multiple[0] = new IndexEntry(fieldNum, entry.Start, entry.End, entry.MultipleContiguous);
                i++;
                while (i < len(index) && index[i].FieldNum == fieldNum) {
                    multiple = append(multiple, new IndexEntry(fieldNum, index[i].Start, index[i].End, index[i].MultipleContiguous));
                    i++;
                }
                return (0, 0, false, false, multiple);
            }
            return (entry.Start, entry.End, true, entry.MultipleContiguous, default);
        }
        if (fieldNum < entry.FieldNum) {
            return (0, 0, false, false, default);
        }
    }
    return (0, 0, false, false, default);
}

} // end protolazy_package
