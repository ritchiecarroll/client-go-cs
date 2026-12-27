// Copyright 2017 Google LLC. All Rights Reserved.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//    http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

namespace go.github.com.google.gnostic_models;

using fmt = fmt_package;
using ioutil = io.ioutil_package;
using log = log_package;
using http = net.http_package;
using url = net.url_package;
using filepath = path.filepath_package;
using strings = strings_package;
using sync = sync_package;
using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;
using io;
using io = io_package;
using net;
using path;

partial class compiler_package {

internal static bool verboseReader = false;

internal static map<@string, slice<byte>> fileCache;
internal static map<@string, ж<yaml.Node>> infoCache;

internal static bool fileCacheEnable = true;
internal static bool infoCacheEnable = true;

internal static readonly ж<sync.Mutex> ᏑfileCacheMutex = new StaticBox<sync.Mutex>(default(sync.Mutex));
internal static ref sync.Mutex fileCacheMutex => ref ((StaticBox<sync.Mutex>)ᏑfileCacheMutex).ValueSlot;
internal static readonly ж<sync.Mutex> ᏑinfoCacheMutex = new StaticBox<sync.Mutex>(default(sync.Mutex));
internal static ref sync.Mutex infoCacheMutex => ref ((StaticBox<sync.Mutex>)ᏑinfoCacheMutex).ValueSlot;

internal static void initializeFileCache() {
    if (fileCache == nil) {
        fileCache = new map<@string, slice<byte>>(0);
    }
}

internal static void initializeInfoCache() {
    if (infoCache == nil) {
        infoCache = new map<@string, ж<yaml.Node>>(0);
    }
}

public static void EnableFileCache() { GoFrame ᒐ = default; try {
    ᏑfileCacheMutex.Lock();
    defer(ᏑfileCacheMutex.Unlock, ref ᒐ);
    fileCacheEnable = true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static void EnableInfoCache() { GoFrame ᒐ = default; try {
    ᏑinfoCacheMutex.Lock();
    defer(ᏑinfoCacheMutex.Unlock, ref ᒐ);
    infoCacheEnable = true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static void DisableFileCache() { GoFrame ᒐ = default; try {
    ᏑfileCacheMutex.Lock();
    defer(ᏑfileCacheMutex.Unlock, ref ᒐ);
    fileCacheEnable = false;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static void DisableInfoCache() { GoFrame ᒐ = default; try {
    ᏑinfoCacheMutex.Lock();
    defer(ᏑinfoCacheMutex.Unlock, ref ᒐ);
    infoCacheEnable = false;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static void RemoveFromFileCache(@string fileurl) { GoFrame ᒐ = default; try {
    ᏑfileCacheMutex.Lock();
    defer(ᏑfileCacheMutex.Unlock, ref ᒐ);
    if (!fileCacheEnable) {
        return;
    }
    initializeFileCache();
    delete(fileCache, fileurl);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static void RemoveFromInfoCache(@string filename) { GoFrame ᒐ = default; try {
    ᏑinfoCacheMutex.Lock();
    defer(ᏑinfoCacheMutex.Unlock, ref ᒐ);
    if (!infoCacheEnable) {
        return;
    }
    initializeInfoCache();
    delete(infoCache, filename);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static map<@string, ж<yaml.Node>> GetInfoCache() { GoFrame ᒐ = default; try {
    ᏑinfoCacheMutex.Lock();
    defer(ᏑinfoCacheMutex.Unlock, ref ᒐ);
    if (infoCache == nil) {
        initializeInfoCache();
    }
    return infoCache;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static void ClearFileCache() { GoFrame ᒐ = default; try {
    ᏑfileCacheMutex.Lock();
    defer(ᏑfileCacheMutex.Unlock, ref ᒐ);
    fileCache = new map<@string, slice<byte>>(0);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static void ClearInfoCache() { GoFrame ᒐ = default; try {
    ᏑinfoCacheMutex.Lock();
    defer(ᏑinfoCacheMutex.Unlock, ref ᒐ);
    infoCache = new map<@string, ж<yaml.Node>>();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static void ClearCaches() {
    ClearFileCache();
    ClearInfoCache();
}

public static (slice<byte>, error) FetchFile(@string fileurl) { GoFrame ᒐ = default; try {
    ᏑfileCacheMutex.Lock();
    defer(ᏑfileCacheMutex.Unlock, ref ᒐ);
    return fetchFile(fileurl);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (slice<byte>, error) fetchFile(@string fileurl) { GoFrame ᒐ = default; try {
    slice<byte> bytes = default;
    initializeFileCache();
    if (fileCacheEnable) {
        var (bytesΔ1, ok) = fileCache[fileurl, ꟷ];
        if (ok) {
            if (verboseReader) {
                log.Printf("Cache hit %s", fileurl);
            }
            return (bytesΔ1, default);
        }
        if (verboseReader) {
            log.Printf("Fetching %s", fileurl);
        }
    }
    var (response, err) = http.Get(fileurl);
    if (err != nil) {
        return (default, err);
    }
    deferᶠ(response.Body.Close, ref ᒐ);
    if (response.StatusCode != 200) {
        return (default, fmt.Errorf("Error downloading %s: %s"u8, fileurl, response.Status));
    }
    (bytes, err) = ioutil.ReadAll(response.Body);
    if (fileCacheEnable && err == nil) {
        fileCache[fileurl] = bytes;
    }
    return (bytes, err);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static (slice<byte>, error) ReadBytesForFile(@string filename) { GoFrame ᒐ = default; try {
    ᏑfileCacheMutex.Lock();
    defer(ᏑfileCacheMutex.Unlock, ref ᒐ);
    return readBytesForFile(filename);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (slice<byte>, error) readBytesForFile(@string filename) {
    var (fileurl, _) = url.Parse(filename);
    if (fileurl.Scheme != ""u8) {
        var (bytesΔ1, errΔ1) = fetchFile(filename);
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        return (bytesΔ1, default);
    }
    var (bytes, err) = ioutil.ReadFile(filename);
    if (err != nil) {
        return (default, err);
    }
    return (bytes, default);
}

public static (ж<yaml.Node>, error) ReadInfoFromBytes(@string filename, slice<byte> bytes) { GoFrame ᒐ = default; try {
    ᏑinfoCacheMutex.Lock();
    defer(ᏑinfoCacheMutex.Unlock, ref ᒐ);
    return readInfoFromBytes(filename, bytes);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (ж<yaml.Node>, error) readInfoFromBytes(@string filename, slice<byte> bytes) {
    initializeInfoCache();
    if (infoCacheEnable) {
        var (cachedInfo, ok) = infoCache[filename, ꟷ];
        if (ok) {
            if (verboseReader) {
                log.Printf("Cache hit info for file %s", filename);
            }
            return (cachedInfo, default);
        }
        if (verboseReader) {
            log.Printf("Reading info for file %s", filename);
        }
    }
    ref var info = ref heap(new yaml.Node(), out var Ꮡinfo);
    var err = yaml.Unmarshal(bytes, Ꮡinfo);
    if (err != nil) {
        return (default, err);
    }
    if (infoCacheEnable && len(filename) > 0) {
        infoCache[filename] = Ꮡinfo;
    }
    return (Ꮡinfo, default);
}

public static (ж<yaml.Node>, error) ReadInfoForRef(@string basefile, @string @ref) { GoFrame ᒐ = default; try {
    ᏑfileCacheMutex.Lock();
    defer(ᏑfileCacheMutex.Unlock, ref ᒐ);
    ᏑinfoCacheMutex.Lock();
    defer(ᏑinfoCacheMutex.Unlock, ref ᒐ);
    initializeInfoCache();
    if (infoCacheEnable) {
        var (infoΔ1, ok) = infoCache[@ref, ꟷ];
        if (ok) {
            if (verboseReader) {
                log.Printf("Cache hit for ref %s#%s", basefile, @ref);
            }
            return (infoΔ1, default);
        }
        if (verboseReader) {
            log.Printf("Reading info for ref %s#%s", basefile, @ref);
        }
    }
    var (basedir, _) = filepath.Split(basefile);
    var parts = strings.Split(@ref, "#");
    @string filename = default;
    if (parts[0] != "") {
        filename = parts[0];
        var (_, errΔ1) = url.ParseRequestURI(parts[0]); if (errΔ1 != nil) {
            filename = basedir + parts[0];
        }
    } else {
        filename = basefile;
    }
    var (bytes, err) = readBytesForFile(filename);
    if (err != nil) {
        return (default, err);
    }
    (var info, err) = readInfoFromBytes(filename, bytes);
    if (info != nil && info.Kind == yaml.DocumentNode) {
        info = info.Content[0];
    }
    if (err != nil) {
        log.Printf("File error: %v\n", err);
    } else {
        if (info == nil) {
            return (default, new Errorжerror(NewError(nil, fmt.Sprintf("could not resolve %s"u8, @ref))));
        }
        if (len(parts) > 1) {
            var path = strings.Split(parts[1], "/");
            foreach (var (i, key) in range(path)) {
                if (i > 0) {
                    var m = info;
                    if (true) {
                        var found = false;
                        for (nint iΔ1 = 0; iΔ1 < len(m.Content); iΔ1 += 2) {
                            if ((~m.Content[iΔ1]).Value == key) {
                                info = m.Content[iΔ1 + 1];
                                found = true;
                            }
                        }
                        if (!found) {
                            infoCache[@ref] = default;
                            return (default, new Errorжerror(NewError(nil, fmt.Sprintf("could not resolve %s"u8, @ref))));
                        }
                    }
                }
            }
        }
    }
    if (infoCacheEnable) {
        infoCache[@ref] = info;
    }
    return (info, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end compiler_package
