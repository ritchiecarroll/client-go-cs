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

using errors = errors_package;
using fmt = fmt_package;
using os = os_package;
using filepath = path.filepath_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using fs = go.io.fs_package;
using path;

partial class klog_package {

public static readonly ж<uint64> ᏑMaxSize = new StaticBox<uint64>(1024 * 1024 * 1800);
public static ref uint64 MaxSize => ref ((StaticBox<uint64>)ᏑMaxSize).ValueSlot;

internal static slice<@string> logDirs;

internal static void createLogDirs() {
    if (logging.logDir != ""u8) {
        logDirs = append(logDirs, logging.logDir);
    }
    var evalᴛ1 = os.TempDir();
    logDirs = append(logDirs, evalᴛ1);
}

internal static nint pid;
internal static void initᴛpid() { pid = os.Getpid(); }
internal static @string program;
internal static void initᴛprogram() { program = filepath.Base(os.Args[0]); }
internal static @string host = "unknownhost";
internal static @string userName = "unknownuser";
internal static readonly ж<sync.Once> ᏑuserNameOnce = new StaticBox<sync.Once>(default(sync.Once));
internal static ref sync.Once userNameOnce => ref ((StaticBox<sync.Once>)ᏑuserNameOnce).ValueSlot;

internal static void initΔ1() {
    var (h, err) = os.Hostname(); if (err == nil) {
        host = shortHostname(h);
    }
}

internal static @string shortHostname(@string hostname) {
    nint i = strings.Index(hostname, "."); if (i >= 0) {
        return hostname.slice(0, i);
    }
    return hostname;
}

internal static (@string name, @string link) logName(@string tag, time.Time t) {
    @string name = default;

    var evalᴛ1 = getUserName();
    var evalᴛ2 = t.Year();
    var evalᴛ3 = t.Month();
    var evalᴛ4 = t.Day();
    var evalᴛ5 = t.Hour();
    var evalᴛ6 = t.Minute();
    var evalᴛ7 = t.Second();
    name = fmt.Sprintf("%s.%s.%s.log.%s.%04d%02d%02d-%02d%02d%02d.%d"u8,
        program,
        host,
        evalᴛ1,
        tag,
        evalᴛ2,
        evalᴛ3,
        evalᴛ4,
        evalᴛ5,
        evalᴛ6,
        evalᴛ7,
        pid);
    return (name, program + "." + tag);
}

internal static readonly ж<sync.Once> ᏑonceLogDirs = new StaticBox<sync.Once>(default(sync.Once));
internal static ref sync.Once onceLogDirs => ref ((StaticBox<sync.Once>)ᏑonceLogDirs).ValueSlot;

internal static (ж<os.File> f, @string filename, error err) create(@string tag, time.Time t, bool startup) {
    if (logging.logFile != ""u8) {
        var (fΔ1, errΔ1) = openOrCreate(logging.logFile, startup);
        if (errΔ1 == nil) {
            return (fΔ1, logging.logFile, default);
        }
        return (default, "", fmt.Errorf("log: unable to create log: %v"u8, errΔ1));
    }
    ᏑonceLogDirs.Do(createLogDirs);
    if (len(logDirs) == 0) {
        return (default, "", errors.New("log: no log dirs"));
    }
    var (name, link) = logName(tag, t);
    error lastErr = default;
    foreach (var (_, dir) in range(logDirs)) {
        @string fname = filepath.Join(dir, name);
        var (fΔ2, errΔ2) = openOrCreate(fname, startup);
        if (errΔ2 == nil) {
            @string symlink = filepath.Join(dir, link);
            _ = os.Remove(symlink);
            _ = os.Symlink(name, symlink);
            return (fΔ2, fname, default);
        }
        lastErr = errΔ2;
    }
    return (default, "", fmt.Errorf("log: cannot create log: %v"u8, lastErr));
}

internal static (ж<os.File>, error) openOrCreate(@string name, bool startup) {
    if (startup) {
        var (fΔ1, errΔ1) = os.OpenFile(name, (nint)((nint)(nint)(os.O_RDWR | os.O_CREATE) | os.O_APPEND), 438);
        return (fΔ1, errΔ1);
    }
    var (f, err) = os.Create(name);
    return (f, err);
}

} // end klog_package
