/*
Copyright 2013 Google Inc. All Rights Reserved.
Copyright 2022 The Kubernetes Authors.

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

namespace go.k8s.io.klog.v2.@internal;

using bytes = bytes_package;
using errors = errors_package;
using flag = flag_package;
using fmt = fmt_package;
using filepath = path.filepath_package;
using runtime = runtime_package;
using strconv = strconv_package;
using strings = strings_package;
using sync = sync_package;
using atomic = go.sync.atomic_package;
using go.sync;
using io = io_package;
using path;

partial class verbosity_package {

public static ж<VState> New() {
    var vs = @new<VState>();

    vs.vmodule.vs = vs;
    vs.verbosity.vs = vs;

    return vs;
}

partial interface Value :
    flag.Value
{
    @string Type();
}

internal static Value V⁔(/*this*/ ж<VState> Ꮡvs) {
    return new levelSpecжValue(Ꮡvs.Ꮡverbosity);
}

internal static Value VModule⁔(/*this*/ ж<VState> Ꮡvs) {
    return new moduleSpecжValue(Ꮡvs.Ꮡvmodule);
}

partial struct VState {
    internal sync.Mutex mu;
    internal moduleSpec vmodule;
    internal levelSpec verbosity;
    internal array<uintptr> pcs = new(1);
    internal map<uintptr, Level> vmap;
    internal int32 filterLength;
}

partial struct Level /*num:int32*/;

partial struct levelSpec {
    internal ж<VState> vs;
    internal Level l;
}

internal static Level get⁔(/*this*/ ж<levelSpec> Ꮡl) {
    return (Level)atomic.LoadInt32(Ꮡl.Ꮡl.Reinterpret<Level, int32>());
}

internal static void set⁔(/*this*/ ж<levelSpec> Ꮡl, Level val) {
    atomic.StoreInt32(Ꮡl.Ꮡl.Reinterpret<Level, int32>(), (int32)val);
}

internal static @string String⁔(/*this*/ ref levelSpec l) {
    return strconv.FormatInt((int64)l.l, 10);
}

internal static any Get⁔(/*this*/ ref levelSpec l) {
    return (int32)l.l;
}

internal static @string Type⁔(/*this*/ ref levelSpec l) {
    return "Level";
}

internal static error Set⁔(/*this*/ ж<levelSpec> Ꮡl, @string value) { GoFrame ᒐ = default; try {
    ref var l = ref Ꮡl.DerefOrNull();

    var (v, err) = strconv.ParseInt(value, 10, 32);
    if (err != nil) {
        return err;
    }
    l.vs.Ꮡmu.Lock();
    defer(Ꮡl.Value.vs.Ꮡmu.Unlock, ref ᒐ);
    l.vs.set((Level)(int32)v, l.vs.vmodule.filter, false);
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

partial struct moduleSpec {
    internal ж<VState> vs;
    internal slice<modulePat> filter;
}

partial struct modulePat {
    internal @string pattern;
    internal bool literal;
    internal Level level;
}

internal static bool match⁔(/*this*/ ref modulePat m, @string @file) {
    if (m.literal) {
        return @file == m.pattern;
    }
    var (match, _) = filepath.Match(m.pattern, @file);
    return match;
}

internal static @string String⁔(/*this*/ ж<moduleSpec> Ꮡm) { GoFrame ᒐ = default; try {
    ref var m = ref Ꮡm.DerefOrNull();

    if (m.vs != nil) {
        m.vs.Ꮡmu.Lock();
        defer(Ꮡm.Value.vs.Ꮡmu.Unlock, ref ᒐ);
    }
    ref var b = ref heap(new bytes.Buffer(), out var Ꮡb);
    foreach (var (i, f) in range(m.filter)) {
        if (i > 0) {
            b.WriteRune(',');
        }
        fmt.Fprintf(new bytes_BufferжWriter(Ꮡb), "%s=%d"u8, f.pattern, f.level);
    }
    return Ꮡb.String();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static any Get⁔(/*this*/ ref moduleSpec m) {
    return default;
}

internal static @string Type⁔(/*this*/ ref moduleSpec m) {
    return "pattern=N,...";
}

internal static error errVmoduleSyntax = errors.New("syntax error: expect comma-separated list of filename=N");

internal static error Set⁔(/*this*/ ж<moduleSpec> Ꮡm, @string value) { GoFrame ᒐ = default; try {
    ref var m = ref Ꮡm.DerefOrNull();

    slice<modulePat> filter = default;
    foreach (var (_, pat) in range(strings.Split(value, ","))) {
        if (len(pat) == 0) {
            continue;
        }
        var patLev = strings.Split(pat, "=");
        if (len(patLev) != 2 || len(patLev[0]) == 0 || len(patLev[1]) == 0) {
            return errVmoduleSyntax;
        }
        @string pattern = patLev[0];
        var (v, err) = strconv.ParseInt(patLev[1], 10, 32);
        if (err != nil) {
            return errors.New("syntax error: expect comma-separated list of filename=N");
        }
        if (v < 0) {
            return errors.New("negative value for vmodule level");
        }
        if (v == 0) {
            continue;
        }
        filter = append(filter, new modulePat(pattern, isLiteral(pattern), (Level)(int32)v));
    }
    m.vs.Ꮡmu.Lock();
    defer(Ꮡm.Value.vs.Ꮡmu.Unlock, ref ᒐ);
    m.vs.set(m.vs.verbosity.l, filter, true);
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static bool isLiteral(@string pattern) {
    return !strings.ContainsAny(pattern, @"\*?[]");
}

internal static void set⁔(/*this*/ ж<VState> Ꮡvs, Level l, slice<modulePat> filter, bool setFilter) {
    ref var vs = ref Ꮡvs.DerefOrNull();

    Ꮡvs.Ꮡverbosity.set(0);
    atomic.StoreInt32(Ꮡvs.ᏑfilterLength, 0);

    if (setFilter) {
        vs.vmodule.filter = filter;
        vs.vmap = new map<uintptr, Level>();
    }

    atomic.StoreInt32(Ꮡvs.ᏑfilterLength, (int32)len(filter));
    Ꮡvs.Ꮡverbosity.set(l);
}

internal static partial bool Enabled⁔(/*this*/ ж<VState> Ꮡvs, Level level, nint depth) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var vs = ref Ꮡvs.DerefOrNull();

    if (Ꮡvs.Ꮡverbosity.get() >= level) {
        return true;
    }

    if (atomic.LoadInt32(Ꮡvs.ᏑfilterLength) > 0) {
        vs.mu.Lock();
        /* defer vs.mu.Unlock() */ ᒐd1 = true;
        if (runtime.Callers(depth + 2, vs.pcs[..]) == 0) {
            return false;
        }
        var pc = vs.pcs[0] - 1;
        var (v, ok) = vs.vmap[pc, ꟷ];
        if (!ok) {
            v = vs.setV(pc);
        }
        return v >= level;
    }
    return false;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡvs.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static Level setV⁔(/*this*/ ref VState vs, uintptr pc) {
    var fn = runtime.FuncForPC(pc);
    var (@file, _) = fn.FileLine(pc);
    @file = strings.TrimSuffix(@file, ".go");
    nint slash = strings.LastIndex(@file, "/"); if (slash >= 0) {
        @file = @file.slice(slash + 1);
    }
    foreach (var (_, vᴛ1) in range(vs.vmodule.filter)) {
        var filter = vᴛ1;

        if (filter.match(@file)) {
            vs.vmap[pc] = filter.level;
            return filter.level;
        }
    }
    vs.vmap[pc] = 0;
    return 0;
}

} // end verbosity_package
