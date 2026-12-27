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

using bytes = bytes_package;
using fmt = fmt_package;
using io = io_package;
using strings = strings_package;
using jsoniter = github.com.json_iterator.go.jsoniter_package;
using yaml = global::go.go.yaml.@in.yaml.v2.yaml_package;
using github.com.json_iterator.go;

partial class value_package {

internal static jsoniter.IteratorPool readPool;
internal static void initᴛreadPool() { readPool = jsoniter.NewIterator(jsoniter.ConfigCompatibleWithStandardLibrary).Pool(); }
internal static jsoniter.StreamPool writePool;
internal static void initᴛwritePool() { writePool = jsoniter.NewStream(jsoniter.ConfigCompatibleWithStandardLibrary, default, 1024).Pool(); }

partial interface Value {
    bool IsMap();
    bool IsList();
    bool IsBool();
    bool IsInt();
    bool IsFloat();
    bool IsString();
    bool IsNull();
    Map AsMap();
    Map AsMapUsing(Allocator _);
    List AsList();
    List AsListUsing(Allocator _);
    bool AsBool();
    int64 AsInt();
    float64 AsFloat();
    @string AsString();
    any Unstructured();
}

public static (Value, error) FromJSON(slice<byte> input) {
    return FromJSONFast(input);
}

public static (Value, error) FromJSONFast(slice<byte> input) { GoFrame ᒐ = default; try {
    var iter = readPool.BorrowIterator(input);
    defer(readPool.ReturnIterator, iter, ref ᒐ);
    return readJSONIter(iter);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static (slice<byte>, error) ToJSON(Value v) { GoFrame ᒐ = default; try {
    ref var buf = ref heap<bytes.Buffer>(new bytes.Buffer(), out var Ꮡbuf);
    var stream = writePool.BorrowStream(new bytes_BufferжWriter(Ꮡbuf));
    defer(writePool.ReturnStream, stream, ref ᒐ);
    writeJSONStream(v, stream);
    var b = stream.Buffer();
    var err = stream.Flush();
    stream.SetBuffer(b[..0]);
    return (buf.Bytes(), err);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (Value, error) readJSONIter(ж<jsoniter.Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    var v = Ꮡiter.Read();
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        return (default, iter.Error);
    }
    iter.WhatIsNext(); if (iter.Error == nil) {
        iter.ReportError("managedFields parsing", "unexpected trailing data after JSON object");
        return (default, iter.Error);
    }
    return (NewValueInterface(v), default);
}

internal static partial void writeJSONStream(Value v, ж<jsoniter.Stream> stream) {
    stream.WriteVal(v.Unstructured());
}

public static partial (slice<byte>, error) ToYAML(Value v) {
    return yaml.Marshal(v.Unstructured());
}

public static bool ΔEquals(Value lhs, Value rhs) {
    return EqualsUsing(new heapAllocatorжAllocator(HeapAllocator), lhs, rhs);
}

public static bool EqualsUsing(Allocator a, Value lhs, Value rhs) { GoFrame ᒐ = default; try {
    if (lhs.IsFloat() || rhs.IsFloat()) {
        float64 lf = default;
        if (lhs.IsFloat()) {
            lf = lhs.AsFloat();
        } else if (lhs.IsInt()) {
            lf = (float64)lhs.AsInt();
        } else {
            return false;
        }
        float64 rf = default;
        if (rhs.IsFloat()) {
            rf = rhs.AsFloat();
        } else if (rhs.IsInt()) {
            rf = (float64)rhs.AsInt();
        } else {
            return false;
        }
        return lf == rf;
    }
    if (lhs.IsInt()) {
        if (rhs.IsInt()) {
            return lhs.AsInt() == rhs.AsInt();
        }
        return false;
    } else if (rhs.IsInt()) {
        return false;
    }
    if (lhs.IsString()) {
        if (rhs.IsString()) {
            return lhs.AsString() == rhs.AsString();
        }
        return false;
    } else if (rhs.IsString()) {
        return false;
    }
    if (lhs.IsBool()) {
        if (rhs.IsBool()) {
            return lhs.AsBool() == rhs.AsBool();
        }
        return false;
    } else if (rhs.IsBool()) {
        return false;
    }
    if (lhs.IsList()) {
        if (rhs.IsList()) {
            var lhsList = lhs.AsListUsing(a);
            defer(a.Free, lhsList, ref ᒐ);
            var rhsList = rhs.AsListUsing(a);
            defer(a.Free, rhsList, ref ᒐ);
            return lhsList.EqualsUsing(a, rhsList);
        }
        return false;
    } else if (rhs.IsList()) {
        return false;
    }
    if (lhs.IsMap()) {
        if (rhs.IsMap()) {
            var lhsList = lhs.AsMapUsing(a);
            defer(a.Free, lhsList, ref ᒐ);
            var rhsList = rhs.AsMapUsing(a);
            defer(a.Free, rhsList, ref ᒐ);
            return lhsList.EqualsUsing(a, rhsList);
        }
        return false;
    } else if (rhs.IsMap()) {
        return false;
    }
    if (lhs.IsNull()) {
        if (rhs.IsNull()) {
            return true;
        }
        return false;
    } else if (rhs.IsNull()) {
        return false;
    }
    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static @string ΔToString(Value v) {
    if (v.IsNull()) {
        return "null";
    }
    switch (ᐧ) {
    case {} when v.IsFloat(): {
        return fmt.Sprintf("%v"u8, v.AsFloat());
    }
    case {} when v.IsInt(): {
        return fmt.Sprintf("%v"u8, v.AsInt());
    }
    case {} when v.IsString(): {
        return fmt.Sprintf("%q"u8, v.AsString());
    }
    case {} when v.IsBool(): {
        return fmt.Sprintf("%v"u8, v.AsBool());
    }
    case {} when v.IsList(): {
        var strs = slice<@string>([]);
        var list = v.AsList();
        for (nint i = 0; i < list.Length(); i++) {
            strs = append(strs, ΔToString(list.At(i)));
        }
        return "["u8 + strings.Join(strs, ",") + "]"u8;
    }
    case {} when v.IsMap(): {
        ref var strs = ref heap<slice<@string>>(slice<@string>([]), out var Ꮡstrs);
        v.AsMap().Iterate([GoFunc("ToString.func1")] (@string k, Value vΔ2) => {
            var evalᴛ1 = ΔToString(vΔ2);
            var evalᴛ2 = fmt.Sprintf("%v=%v"u8, k, evalᴛ1);
            Ꮡstrs.ValueSlot = append(Ꮡstrs.ValueSlot, evalᴛ2);
            return true;
        });
        return strings.Join(strs, "");
    }}

    return "{{undefined}}";
}

public static bool Less(Value lhs, Value rhs) {
    return Compare(lhs, rhs) == -1;
}

public static nint Compare(Value lhs, Value rhs) {
    return CompareUsing(new heapAllocatorжAllocator(HeapAllocator), lhs, rhs);
}

public static nint CompareUsing(Allocator a, Value lhs, Value rhs) { GoFrame ᒐ = default; try {
    if (lhs.IsFloat()) {
        if (!rhs.IsFloat()) {
            if (rhs.IsInt()) {
                return FloatCompare(lhs.AsFloat(), (float64)rhs.AsInt());
            }
            return -1;
        }
        return FloatCompare(lhs.AsFloat(), rhs.AsFloat());
    } else if (rhs.IsFloat()) {
        if (lhs.IsInt()) {
            return FloatCompare((float64)lhs.AsInt(), rhs.AsFloat());
        }
        return 1;
    }

    if (lhs.IsInt()) {
        if (!rhs.IsInt()) {
            return -1;
        }
        return IntCompare(lhs.AsInt(), rhs.AsInt());
    } else if (rhs.IsInt()) {
        return 1;
    }

    if (lhs.IsString()) {
        if (!rhs.IsString()) {
            return -1;
        }
        return strings.Compare(lhs.AsString(), rhs.AsString());
    } else if (rhs.IsString()) {
        return 1;
    }

    if (lhs.IsBool()) {
        if (!rhs.IsBool()) {
            return -1;
        }
        return BoolCompare(lhs.AsBool(), rhs.AsBool());
    } else if (rhs.IsBool()) {
        return 1;
    }

    if (lhs.IsList()) {
        if (!rhs.IsList()) {
            return -1;
        }
        var lhsList = lhs.AsListUsing(a);
        defer(a.Free, lhsList, ref ᒐ);
        var rhsList = rhs.AsListUsing(a);
        defer(a.Free, rhsList, ref ᒐ);
        return ListCompareUsing(a, lhsList, rhsList);
    } else if (rhs.IsList()) {
        return 1;
    }
    if (lhs.IsMap()) {
        if (!rhs.IsMap()) {
            return -1;
        }
        var lhsMap = lhs.AsMapUsing(a);
        defer(a.Free, lhsMap, ref ᒐ);
        var rhsMap = rhs.AsMapUsing(a);
        defer(a.Free, rhsMap, ref ᒐ);
        return MapCompareUsing(a, lhsMap, rhsMap);
    } else if (rhs.IsMap()) {
        return 1;
    }
    if (lhs.IsNull()) {
        if (!rhs.IsNull()) {
            return -1;
        }
        return 0;
    } else if (rhs.IsNull()) {
        return 1;
    }

    return 0;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end value_package
