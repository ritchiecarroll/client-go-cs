// Go support for leveled logs, analogous to https://code.google.com/p/google-glog/
//
// Copyright 2013 Google Inc. All Rights Reserved.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

namespace go.k8s.io.klog.v2;

using bufio = bufio_package;
using bytes = bytes_package;
using errors = errors_package;
using flag = flag_package;
using fmt = fmt_package;
using io = io_package;
using stdLog = log_package;
using math = math_package;
using os = os_package;
using filepath = path.filepath_package;
using runtime = runtime_package;
using strconv = strconv_package;
using strings = strings_package;
using sync = sync_package;
using atomic = go.sync.atomic_package;
using time = time_package;
using buffer = go.k8s.io.klog.v2.@internal.buffer_package;
using clock = go.k8s.io.klog.v2.@internal.clock_package;
using dbg = go.k8s.io.klog.v2.@internal.dbg_package;
using serialize = go.k8s.io.klog.v2.@internal.serialize_package;
using severity = go.k8s.io.klog.v2.@internal.severity_package;
using fs = go.io.fs_package;
using github.com.go_logr;
using go.io;
using go.k8s.io.klog.v2.@internal;
using go.sync;
using log = log_package;
using logr = github.com.go_logr.logr_package;
using path;
using ꓸꓸꓸany = variadic<any>;

partial class klog_package {

partial struct severityValue {
    /*embed*/ public go.k8s.io.klog.v2.@internal.severity_package.Severity Severity;
}

internal static severity.Severity get⁔(/*this*/ ж<severityValue> Ꮡs) {
    return (severity.Severity)atomic.LoadInt32(Ꮡs.ᏑSeverity.Reinterpret<severity.Severity, int32>());
}

internal static void set⁔(/*this*/ ж<severityValue> Ꮡs, severity.Severity val) {
    atomic.StoreInt32(Ꮡs.ᏑSeverity.Reinterpret<severity.Severity, int32>(), (int32)val);
}

internal static @string String⁔(/*this*/ ref severityValue s) {
    return strconv.FormatInt((int64)s.Severity, 10);
}

internal static any Get⁔(/*this*/ ref severityValue s) {
    return s.Severity;
}

internal static error Set⁔(/*this*/ ж<severityValue> Ꮡs, @string value) {
    severity.Severity threshold = default;
    var (v, ok) = severity.ByName(value); if (ok) {
        threshold = v;
    } else {
        var (vΔ1, err) = strconv.ParseInt(value, 10, 32);
        if (err != nil) {
            return err;
        }
        threshold = (severity.Severity)(int32)vΔ1;
    }
    Ꮡs.set(threshold);
    return default;
}

partial struct OutputStats {
    internal int64 lines;
    internal int64 bytes;
}

internal static int64 Lines⁔(/*this*/ ж<OutputStats> Ꮡs) {
    return atomic.LoadInt64(Ꮡs.Ꮡlines);
}

internal static int64 Bytes⁔(/*this*/ ж<OutputStats> Ꮡs) {
    return atomic.LoadInt64(Ꮡs.Ꮡbytes);
}


partial struct Statsᴛ1 /*dyn*/ {
    public OutputStats Info, Warning, Error;
}
public static readonly ж<Statsᴛ1> ᏑStats = new StaticBox<Statsᴛ1>(default(Statsᴛ1));
public static ref Statsᴛ1 Stats => ref ((StaticBox<Statsᴛ1>)ᏑStats).ValueSlot;

internal static array<ж<OutputStats>> severityStats;
internal static void initᴛseverityStats() { severityStats = new golib.SparseArray<ж<OutputStats>>{
    [severity.InfoLog] = ᏑStats.of(Statsᴛ1.ᏑInfo),
    [severity.WarningLog] = ᏑStats.of(Statsᴛ1.ᏑWarning),
    [severity.ErrorLog] = ᏑStats.of(Statsᴛ1.ᏑError)
}.array(4); }

partial struct Level /*num:int32*/;

internal static Level get⁔(/*this*/ ж<Level> Ꮡl) {
    return (Level)atomic.LoadInt32(Ꮡl.Reinterpret<Level, int32>());
}

internal static void set⁔(/*this*/ ж<Level> Ꮡl, Level val) {
    atomic.StoreInt32(Ꮡl.Reinterpret<Level, int32>(), (int32)val);
}

internal static @string String⁔(/*this*/ ref Level l) {
    return strconv.FormatInt((int64)(l), 10);
}

internal static any Get⁔(/*this*/ ref Level l) {
    return l;
}

internal static error Set⁔(/*this*/ ref Level l, @string value) { GoFrame ᒐ = default; try {
    var (v, err) = strconv.ParseInt(value, 10, 32);
    if (err != nil) {
        return err;
    }
    Ꮡlogging.Ꮡmu.Lock();
    defer(Ꮡlogging.Ꮡmu.Unlock, ref ᒐ);
    Ꮡlogging.setVState((Level)(int32)v, logging.vmodule.filter, false);
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

partial struct moduleSpec {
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

    Ꮡlogging.Ꮡmu.Lock();
    defer(Ꮡlogging.Ꮡmu.Unlock, ref ᒐ);
    return m.serialize();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static @string serialize⁔(/*this*/ ref moduleSpec m) {
    ref var b = ref heap(new bytes.Buffer(), out var Ꮡb);
    foreach (var (i, f) in range(m.filter)) {
        if (i > 0) {
            b.WriteRune(',');
        }
        fmt.Fprintf(new bytes_BufferжWriter(Ꮡb), "%s=%d"u8, f.pattern, f.level);
    }
    return Ꮡb.String();
}

internal static any Get⁔(/*this*/ ref moduleSpec m) {
    return default;
}

internal static error errVmoduleSyntax = errors.New("syntax error: expect comma-separated list of filename=N");

internal static error Set⁔(/*this*/ ref moduleSpec m, @string value) { GoFrame ᒐ = default; try {
    var (filter, err) = parseModuleSpec(value);
    if (err != nil) {
        return err;
    }
    Ꮡlogging.Ꮡmu.Lock();
    defer(Ꮡlogging.Ꮡmu.Unlock, ref ᒐ);
    Ꮡlogging.setVState(logging.verbosity, filter, true);
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (slice<modulePat>, error) parseModuleSpec(@string value) {
    slice<modulePat> filter = default;
    foreach (var (_, pat) in range(strings.Split(value, ","))) {
        if (len(pat) == 0) {
            continue;
        }
        var patLev = strings.Split(pat, "=");
        if (len(patLev) != 2 || len(patLev[0]) == 0 || len(patLev[1]) == 0) {
            return (default, errVmoduleSyntax);
        }
        @string pattern = patLev[0];
        var (v, err) = strconv.ParseInt(patLev[1], 10, 32);
        if (err != nil) {
            return (default, errors.New("syntax error: expect comma-separated list of filename=N"));
        }
        if (v < 0) {
            return (default, errors.New("negative value for vmodule level"));
        }
        if (v == 0) {
            continue;
        }
        filter = append(filter, new modulePat(pattern, isLiteral(pattern), (Level)(int32)v));
    }
    return (filter, default);
}

internal static bool isLiteral(@string pattern) {
    return !strings.ContainsAny(pattern, @"\*?[]");
}

partial struct traceLocation {
    internal @string @file;
    internal nint line;
}

internal static bool isSet⁔(/*this*/ ref traceLocation t) {
    return t.line > 0;
}

internal static bool match⁔(/*this*/ ref traceLocation t, @string @file, nint line) {
    if (t.line != line) {
        return false;
    }
    nint i = strings.LastIndex(@file, "/"); if (i >= 0) {
        @file = @file.slice(i + 1);
    }
    return t.@file == @file;
}

internal static @string String⁔(/*this*/ ж<traceLocation> Ꮡt) { GoFrame ᒐ = default; try {
    ref var t = ref Ꮡt.DerefOrNull();

    Ꮡlogging.Ꮡmu.Lock();
    defer(Ꮡlogging.Ꮡmu.Unlock, ref ᒐ);
    return fmt.Sprintf("%s:%d"u8, t.@file, t.line);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static any Get⁔(/*this*/ ref traceLocation t) {
    return default;
}

internal static error errTraceSyntax = errors.New("syntax error: expect file.go:234");

internal static error Set⁔(/*this*/ ж<traceLocation> Ꮡt, @string value) { GoFrame ᒐ = default; try {
    ref var t = ref Ꮡt.DerefOrNull();

    if (value == ""u8) {
        Ꮡlogging.Ꮡmu.Lock();
        defer(Ꮡlogging.Ꮡmu.Unlock, ref ᒐ);
        t.line = 0;
        t.@file = "";
        return default;
    }
    var fields = strings.Split(value, ":");
    if (len(fields) != 2) {
        return errTraceSyntax;
    }
    @string @file = fields[0];
    @string line = fields[1];
    if (!strings.Contains(@file, ".")) {
        return errTraceSyntax;
    }
    var (v, err) = strconv.Atoi(line);
    if (err != nil) {
        return errTraceSyntax;
    }
    if (v <= 0) {
        return errors.New("negative or zero value for level");
    }
    Ꮡlogging.Ꮡmu.Lock();
    defer(Ꮡlogging.Ꮡmu.Unlock, ref ᒐ);
    t.line = v;
    t.@file = @file;
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static readonly ж<loggingT> Ꮡlogging = new StaticBox<loggingT>(new loggingT(nil));
internal static ref loggingT logging => ref ((StaticBox<loggingT>)Ꮡlogging).ValueSlot;
internal static readonly ж<flag.FlagSet> ᏑcommandLine = new StaticBox<flag.FlagSet>(default(flag.FlagSet));
internal static ref flag.FlagSet commandLine => ref ((StaticBox<flag.FlagSet>)ᏑcommandLine).ValueSlot;

internal static void init() {
    logging.stderrThreshold = new severityValue(
        Severity: severity.ErrorLog
    );
    logging.alsologtostderrthreshold = new severityValue(
        Severity: severity.InfoLog
    );
    Ꮡlogging.setVState(0, default, false);

    commandLine.StringVar(Ꮡlogging.of(loggingT.ᏑlogDir), "log_dir", "", "If non-empty, write log files in this directory (no effect when -logtostderr=true)");
    commandLine.StringVar(Ꮡlogging.of(loggingT.ᏑlogFile), "log_file", "", "If non-empty, use this log file (no effect when -logtostderr=true)");
    commandLine.Uint64Var(Ꮡlogging.of(loggingT.ᏑlogFileMaxSizeMB), "log_file_max_size", 1800,
        "Defines the maximum size a log file can grow to (no effect when -logtostderr=true). Unit is megabytes. "u8 + "If the value is 0, the maximum file size is unlimited."u8);
    commandLine.BoolVar(Ꮡlogging.of(loggingT.ᏑtoStderr), "logtostderr", true, "log to standard error instead of files");
    commandLine.BoolVar(Ꮡlogging.of(loggingT.ᏑalsoToStderr), "alsologtostderr", false, "log to standard error as well as files (no effect when -logtostderr=true)");
    commandLine.BoolVar(Ꮡlogging.of(loggingT.ᏑlegacyStderrThresholdBehavior), "legacy_stderr_threshold_behavior", true, "If true, stderrthreshold is ignored when logtostderr=true (legacy behavior). If false, stderrthreshold is honored even when logtostderr=true");
    commandLine.Var(new LevelжValue(Ꮡlogging.of(loggingT.Ꮡverbosity)), "v", "number for the log level verbosity");
    commandLine.BoolVar(Ꮡlogging.of(loggingT.ᏑaddDirHeader), "add_dir_header", false, "If true, adds the file directory to the header of the log messages");
    commandLine.BoolVar(Ꮡlogging.of(loggingT.ᏑskipHeaders), "skip_headers", false, "If true, avoid header prefixes in the log messages");
    commandLine.BoolVar(Ꮡlogging.of(loggingT.ᏑoneOutput), "one_output", false, "If true, only write logs to their native severity level (vs also writing to each lower severity level; no effect when -logtostderr=true)");
    commandLine.BoolVar(Ꮡlogging.of(loggingT.ᏑskipLogHeaders), "skip_log_headers", false, "If true, avoid headers when opening log files (no effect when -logtostderr=true)");
    commandLine.Var(new severityValueжValue(Ꮡlogging.of(loggingT.ᏑstderrThreshold)), "stderrthreshold", "logs at or above this threshold go to stderr when writing to files and stderr (no effect when -logtostderr=true or -alsologtostderr=true unless -legacy_stderr_threshold_behavior=false)");
    commandLine.Var(new severityValueжValue(Ꮡlogging.of(loggingT.Ꮡalsologtostderrthreshold)), "alsologtostderrthreshold", "logs at or above this threshold go to stderr when -alsologtostderr=true (no effect when -logtostderr=true)");
    commandLine.Var(new moduleSpecжValue(Ꮡlogging.of(loggingT.Ꮡvmodule)), "vmodule", "comma-separated list of pattern=N settings for file-filtered logging");
    commandLine.Var(new traceLocationжValue(Ꮡlogging.of(loggingT.ᏑtraceLocation)), "log_backtrace_at", "when logging hits line file:N, emit a stack trace");

    logging.settings.contextualLoggingEnabled = true;
    logging.flushD = newFlushDaemon(Ꮡlogging.lockAndFlushAll, default);
}

public static void InitFlags(ж<flag.FlagSet> Ꮡflagset) {
    ref var flagset = ref Ꮡflagset.DerefOrNull();

    if (Ꮡflagset == nil) {
        Ꮡflagset = flag.CommandLine; flagset = ref Ꮡflagset.DerefOrNull();
    }

    commandLine.VisitAll([GoFunc("InitFlags.func1")] (ж<flag.Flag> f) => {
        Ꮡflagset.Var((~f).Value, f.Name, f.Usage);
    });
}

public static void Flush() {
    Ꮡlogging.lockAndFlushAll();
}

partial struct settings {
    internal bool contextualLoggingEnabled;
    internal ж<logWriter> logger;
    internal loggerOptions loggerOptions;
    internal bool toStderr;
    internal bool alsoToStderr;
    internal bool legacyStderrThresholdBehavior;
    internal severityValue stderrThreshold;
    internal severityValue alsologtostderrthreshold;
    internal array<io.Writer> @file = new(severity.NumSeverity);
    internal time.Duration flushInterval;
    internal int32 filterLength;
    internal traceLocation traceLocation;
    internal moduleSpec vmodule;
    internal Level verbosity;
    internal @string logDir;
    internal @string logFile;
    internal uint64 logFileMaxSizeMB;
    internal bool skipHeaders;
    internal bool skipLogHeaders;
    internal bool addDirHeader;
    internal bool oneOutput;
    internal LogFilter filter;
}

internal static settings deepCopy⁔(/*this*/ settings s) {
    s = s.ΔClone();

    var filter = new slice<modulePat>(len(s.vmodule.filter));
    copy(filter, s.vmodule.filter);
    s.vmodule.filter = filter;

    if (s.logger != nil) {
        ref var logger = ref heap<logWriter>(s.logger.Value, out var Ꮡlogger);
        s.logger = Ꮡlogger;
    }

    return s.ΔClone();
}

partial struct loggingT {
    /*embed*/ internal settings settings;
    internal ж<flushDaemon> flushD;
    internal sync.Mutex mu;
    internal array<uintptr> pcs = new(1);
    internal map<uintptr, Level> vmap;
}

internal static void setVState⁔(/*this*/ ж<loggingT> Ꮡl, Level verbosity, slice<modulePat> filter, bool setFilter) {
    ref var l = ref Ꮡl.DerefOrNull();

    Ꮡl.of(loggingT.Ꮡverbosity).set(0);
    atomic.StoreInt32(Ꮡl.of(loggingT.ᏑfilterLength), 0);

    if (setFilter) {
        l.vmodule.filter = filter;
        l.vmap = new map<uintptr, Level>();
    }

    atomic.StoreInt32(Ꮡl.of(loggingT.ᏑfilterLength), (int32)len(filter));
    Ꮡl.of(loggingT.Ꮡverbosity).set(verbosity);
}

internal static Func<time.Time> timeNow = time.Now;

public static State CaptureState() { GoFrame ᒐ = default; try {
    Ꮡlogging.Ꮡmu.Lock();
    defer(Ꮡlogging.Ꮡmu.Unlock, ref ᒐ);
    return new stateжState(Ꮡ(new state(
        settings: logging.settings.deepCopy(),
        flushDRunning: logging.flushD.isRunning(),
        maxSize: MaxSize
    )));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

partial interface State {
    void Restore();
}

partial struct state {
    /*embed*/ internal settings settings;
    internal bool flushDRunning;
    internal uint64 maxSize;
}

internal static void Restore⁔(/*this*/ ж<state> Ꮡs) { GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();

    if (s.flushDRunning && !logging.flushD.isRunning()) {
        var interval = s.flushInterval;
        if (interval == 0) {
            interval = flushInterval;
        }
        logging.flushD.run(interval);
    } else if (!s.flushDRunning && logging.flushD.isRunning()) {
        logging.flushD.stop();
    }

    Ꮡlogging.Ꮡmu.Lock();
    defer(Ꮡlogging.Ꮡmu.Unlock, ref ᒐ);

    logging.settings.AssignFrom(s.settings);
    Ꮡlogging.setVState(s.verbosity, s.vmodule.filter, true);
    MaxSize = s.maxSize;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial (ж<buffer.Buffer>, @string, nint) header⁔(/*this*/ ref loggingT l, severity.Severity s, nint depth) {
    var (_, @file, line, ok) = runtime.Caller(3 + depth);
    if (!ok) {
        @file = "???";
        line = 1;
    } else {
        nint slash = strings.LastIndex(@file, "/"); if (slash >= 0) {
            @string path = @file;
            @file = path.slice(slash + 1);
            if (l.addDirHeader) {
                nint dirsep = strings.LastIndex(path.slice(0, slash), "/"); if (dirsep >= 0) {
                    @file = path.slice(dirsep + 1);
                }
            }
        }
    }
    return (l.formatHeader(s, @file, line, timeNow()), @file, line);
}

internal static ж<buffer.Buffer> formatHeader⁔(/*this*/ ref loggingT l, severity.Severity s, @string @file, nint line, time.Time now) {
    var buf = buffer.GetBuffer();
    if (l.skipHeaders) {
        return buf;
    }
    buf.FormatHeader(s, @file, line, now);
    return buf;
}

internal static partial void println⁔(/*this*/ ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> logger, LogFilter filter, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡl.printlnDepth(s, logger, filter, 1, args.ꓸꓸꓸ);
}

internal static partial void printlnDepth⁔(/*this*/ ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> Ꮡlogger, LogFilter filter, nint depth, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp.slice();
    ref var l = ref Ꮡl.DerefOrNull();
    ref var logger = ref Ꮡlogger.DerefOrNull();

    if (false) {
        _ = fmt.Sprintln(args.ꓸꓸꓸ);
    }

    var (buf, @file, line) = l.header(s, depth);
    if (Ꮡlogger != nil && logger.writeKlogBuffer == nil) {
        buffer.PutBuffer(buf);
        buf = buffer.GetBuffer();
    }
    if (filter != nil) {
        args = filter.Filter(args);
    }
    fmt.Fprintln(new buffer_BufferжWriter(buf), args.ꓸꓸꓸ);
    Ꮡl.output(s, Ꮡlogger, buf, depth, @file, line, false);
}

internal static partial void print⁔(/*this*/ ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> logger, LogFilter filter, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡl.printDepth(s, logger, filter, 1, args.ꓸꓸꓸ);
}

internal static partial void printDepth⁔(/*this*/ ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> logger, LogFilter filter, nint depth, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp.slice();
    ref var l = ref Ꮡl.DerefOrNull();

    if (false) {
        _ = fmt.Sprint(args.ꓸꓸꓸ);
    }

    var (buf, @file, line) = l.header(s, depth);
    Ꮡl.printWithInfos(buf, @file, line, s, logger, filter, depth + 1, args.ꓸꓸꓸ);
}

internal static partial void printWithInfos⁔(/*this*/ ж<loggingT> Ꮡl, ж<buffer.Buffer> Ꮡbuf, @string @file, nint line, severity.Severity s, ж<logWriter> Ꮡlogger, LogFilter filter, nint depth, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp.slice();
    ref var buf = ref Ꮡbuf.DerefOrNull();
    ref var logger = ref Ꮡlogger.DerefOrNull();

    if (Ꮡlogger != nil && logger.writeKlogBuffer == nil) {
        buffer.PutBuffer(Ꮡbuf);
        Ꮡbuf = buffer.GetBuffer(); buf = ref Ꮡbuf.DerefOrNull();
    }
    if (filter != nil) {
        args = filter.Filter(args);
    }
    fmt.Fprint(new buffer_BufferжWriter(Ꮡbuf), args.ꓸꓸꓸ);
    if (Ꮡbuf.of(buffer.Buffer.ᏑΔBuffer).Len() == 0 || Ꮡbuf.of(buffer.Buffer.ᏑΔBuffer).Bytes()[Ꮡbuf.of(buffer.Buffer.ᏑΔBuffer).Len() - 1] != '\n') {
        Ꮡbuf.of(buffer.Buffer.ᏑΔBuffer).WriteByte((byte)'\n');
    }
    Ꮡl.output(s, Ꮡlogger, Ꮡbuf, depth, @file, line, false);
}

internal static partial void printf⁔(/*this*/ ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> logger, LogFilter filter, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡl.printfDepth(s, logger, filter, 1, format, args.ꓸꓸꓸ);
}

internal static partial void printfDepth⁔(/*this*/ ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> Ꮡlogger, LogFilter filter, nint depth, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp.slice();
    ref var l = ref Ꮡl.DerefOrNull();
    ref var logger = ref Ꮡlogger.DerefOrNull();

    if (false) {
        _ = fmt.Sprintf(format, args.ꓸꓸꓸ);
    }

    var (buf, @file, line) = l.header(s, depth);
    if (Ꮡlogger != nil && logger.writeKlogBuffer == nil) {
        buffer.PutBuffer(buf);
        buf = buffer.GetBuffer();
    }
    if (filter != nil) {
        (format, args) = filter.FilterF(format, args);
    }
    fmt.Fprintf(new buffer_BufferжWriter(buf), format, args.ꓸꓸꓸ);
    if (buf.of(buffer.Buffer.ᏑΔBuffer).Bytes()[buf.of(buffer.Buffer.ᏑΔBuffer).Len() - 1] != '\n') {
        buf.of(buffer.Buffer.ᏑΔBuffer).WriteByte((byte)'\n');
    }
    Ꮡl.output(s, Ꮡlogger, buf, depth, @file, line, false);
}

internal static partial void printWithFileLine⁔(/*this*/ ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> Ꮡlogger, LogFilter filter, @string @file, nint line, bool alsoToStderr, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp.slice();
    ref var l = ref Ꮡl.DerefOrNull();
    ref var logger = ref Ꮡlogger.DerefOrNull();

    var buf = l.formatHeader(s, @file, line, timeNow());
    if (Ꮡlogger != nil && logger.writeKlogBuffer == nil) {
        buffer.PutBuffer(buf);
        buf = buffer.GetBuffer();
    }
    if (filter != nil) {
        args = filter.Filter(args);
    }
    fmt.Fprint(new buffer_BufferжWriter(buf), args.ꓸꓸꓸ);
    if (buf.of(buffer.Buffer.ᏑΔBuffer).Bytes()[buf.of(buffer.Buffer.ᏑΔBuffer).Len() - 1] != '\n') {
        buf.of(buffer.Buffer.ᏑΔBuffer).WriteByte((byte)'\n');
    }
    Ꮡl.output(s, Ꮡlogger, buf, 2, @file, line, alsoToStderr);
}

internal static partial void errorS⁔(/*this*/ ж<loggingT> Ꮡl, error err, ж<logWriter> Ꮡlogger, LogFilter filter, nint depth, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp.slice();
    ref var logger = ref Ꮡlogger.DerefOrNull();

    if (filter != nil) {
        (msg, keysAndValues) = filter.FilterS(msg, keysAndValues);
    }
    if (Ꮡlogger != nil) {
        logger.Logger.WithCallDepth(depth + 2).Error(err, msg, keysAndValues.ꓸꓸꓸ);
        return;
    }
    Ꮡl.printS(err, severity.ErrorLog, depth + 1, msg, keysAndValues.ꓸꓸꓸ);
}

internal static partial void infoS⁔(/*this*/ ж<loggingT> Ꮡl, ж<logWriter> Ꮡlogger, LogFilter filter, nint depth, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp.slice();
    ref var logger = ref Ꮡlogger.DerefOrNull();

    if (filter != nil) {
        (msg, keysAndValues) = filter.FilterS(msg, keysAndValues);
    }
    if (Ꮡlogger != nil) {
        logger.Logger.WithCallDepth(depth + 2).Info(msg, keysAndValues.ꓸꓸꓸ);
        return;
    }
    Ꮡl.printS(default, severity.InfoLog, depth + 1, msg, keysAndValues.ꓸꓸꓸ);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object errˢ = (@string)"err"u8;

internal static partial void printS⁔(/*this*/ ж<loggingT> Ꮡl, error err, severity.Severity s, nint depth, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp.slice();

    var qMsg = new slice<byte>(0, 1024);
    qMsg = strconv.AppendQuote(qMsg, msg);

    var b = buffer.GetBuffer();
    b.of(buffer.Buffer.ᏑΔBuffer).Write(qMsg);

    slice<any> errKV = default;
    if (err != nil) {
        errKV = [errˢ, err];
    }
    serialize.FormatKVs(b.ᏑΔBuffer, errKV, keysAndValues);
    Ꮡl.printDepth(s, nil, default, depth + 1, b.ᏑΔBuffer);
    buffer.PutBuffer(b);
}

public static void SetOutput(io.Writer w) { GoFrame ᒐ = default; try {
    Ꮡlogging.Ꮡmu.Lock();
    defer(Ꮡlogging.Ꮡmu.Unlock, ref ᒐ);
    for (var s = severity.FatalLog; s >= severity.InfoLog; s--) {
        logging.@file[s] = w;
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static void SetOutputBySeverity(@string name, io.Writer w) { GoFrame ᒐ = default; try {
    Ꮡlogging.Ꮡmu.Lock();
    defer(Ꮡlogging.Ꮡmu.Unlock, ref ᒐ);
    var (sev, ok) = severity.ByName(name);
    if (!ok) {
        throw panic(fmt.Sprintf("SetOutputBySeverity(%q): unrecognized severity name"u8, name));
    }
    logging.@file[sev] = w;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static void LogToStderr(bool stderr) { GoFrame ᒐ = default; try {
    Ꮡlogging.Ꮡmu.Lock();
    defer(Ꮡlogging.Ꮡmu.Unlock, ref ᒐ);

    logging.toStderr = stderr;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial void output⁔(/*this*/ ж<loggingT> Ꮡl, severity.Severity s, ж<logWriter> Ꮡlogger, ж<buffer.Buffer> buf, nint depth, @string @file, nint line, bool alsoToStderr) { GoFrame ᒐ = default; try {
    ref var l = ref Ꮡl.DerefOrNull();
    ref var logger = ref Ꮡlogger.DerefOrNull();

    bool isLocked = true;
    l.mu.Lock();
    defer([GoFunc("(*loggingT).output.func1")] () => {
        if (isLocked) {
            Ꮡl.Value.mu.Unlock();
        }
    }, ref ᒐ);

    if (l.traceLocation.isSet()) {
        if (l.traceLocation.match(@file, line)) {
            var evalᴛ1 = dbg.Stacks(false);
            buf.of(buffer.Buffer.ᏑΔBuffer).Write(evalᴛ1);
        }
    }
    var data = buf.of(buffer.Buffer.ᏑΔBuffer).Bytes();
    if (Ꮡlogger != nil) {
        if (logger.writeKlogBuffer != nil) {
            logger.writeKlogBuffer(data);
        } else {
            if (len(data) > 0 && data[len(data) - 1] == '\n') {
                data = data.slice(0, len(data) - 1);
            }
            if (s == severity.ErrorLog) {
                logger.Logger.WithCallDepth(depth + 3).Error(default, (@string)data);
            } else {
                logger.Logger.WithCallDepth(depth + 3).Info((@string)data);
            }
        }
    } else if (l.toStderr) {
        if (l.legacyStderrThresholdBehavior) {
            os.Stderr.Write(data);
        } else {
            if (s >= Ꮡl.of(loggingT.ᏑstderrThreshold).get()) {
                os.Stderr.Write(data);
            }
        }
    } else {
        if (alsoToStderr || (l.alsoToStderr && s >= Ꮡl.of(loggingT.Ꮡalsologtostderrthreshold).get()) || (!l.alsoToStderr && s >= Ꮡl.of(loggingT.ᏑstderrThreshold).get())) {
            os.Stderr.Write(data);
        }

        if (logging.logFile != ""u8) {
            if (l.@file[severity.InfoLog] == nil) {
                var err = Ꮡl.createFiles(severity.InfoLog); if (err != nil) {
                    os.Stderr.Write(data);
                    l.exit(err);
                }
            }
            (_, _) = l.@file[severity.InfoLog].Write(data);
        } else {
            if (l.@file[s] == nil) {
                var err = Ꮡl.createFiles(s); if (err != nil) {
                    os.Stderr.Write(data);
                    l.exit(err);
                }
            }

            if (l.oneOutput) {
                (_, _) = l.@file[s].Write(data);
            } else {
                var matchᴛ1 = false;
                if (s == severity.FatalLog) { matchᴛ1 = true;
                    (_, _) = l.@file[severity.FatalLog].Write(data);
                    fallthrough = true;
                }
                if (fallthrough || !matchᴛ1 && s == severity.ErrorLog) { matchᴛ1 = true;
                    (_, _) = l.@file[severity.ErrorLog].Write(data);
                    fallthrough = true;
                }
                if (fallthrough || !matchᴛ1 && s == severity.WarningLog) {
                    (_, _) = l.@file[severity.WarningLog].Write(data);
                    fallthrough = true;
                }
                if (fallthrough || !matchᴛ1 && s == severity.InfoLog) { matchᴛ1 = true;
                    (_, _) = l.@file[severity.InfoLog].Write(data);
                }

            }
        }
    }
    if (s == severity.FatalLog) {
        if (atomic.LoadUint32(ᏑfatalNoStacks) > 0) {
            l.mu.Unlock();
            isLocked = false;
            timeoutFlush(ExitFlushTimeout);
            OsExit(1);
        }
        if (!l.toStderr) {
            var evalᴛ2 = dbg.Stacks(false);
            os.Stderr.Write(evalᴛ2);
        }

        var trace = dbg.Stacks(true);
        logExitFunc = [GoFunc("(*loggingT).output.func2")] (error _Δp0) => {
        };
        for (var log = severity.FatalLog; log >= severity.InfoLog; log--) {
            var f = l.@file[log]; if (f != nil) {
                (_, _) = f.Write(trace);
            }
        }
        l.mu.Unlock();
        isLocked = false;
        timeoutFlush(ExitFlushTimeout);
        OsExit(255);
    }
    buffer.PutBuffer(buf);

    var stats = severityStats[s]; if (stats != nil) {
        atomic.AddInt64(stats.Ꮡlines, 1);
        atomic.AddInt64(stats.Ꮡbytes, (int64)len(data));
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static Action<error> logExitFunc;

internal static partial void exit⁔(/*this*/ ref loggingT l, error err) {
    fmt.Fprintf(new os.FileжWriter(os.Stderr), "log: exiting because of error: %s\n"u8, err);
    if (logExitFunc != nil) {
        logExitFunc(err);
        return;
    }
    var needToSync = l.flushAll();
    l.syncAll(needToSync);
    OsExit(2);
}

partial struct syncBuffer {
    internal ж<loggingT> logger;
    /*embed*/ public ж<bufio_package.Writer> Writer;
    internal ж<os.File> @file;
    internal severity.Severity sev;
    internal uint64 nbytes;
    internal uint64 maxbytes;
}

public static uint64 CalculateMaxSize() {
    if (logging.logFile != ""u8) {
        if (logging.logFileMaxSizeMB == 0) {
            return math.MaxUint64;
        }
        return logging.logFileMaxSizeMB * 1024 * 1024;
    }
    return MaxSize;
}

internal static (nint n, error err) Write⁔(/*this*/ ref syncBuffer sb, slice<byte> p) {
    nint n = default;
    error err = default;

    if (sb.nbytes + (uint64)len(p) >= sb.maxbytes) {
        var errΔ1 = sb.rotateFile(time.Now(), false); if (errΔ1 != nil) {
            sb.logger.exit(errΔ1);
        }
    }
    (n, err) = sb.Writer.Write(p);
    sb.nbytes += (uint64)n;
    if (err != nil) {
        sb.logger.exit(err);
    }
    return (n, err);
}

internal static partial error rotateFile⁔(/*this*/ ref syncBuffer sb, time.Time now, bool startup) {
    if (sb.@file != nil) {
        sb.Writer.Flush();
        sb.@file.Close();
    }
    error err = default;
    (sb.@file, _, err) = create(severity.Name[sb.sev], now, startup);
    if (err != nil) {
        return err;
    }
    if (startup) {
        var (fileInfo, errΔ1) = sb.@file.Stat();
        if (errΔ1 != nil) {
            return fmt.Errorf("file stat could not get fileinfo: %v"u8, errΔ1);
        }
        sb.nbytes = (uint64)fileInfo.Size();
    } else {
        sb.nbytes = 0;
    }
    sb.Writer = bufio.NewWriterSize(new os.FileжWriter(sb.@file), bufferSize);

    if (sb.logger.skipLogHeaders) {
        return default;
    }

    ref var buf = ref heap(new bytes.Buffer(), out var Ꮡbuf);
    fmt.Fprintf(new bytes_BufferжWriter(Ꮡbuf), "Log file created at: %s\n"u8, now.Format("2006/01/02 15:04:05"));
    fmt.Fprintf(new bytes_BufferжWriter(Ꮡbuf), "Running on machine: %s\n"u8, host);
    fmt.Fprintf(new bytes_BufferжWriter(Ꮡbuf), "Binary: Built with %s %s for %s/%s\n"u8, runtime.Compiler, runtime.Version(), runtime.GOOS, runtime.GOARCH);
    fmt.Fprintf(new bytes_BufferжWriter(Ꮡbuf), "Log line format: [IWEF]mmdd hh:mm:ss.uuuuuu threadid file:line] msg\n"u8);
    var evalᴛ1 = buf.Bytes();
    (var n, err) = sb.@file.Write(evalᴛ1);
    sb.nbytes += (uint64)n;
    return err;
}

internal static UntypedInt bufferSize => /* 256 * 1024 */ 262144;

internal static error createFiles⁔(/*this*/ ж<loggingT> Ꮡl, severity.Severity sev) {
    ref var l = ref Ꮡl.DerefOrNull();

    var interval = l.flushInterval;
    if (interval == 0) {
        interval = flushInterval;
    }
    l.flushD.run(interval);
    var now = time.Now();
    {
        ref var s = ref heap<severity.Severity>(out var Ꮡs);
        for (s = sev; s >= severity.InfoLog && l.@file[s] == nil; s--) {
            var sb = Ꮡ(new syncBuffer(
                logger: Ꮡl,
                sev: s,
                maxbytes: CalculateMaxSize()
            ));
            var err = sb.rotateFile(now, true); if (err != nil) {
                return err;
            }
            l.@file[s] = new syncBufferжWriter(sb);
        }
    }
    return default;
}

internal static time.Duration flushInterval => /* 5 * time.Second */ 5000000000;

partial struct flushDaemon {
    internal sync.Mutex mu;
    internal clock.Clock clock;
    internal Action flush;
    internal channel<EmptyStruct> stopC;
    internal channel<EmptyStruct> stopDone;
}

internal static ж<flushDaemon> newFlushDaemon(Action flush, clock.Clock tickClock) {
    if (tickClock == nil) {
        tickClock = new clock_RealClockᴠClock(new clock.RealClock());
    }
    return Ꮡ(new flushDaemon(
        flush: flush,
        clock: tickClock
    ));
}

internal static partial void run⁔(/*this*/ ж<flushDaemon> Ꮡf, time.Duration interval) { GoFrame ᒐ = default; try {
    ref var f = ref Ꮡf.DerefOrNull();

    f.mu.Lock();
    defer(Ꮡf.Ꮡmu.Unlock, ref ᒐ);

    if (f.stopC != nil) {
        return;
    }

    f.stopC = new channel<EmptyStruct>(1);
    f.stopDone = new channel<EmptyStruct>(1);

    var ticker = f.clock.NewTicker(interval);
    var tickerʗ1 = ticker;
    goǃ([GoFunc("(*flushDaemon).run.func1")] () => { GoFrame ᒐ = default; try {
        defer(tickerʗ1.Stop, ref ᒐ);
        defer([GoFunc("(*flushDaemon).run.func1.1")] () => {
            Ꮡf.Value.stopDone.ᐸꟷ(new EmptyStruct());
        }, ref ᒐ);
        for (;;) {
            var selᴛ3 = tickerʗ1.C();
            var selᴛ4 = Ꮡf.Value.stopC;
            switch (select(ᐸꟷ(selᴛ3, ꓸꓸꓸ), ᐸꟷ(selᴛ4, ꓸꓸꓸ))) {
            case 0 when selᴛ3.ꟷᐳ(out _): {
                Ꮡf.Value.flush();
                break;
            }
            case 1 when selᴛ4.ꟷᐳ(out _): {
                Ꮡf.Value.flush();
                return;
            }}
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void stop⁔(/*this*/ ж<flushDaemon> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    f.mu.Lock();
    /* defer f.mu.Unlock() */ ᒐd1 = true;

    if (f.stopC == nil) {
        return;
    }

    f.stopC.ᐸꟷ(new EmptyStruct());
    ᐸꟷ(f.stopDone);

    f.stopC = default;
    f.stopDone = default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static bool isRunning⁔(/*this*/ ж<flushDaemon> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    f.mu.Lock();
    /* defer f.mu.Unlock() */ ᒐd1 = true;
    return f.stopC != nil;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

public static void StopFlushDaemon() {
    logging.flushD.stop();
}

public static void StartFlushDaemon(time.Duration interval) {
    StopFlushDaemon();
    logging.flushD.run(interval);
}

internal static void lockAndFlushAll⁔(/*this*/ ж<loggingT> Ꮡl) {
    ref var l = ref Ꮡl.DerefOrNull();

    l.mu.Lock();
    var needToSync = l.flushAll();
    l.mu.Unlock();
    l.syncAll(needToSync);
}

internal static fileArray flushAll⁔(/*this*/ ref loggingT l) {
    fileArray needToSync = new();

    for (var s = severity.FatalLog; s >= severity.InfoLog; s--) {
        var @file = l.@file[s];
        var (sb, ok) = @file._<ж<syncBuffer>>(ᐧ); if (ok && sb.@file != nil) {
            _ = sb.Value.Writer.Flush();
            needToSync.files[needToSync.num] = sb.@file;
            needToSync.num++;
        }
    }
    if (logging.loggerOptions.flush != nil) {
        logging.loggerOptions.flush();
    }
    return needToSync.ΔClone();
}

partial struct fileArray {
    internal nint num;
    internal array<ж<os.File>> files = new(severity.NumSeverity);
}

internal static void syncAll⁔(/*this*/ ref loggingT l, fileArray needToSync) {
    needToSync = needToSync.ΔClone();

    for (nint i = 0; i < needToSync.num; i++) {
        _ = needToSync.files[i].Sync();
    }
}

public static void CopyStandardLogTo(@string name) {
    var (sev, ok) = severity.ByName(name);
    if (!ok) {
        throw panic(fmt.Sprintf("log.CopyStandardLogTo(%q): unrecognized severity name"u8, name));
    }
    stdLog.SetFlags(stdLog.Lshortfile);
    stdLog.SetOutput((logBridge)(int32)sev);
}

public static ж<stdLog.Logger> NewStandardLogger(@string name) {
    var (sev, ok) = severity.ByName(name);
    if (!ok) {
        throw panic(fmt.Sprintf("klog.NewStandardLogger(%q): unknown severity"u8, name));
    }
    return stdLog.New((logBridge)(int32)sev, "", stdLog.Lshortfile);
}

partial struct logBridge /*num:int32*/;

internal static partial (nint n, error err) Write⁔(/*this*/ logBridge lb, slice<byte> b) {
    error err = default;

    @string @file = "???";
    nint line = 1;
    @string text = default;
    var parts = bytes.SplitN(b, [(byte)':'], 3); if (len(parts) != 3 || len(parts[0]) < 1 || len(parts[2]) < 1) {
        text = fmt.Sprintf("bad log format: %s"u8, b);
    } else {
        @file = (@string)parts[0];
        text = (@string)(parts[2][1..]);
        (line, err) = strconv.Atoi((@string)parts[1]);
        if (err != nil) {
            text = fmt.Sprintf("bad line number: %s"u8, b);
            line = 1;
        }
    }
    Ꮡlogging.printWithFileLine((severity.Severity)(int32)lb, logging.logger, logging.filter, @file, line, true, text);
    return (len(b), default);
}

internal static Level setV⁔(/*this*/ ref loggingT l, uintptr pc) {
    var fn = runtime.FuncForPC(pc);
    var (@file, _) = fn.FileLine(pc);
    @file = strings.TrimSuffix(@file, ".go");
    nint slash = strings.LastIndex(@file, "/"); if (slash >= 0) {
        @file = @file.slice(slash + 1);
    }
    foreach (var (_, vᴛ1) in range(l.vmodule.filter)) {
        var filter = vᴛ1;

        if (filter.match(@file)) {
            l.vmap[pc] = filter.level;
            return filter.level;
        }
    }
    l.vmap[pc] = 0;
    return 0;
}

partial struct Verbose {
    internal bool enabled;
    internal ж<logWriter> logger;
}

internal static Verbose newVerbose(Level level, bool b) {
    if (logging.logger == nil) {
        return new Verbose(b, nil);
    }
    ref var v = ref heap<github.com.go_logr.logr_package.Logger>(logging.logger.Value.Logger.V((nint)level), out var Ꮡv);
    return new Verbose(b, Ꮡ(new logWriter(Logger: v, writeKlogBuffer: logging.loggerOptions.writeKlogBuffer)));
}

public static partial Verbose V(Level level) {
    return VDepth(1, level);
}

public static partial Verbose VDepth(nint depth, Level level) { GoFrame ᒐ = default; try {
    if (Ꮡlogging.of(loggingT.Ꮡverbosity).get() >= level) {
        return newVerbose(level, true);
    }

    if (atomic.LoadInt32(Ꮡlogging.of(loggingT.ᏑfilterLength)) > 0) {
        Ꮡlogging.Ꮡmu.Lock();
        defer(Ꮡlogging.Ꮡmu.Unlock, ref ᒐ);
        if (runtime.Callers(2 + depth, logging.pcs[..]) == 0) {
            return newVerbose(level, false);
        }
        var pc = logging.pcs[0] - 1;
        var (v, ok) = logging.vmap[pc, ꟷ];
        if (!ok) {
            v = logging.setV(pc);
        }
        return newVerbose(level, v >= level);
    }
    return newVerbose(level, false);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static bool Enabled⁔(/*this*/ Verbose v) {
    return v.enabled;
}

internal static partial void Info⁔(/*this*/ Verbose v, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    if (v.enabled) {
        Ꮡlogging.print(severity.InfoLog, v.logger, logging.filter, args.ꓸꓸꓸ);
    }
}

internal static partial void InfoDepth⁔(/*this*/ Verbose v, nint depth, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    if (v.enabled) {
        Ꮡlogging.printDepth(severity.InfoLog, v.logger, logging.filter, depth, args.ꓸꓸꓸ);
    }
}

internal static partial void Infoln⁔(/*this*/ Verbose v, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    if (v.enabled) {
        Ꮡlogging.println(severity.InfoLog, v.logger, logging.filter, args.ꓸꓸꓸ);
    }
}

internal static partial void InfolnDepth⁔(/*this*/ Verbose v, nint depth, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    if (v.enabled) {
        Ꮡlogging.printlnDepth(severity.InfoLog, v.logger, logging.filter, depth, args.ꓸꓸꓸ);
    }
}

internal static partial void Infof⁔(/*this*/ Verbose v, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    if (v.enabled) {
        Ꮡlogging.printf(severity.InfoLog, v.logger, logging.filter, format, args.ꓸꓸꓸ);
    }
}

internal static partial void InfofDepth⁔(/*this*/ Verbose v, nint depth, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    if (v.enabled) {
        Ꮡlogging.printfDepth(severity.InfoLog, v.logger, logging.filter, depth, format, args.ꓸꓸꓸ);
    }
}

internal static partial void InfoS⁔(/*this*/ Verbose v, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp;

    if (v.enabled) {
        Ꮡlogging.infoS(v.logger, logging.filter, 0, msg, keysAndValues.ꓸꓸꓸ);
    }
}

public static partial void InfoSDepth(nint depth, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp;

    Ꮡlogging.infoS(logging.logger, logging.filter, depth, msg, keysAndValues.ꓸꓸꓸ);
}

internal static partial void InfoSDepth⁔(/*this*/ Verbose v, nint depth, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp;

    if (v.enabled) {
        Ꮡlogging.infoS(v.logger, logging.filter, depth, msg, keysAndValues.ꓸꓸꓸ);
    }
}

internal static partial void Error⁔(/*this*/ Verbose v, error err, @string msg, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    if (v.enabled) {
        Ꮡlogging.errorS(err, v.logger, logging.filter, 0, msg, args.ꓸꓸꓸ);
    }
}

internal static partial void ErrorS⁔(/*this*/ Verbose v, error err, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp;

    if (v.enabled) {
        Ꮡlogging.errorS(err, v.logger, logging.filter, 0, msg, keysAndValues.ꓸꓸꓸ);
    }
}

public static partial void Info(params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.print(severity.InfoLog, logging.logger, logging.filter, args.ꓸꓸꓸ);
}

public static partial void InfoDepth(nint depth, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printDepth(severity.InfoLog, logging.logger, logging.filter, depth, args.ꓸꓸꓸ);
}

public static partial void Infoln(params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.println(severity.InfoLog, logging.logger, logging.filter, args.ꓸꓸꓸ);
}

public static partial void InfolnDepth(nint depth, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printlnDepth(severity.InfoLog, logging.logger, logging.filter, depth, args.ꓸꓸꓸ);
}

public static partial void Infof(@string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printf(severity.InfoLog, logging.logger, logging.filter, format, args.ꓸꓸꓸ);
}

public static partial void InfofDepth(nint depth, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printfDepth(severity.InfoLog, logging.logger, logging.filter, depth, format, args.ꓸꓸꓸ);
}

public static partial void InfoS(@string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp;

    Ꮡlogging.infoS(logging.logger, logging.filter, 0, msg, keysAndValues.ꓸꓸꓸ);
}

public static partial void Warning(params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.print(severity.WarningLog, logging.logger, logging.filter, args.ꓸꓸꓸ);
}

public static partial void WarningDepth(nint depth, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printDepth(severity.WarningLog, logging.logger, logging.filter, depth, args.ꓸꓸꓸ);
}

public static partial void Warningln(params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.println(severity.WarningLog, logging.logger, logging.filter, args.ꓸꓸꓸ);
}

public static partial void WarninglnDepth(nint depth, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printlnDepth(severity.WarningLog, logging.logger, logging.filter, depth, args.ꓸꓸꓸ);
}

public static partial void Warningf(@string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printf(severity.WarningLog, logging.logger, logging.filter, format, args.ꓸꓸꓸ);
}

public static partial void WarningfDepth(nint depth, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printfDepth(severity.WarningLog, logging.logger, logging.filter, depth, format, args.ꓸꓸꓸ);
}

public static partial void Error(params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.print(severity.ErrorLog, logging.logger, logging.filter, args.ꓸꓸꓸ);
}

public static partial void ErrorDepth(nint depth, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printDepth(severity.ErrorLog, logging.logger, logging.filter, depth, args.ꓸꓸꓸ);
}

public static partial void Errorln(params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.println(severity.ErrorLog, logging.logger, logging.filter, args.ꓸꓸꓸ);
}

public static partial void ErrorlnDepth(nint depth, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printlnDepth(severity.ErrorLog, logging.logger, logging.filter, depth, args.ꓸꓸꓸ);
}

public static partial void Errorf(@string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printf(severity.ErrorLog, logging.logger, logging.filter, format, args.ꓸꓸꓸ);
}

public static partial void ErrorfDepth(nint depth, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printfDepth(severity.ErrorLog, logging.logger, logging.filter, depth, format, args.ꓸꓸꓸ);
}

public static partial void ErrorS(error err, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp;

    Ꮡlogging.errorS(err, logging.logger, logging.filter, 0, msg, keysAndValues.ꓸꓸꓸ);
}

public static partial void ErrorSDepth(nint depth, error err, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp;

    Ꮡlogging.errorS(err, logging.logger, logging.filter, depth, msg, keysAndValues.ꓸꓸꓸ);
}

public static partial void Fatal(params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.print(severity.FatalLog, logging.logger, logging.filter, args.ꓸꓸꓸ);
}

public static partial void FatalDepth(nint depth, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printDepth(severity.FatalLog, logging.logger, logging.filter, depth, args.ꓸꓸꓸ);
}

public static partial void Fatalln(params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.println(severity.FatalLog, logging.logger, logging.filter, args.ꓸꓸꓸ);
}

public static partial void FatallnDepth(nint depth, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printlnDepth(severity.FatalLog, logging.logger, logging.filter, depth, args.ꓸꓸꓸ);
}

public static partial void Fatalf(@string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printf(severity.FatalLog, logging.logger, logging.filter, format, args.ꓸꓸꓸ);
}

public static partial void FatalfDepth(nint depth, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡlogging.printfDepth(severity.FatalLog, logging.logger, logging.filter, depth, format, args.ꓸꓸꓸ);
}

internal static readonly ж<uint32> ᏑfatalNoStacks = new StaticBox<uint32>(default(uint32));
internal static ref uint32 fatalNoStacks => ref ((StaticBox<uint32>)ᏑfatalNoStacks).ValueSlot;

public static partial void Exit(params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    atomic.StoreUint32(ᏑfatalNoStacks, 1);
    Ꮡlogging.print(severity.FatalLog, logging.logger, logging.filter, args.ꓸꓸꓸ);
}

public static partial void ExitDepth(nint depth, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    atomic.StoreUint32(ᏑfatalNoStacks, 1);
    Ꮡlogging.printDepth(severity.FatalLog, logging.logger, logging.filter, depth, args.ꓸꓸꓸ);
}

public static partial void Exitln(params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    atomic.StoreUint32(ᏑfatalNoStacks, 1);
    Ꮡlogging.println(severity.FatalLog, logging.logger, logging.filter, args.ꓸꓸꓸ);
}

public static partial void ExitlnDepth(nint depth, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    atomic.StoreUint32(ᏑfatalNoStacks, 1);
    Ꮡlogging.printlnDepth(severity.FatalLog, logging.logger, logging.filter, depth, args.ꓸꓸꓸ);
}

public static partial void Exitf(@string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    atomic.StoreUint32(ᏑfatalNoStacks, 1);
    Ꮡlogging.printf(severity.FatalLog, logging.logger, logging.filter, format, args.ꓸꓸꓸ);
}

public static partial void ExitfDepth(nint depth, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    atomic.StoreUint32(ᏑfatalNoStacks, 1);
    Ꮡlogging.printfDepth(severity.FatalLog, logging.logger, logging.filter, depth, format, args.ꓸꓸꓸ);
}

partial interface LogFilter {
    slice<any> Filter(slice<any> args);
    (@string, slice<any>) FilterF(@string format, slice<any> args);
    (@string, slice<any>) FilterS(@string msg, slice<any> keysAndValues);
}

public static void SetLogFilter(LogFilter filter) {
    logging.filter = filter;
}

} // end klog_package
