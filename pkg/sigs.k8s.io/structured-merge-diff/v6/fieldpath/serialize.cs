/*
Copyright 2019 The Kubernetes Authors.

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

using bytes = bytes_package;
using io = io_package;
using @unsafe = unsafe_package;
using jsoniter = github.com.json_iterator.go.jsoniter_package;
using github.com.json_iterator.go;

partial class fieldpath_package {

internal static (slice<byte>, error) ToJSON⁔(/*this*/ ж<Set> Ꮡs) {
    ref var buf = ref heap<bytes.Buffer>(new bytes.Buffer(), out var Ꮡbuf);
    var err = Ꮡs.ToJSONStream(new bytes_BufferжWriter(Ꮡbuf));
    if (err != nil) {
        return (default, err);
    }
    return (buf.Bytes(), default);
}

internal static error ToJSONStream⁔(/*this*/ ж<Set> Ꮡs, io.Writer w) { GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();

    var stream = writePool.BorrowStream(w);
    defer(writePool.ReturnStream, stream, ref ᒐ);

    ref var r = ref heap(new reusableBuilder(), out var Ꮡr);

    stream.WriteObjectStart();
    var err = s.emitContentsV1(false, stream, Ꮡr);
    if (err != nil) {
        return err;
    }
    stream.WriteObjectEnd();
    return stream.Flush();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error manageMemory(ж<jsoniter.Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    var b = stream.Buffer();
    if (len(b) > 4096 || cap(b) - len(b) < 2048) {
        var err = stream.Flush(); if (err != nil) {
            return err;
        }
        stream.SetBuffer(b[..0]);
    }
    return default;
}

partial struct reusableBuilder {
    /*embed*/ public bytes_package.Buffer Buffer;
}

internal static @string unsafeString⁔(/*this*/ ref reusableBuilder r) {
    ref var b = ref heap<slice<byte>>(r.Buffer.Bytes(), out var Ꮡb);
    return ~Ꮡb.Reinterpret<slice<byte>, @string>();
}

internal static ж<bytes.Buffer> reset⁔(/*this*/ ж<reusableBuilder> Ꮡr) {
    Ꮡr.of(reusableBuilder.ᏑBuffer).Reset();
    return Ꮡr.ᏑBuffer;
}

internal static error emitContentsV1⁔(/*this*/ ref Set s, bool includeSelf, ж<jsoniter.Stream> Ꮡstream, ж<reusableBuilder> Ꮡr) {
    ref var stream = ref Ꮡstream.DerefOrNull();
    ref var r = ref Ꮡr.DerefOrNull();

    nint mi = 0;
    nint ci = 0;
    var first = true;
    [GoFunc("(*Set).emitContentsV1.func1")] void preWrite() {
        if (first) {
            first = false;
            return;
        }
        Ꮡstream.Value.WriteMore();
    }

    if (includeSelf && !(len(s.Members.members) == 0 && len(s.Children.members) == 0)) {
        preWrite();
        Ꮡstream.WriteObjectField(".");
        stream.WriteEmptyObject();
    }

    while (mi < len(s.Members.members) && ci < len(s.Children.members)) {
        var mpe = s.Members.members[mi];
        var cpe = s.Children.members[ci].pathElement;

        nint c = mpe.Compare(cpe); if (c < 0) {
            preWrite();
            var err = serializePathElementToWriter(new bytes_BufferжWriter(Ꮡr.reset()), mpe); if (err != nil) {
                return err;
            }
            Ꮡstream.WriteObjectField(r.unsafeString());
            stream.WriteEmptyObject();
            mi++;
        } else if (c > 0) {
            preWrite();
            {
                var err = serializePathElementToWriter(new bytes_BufferжWriter(Ꮡr.reset()), cpe); if (err != nil) {
                    return err;
                }
            }
            Ꮡstream.WriteObjectField(r.unsafeString());
            stream.WriteObjectStart();
            {
                var err = s.Children.members[ci].set.emitContentsV1(false, Ꮡstream, Ꮡr); if (err != nil) {
                    return err;
                }
            }
            stream.WriteObjectEnd();
            ci++;
        } else {
            preWrite();
            {
                var err = serializePathElementToWriter(new bytes_BufferжWriter(Ꮡr.reset()), cpe); if (err != nil) {
                    return err;
                }
            }
            Ꮡstream.WriteObjectField(r.unsafeString());
            stream.WriteObjectStart();
            {
                var err = s.Children.members[ci].set.emitContentsV1(true, Ꮡstream, Ꮡr); if (err != nil) {
                    return err;
                }
            }
            stream.WriteObjectEnd();
            mi++;
            ci++;
        }
    }

    while (mi < len(s.Members.members)) {
        var mpe = s.Members.members[mi];

        preWrite();
        var err = serializePathElementToWriter(new bytes_BufferжWriter(Ꮡr.reset()), mpe); if (err != nil) {
            return err;
        }
        Ꮡstream.WriteObjectField(r.unsafeString());
        stream.WriteEmptyObject();
        mi++;
    }

    while (ci < len(s.Children.members)) {
        var cpe = s.Children.members[ci].pathElement;

        preWrite();
        {
            var err = serializePathElementToWriter(new bytes_BufferжWriter(Ꮡr.reset()), cpe); if (err != nil) {
                return err;
            }
        }
        Ꮡstream.WriteObjectField(r.unsafeString());
        stream.WriteObjectStart();
        {
            var err = s.Children.members[ci].set.emitContentsV1(false, Ꮡstream, Ꮡr); if (err != nil) {
                return err;
            }
        }
        stream.WriteObjectEnd();
        ci++;
    }

    return manageMemory(Ꮡstream);
}

internal static error FromJSON⁔(/*this*/ ref Set s, io.Reader r) {
    var iter = jsoniter.Parse(jsoniter.ConfigCompatibleWithStandardLibrary, r, 4096);

    var (found, _) = readIterV1(iter);
    if (found == nil) {
        s = new Set();
    } else {
        s = found.Value;
    }
    if (iter.Error != nil) {
        return iter.Error;
    }
    iter.WhatIsNext(); if (iter.Error == nil) {
        iter.ReportError("managedFields parsing", "unexpected trailing data after JSON object");
        return iter.Error;
    }
    if (AreEqual(iter.Error, io.EOF)) {
        return default;
    }
    return iter.Error;
}

internal static (ж<Set> children, bool isMember) readIterV1(ж<jsoniter.Iterator> iter) {
    ж<Set> children = default;
    bool isMember = default;

    iter.ReadMapCB([GoFunc("readIterV1.func1")] (ж<jsoniter.Iterator> iterΔ1, @string key) => {
        if (key == "."u8) {
            isMember = true;
            iterΔ1.Skip();
            return true;
        }
        var (pe, err) = DeserializePathElement(key);
        if (AreEqual(err, ErrUnknownPathElementType)) {
            iterΔ1.Skip();
            return true;
        } else if (err != nil) {
            iterΔ1.ReportError("parsing key as path element", err.Error());
            iterΔ1.Skip();
            return true;
        }
        var (grandchildren, childIsMember) = readIterV1(iterΔ1);
        if (childIsMember) {
            if (children == nil) {
                children = Ꮡ(new Set());
            }
            var m = children.ᏑMembers.Ꮡmembers;
            var appendOK = len(m.ValueSlot) == 0 || (m.ValueSlot)[len(m.ValueSlot) - 1].Less(pe);
            if (appendOK) {
                m.ValueSlot = append(m.ValueSlot, pe);
            } else {
                children.ᏑMembers.Insert(pe);
            }
        }
        if (grandchildren != nil) {
            if (children == nil) {
                children = Ꮡ(new Set());
            }
            var m = children.ᏑChildren.Ꮡmembers;
            var appendOK = len(m.ValueSlot) == 0 || (m.ValueSlot)[len(m.ValueSlot) - 1].pathElement.Less(pe);
            if (appendOK) {
                m.ValueSlot = append(m.ValueSlot, new setNode(pe, grandchildren));
            } else {
                children.ᏑChildren.Descend(pe).Value = grandchildren.Value;
            }
        }
        return true;
    });
    if (children == nil) {
        isMember = true;
    }

    return (children, isMember);
}

} // end fieldpath_package
