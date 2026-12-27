namespace go.github.com.peterbourgon;

using bytes = bytes_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using ioutil = go.io.ioutil_package;
using os = os_package;
using filepath = path.filepath_package;
using strings = strings_package;
using sync = sync_package;
using syscall = syscall_package;
using fs = go.io.fs_package;
using go.io;
using path;

partial class diskv_package {

internal static readonly @string defaultBasePath = "diskv"u8;
internal static fs.FileMode defaultFilePerm => /* 0666 */ 438;
internal static fs.FileMode defaultPathPerm => /* 0777 */ 511;

internal static Func<@string, slice<@string>> defaultTransform = [GoFunc("init.func1")] (@string s) => slice<@string>([]);
internal static error errCanceled = errors.New("canceled");
internal static error errEmptyKey = errors.New("empty key");
internal static error errBadKey = errors.New("bad key");
internal static error errImportDirectory = errors.New("can't import a directory");

public delegate slice<@string> TransformFunction(@string s);

partial struct Options {
    public @string BasePath;
    public TransformFunction Transform;
    public uint64 CacheSizeMax;
    public fs.FileMode PathPerm;
    public fs.FileMode FilePerm;
    public @string TempDir;
    public Index Index;
    public LessFunction IndexLess;
    public Compression Compression;
}

partial struct Diskv {
    /*embed*/ public Options Options;
    internal sync.RWMutex mu;
    internal map<@string, slice<byte>> cache;
    internal uint64 cacheSize;
}

public static partial ж<Diskv> New(Options o) {
    if (o.BasePath == ""u8) {
        o.BasePath = defaultBasePath;
    }
    if (o.Transform == nil) {
        o.Transform = (defaultTransform is {} fnᴛ1 ? new TransformFunction(fnᴛ1) : null);
    }
    if (o.PathPerm == 0) {
        o.PathPerm = defaultPathPerm;
    }
    if (o.FilePerm == 0) {
        o.FilePerm = defaultFilePerm;
    }

    var d = Ꮡ(new Diskv(
        Options: o,
        cache: new map<@string, slice<byte>>{},
        cacheSize: 0
    ));

    if (d.Index != nil && d.IndexLess != nil) {
        var evalᴛ1 = d.Keys(default);
        d.Index.Initialize(d.IndexLess, evalᴛ1);
    }

    return d;
}

internal static error Write⁔(/*this*/ ж<Diskv> Ꮡd, @string key, slice<byte> val) {
    return Ꮡd.WriteStream(key, new bytes_BufferжReader(bytes.NewBuffer(val)), false);
}

internal static error WriteStream⁔(/*this*/ ж<Diskv> Ꮡd, @string key, io.Reader r, bool sync) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    if (len(key) <= 0) {
        return errEmptyKey;
    }

    Ꮡd.Ꮡmu.Lock();
    /* defer d.mu.Unlock() */ ᒐd1 = true;

    return d.writeStreamWithLock(key, r, sync);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡd.Ꮡmu.Unlock(); ᒐ.Run(); } }

internal static (ж<os.File>, error) createKeyFileWithLock⁔(/*this*/ ref Diskv d, @string key) {
    if (d.TempDir != ""u8) {
        var errΔ1 = os.MkdirAll(d.TempDir, d.PathPerm); if (errΔ1 != nil) {
            return (default, fmt.Errorf("temp mkdir: %s"u8, errΔ1));
        }
        var (fΔ1, errΔ2) = ioutil.TempFile(d.TempDir, "");
        if (errΔ2 != nil) {
            return (default, fmt.Errorf("temp file: %s"u8, errΔ2));
        }

        var errΔ3 = fΔ1.Chmod(d.FilePerm); if (errΔ3 != nil) {
            fΔ1.Close();
            os.Remove(fΔ1.Name());
            return (default, fmt.Errorf("chmod: %s"u8, errΔ3));
        }
        return (fΔ1, default);
    }

    nint mode = (nint)((nint)(nint)(os.O_WRONLY | os.O_CREATE) | os.O_TRUNC);
    var (f, err) = os.OpenFile(d.completeFilename(key), mode, d.FilePerm);
    if (err != nil) {
        return (default, fmt.Errorf("open file: %s"u8, err));
    }
    return (f, default);
}

internal static partial error writeStreamWithLock⁔(/*this*/ ref Diskv d, @string key, io.Reader r, bool sync) {
    var errΔ1 = d.ensurePathWithLock(key); if (errΔ1 != nil) {
        return fmt.Errorf("ensure path: %s"u8, errΔ1);
    }

    var (f, err) = d.createKeyFileWithLock(key);
    if (err != nil) {
        return fmt.Errorf("create key file: %s"u8, err);
    }

    var wc = ((io.WriteCloser)new nopWriteCloserжWriteCloser(Ꮡ(new nopWriteCloser(new os.FileжWriter(f)))));
    if (d.Compression != nil) {
        (wc, err) = d.Compression.Writer(new os.FileжWriter(f));
        if (err != nil) {
            f.Close();
            os.Remove(f.Name());
            return fmt.Errorf("compression writer: %s"u8, err);
        }
    }

    var (_, errΔ2) = io.Copy(wc, r); if (errΔ2 != nil) {
        f.Close();
        os.Remove(f.Name());
        return fmt.Errorf("i/o copy: %s"u8, errΔ2);
    }

    var errΔ3 = wc.Close(); if (errΔ3 != nil) {
        f.Close();
        os.Remove(f.Name());
        return fmt.Errorf("compression close: %s"u8, errΔ3);
    }

    if (sync) {
        var errΔ4 = f.Sync(); if (errΔ4 != nil) {
            f.Close();
            os.Remove(f.Name());
            return fmt.Errorf("file sync: %s"u8, errΔ4);
        }
    }

    var errΔ5 = f.Close(); if (errΔ5 != nil) {
        return fmt.Errorf("file close: %s"u8, errΔ5);
    }

    if (f.Name() != d.completeFilename(key)) {
        var errΔ6 = os.Rename(f.Name(), d.completeFilename(key)); if (errΔ6 != nil) {
            os.Remove(f.Name());
            return fmt.Errorf("rename: %s"u8, errΔ6);
        }
    }

    if (d.Index != nil) {
        d.Index.Insert(key);
    }

    d.bustCacheWithLock(key);

    return default;
}

internal static error /*err*/ Import⁔(/*this*/ ж<Diskv> Ꮡd, @string srcFilename, @string dstKey, bool move) { error err = default; GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();

    if (dstKey == ""u8) {
        err = errEmptyKey; goto ᒐdone;
    }

    var (fi, errΔ1) = os.Stat(srcFilename); if (errΔ1 != nil) {
        err = errΔ1; goto ᒐdone;
    } else if (fi.IsDir()) {
        err = errImportDirectory; goto ᒐdone;
    }

    Ꮡd.Ꮡmu.Lock();
    defer(Ꮡd.Ꮡmu.Unlock, ref ᒐ);

    var errΔ2 = d.ensurePathWithLock(dstKey); if (errΔ2 != nil) {
        err = fmt.Errorf("ensure path: %s"u8, errΔ2); goto ᒐdone;
    }

    if (move) {
        var errΔ3 = syscall.Rename(srcFilename, d.completeFilename(dstKey)); if (errΔ3 == nil) {
            d.bustCacheWithLock(dstKey);
            err = default; goto ᒐdone;
        } else if (!AreEqual(errΔ3, syscall.EXDEV)) {
            err = errΔ3; goto ᒐdone;
        }
    }

    (var f, err) = os.Open(srcFilename);
    if (err != nil) {
        goto ᒐdone;
    }
    var fʗ1 = f;
    defer(() => fʗ1.Close(), ref ᒐ);
    err = d.writeStreamWithLock(dstKey, new os_FileжReader(f), false);
    if (err == nil && move) {
        err = os.Remove(srcFilename);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return err; }

internal static (slice<byte>, error) Read⁔(/*this*/ ж<Diskv> Ꮡd, @string key) { GoFrame ᒐ = default; try {
    var (rc, err) = Ꮡd.ReadStream(key, false);
    if (err != nil) {
        return (slice<byte>([]), err);
    }
    deferᶠ(rc.Close, ref ᒐ);
    return ioutil.ReadAll(rc);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial (io.ReadCloser, error) ReadStream⁔(/*this*/ ж<Diskv> Ꮡd, @string key, bool direct) { GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();

    Ꮡd.Ꮡmu.RLock();
    defer(Ꮡd.Ꮡmu.RUnlock, ref ᒐ);

    {
        var (val, ok) = d.cache[key, ꟷ]; if (ok) {
            if (!direct) {
                var buf = bytes.NewBuffer(val);
                if (d.Compression != nil) {
                    return d.Compression.Reader(new bytes_BufferжReader(buf));
                }
                return (ioutil.NopCloser(new bytes_BufferжReader(buf)), default);
            }

            var valʗ1 = val;
            goǃ([GoFunc("(*Diskv).ReadStream.func1")] () => { GoFrame ᒐ = default; try {
                Ꮡd.Ꮡmu.Lock();
                defer(Ꮡd.Ꮡmu.Unlock, ref ᒐ);
                Ꮡd.Value.uncacheWithLock(key, (uint64)len(valʗ1));
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
        }
    }

    return Ꮡd.readWithRLock(key);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial (io.ReadCloser, error) readWithRLock⁔(/*this*/ ж<Diskv> Ꮡd, @string key) {
    ref var d = ref Ꮡd.DerefOrNull();

    @string filename = d.completeFilename(key);

    var (fi, err) = os.Stat(filename);
    if (err != nil) {
        return (default, err);
    }
    if (fi.IsDir()) {
        return (default, os.ErrNotExist);
    }

    (var f, err) = os.Open(filename);
    if (err != nil) {
        return (default, err);
    }

    io.Reader r = default;
    if (d.CacheSizeMax > 0) {
        r = newSiphon(f, Ꮡd, key);
    } else {
        r = new closingReaderжReader(Ꮡ(new closingReader(new os_FileжReadCloser(f))));
    }

    io.ReadCloser rc = ((io.ReadCloser)ioutil.NopCloser(r));
    if (d.Compression != nil) {
        (rc, err) = d.Compression.Reader(r);
        if (err != nil) {
            return (default, err);
        }
    }

    return (rc, default);
}

partial struct closingReader {
    internal io.ReadCloser rc;
}

internal static partial (nint, error) Read⁔(/*this*/ closingReader cr, slice<byte> p) {
    var (n, err) = cr.rc.Read(p);
    if (AreEqual(err, io.EOF)) {
        var closeErr = cr.rc.Close(); if (closeErr != nil) {
            return (n, closeErr);
        }
    }
    return (n, err);
}

partial struct siphon {
    internal ж<os.File> f;
    internal ж<Diskv> d;
    internal @string key;
    internal ж<bytes.Buffer> buf;
}

internal static io.Reader newSiphon(ж<os.File> f, ж<Diskv> d, @string key) {
    return new siphonжReader(Ꮡ(new siphon(
        f: f,
        d: d,
        key: key,
        buf: Ꮡ(new bytes.Buffer())
    )));
}

internal static (nint, error) Read⁔(/*this*/ ref siphon s, slice<byte> p) {
    var (n, err) = s.f.Read(p);

    if (err == nil) {
        return s.buf.Write(p.slice(0, n));
    }

    if (AreEqual(err, io.EOF)) {
        var evalᴛ1 = s.buf.Bytes();
        s.d.cacheWithoutLock(s.key, evalᴛ1);
        var closeErr = s.f.Close(); if (closeErr != nil) {
            return (n, closeErr);
        }
        return (n, err);
    }

    return (n, err);
}

internal static error Erase⁔(/*this*/ ж<Diskv> Ꮡd, @string key) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    Ꮡd.Ꮡmu.Lock();
    /* defer d.mu.Unlock() */ ᒐd1 = true;

    d.bustCacheWithLock(key);

    if (d.Index != nil) {
        d.Index.Delete(key);
    }

    @string filename = d.completeFilename(key);
    var (s, err) = os.Stat(filename); if (err == nil) {
        if (s.IsDir()) {
            return errBadKey;
        }
        err = os.Remove(filename); if (err != nil) {
            return err;
        }
    } else {
        return err;
    }

    d.pruneDirsWithLock(key);
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡd.Ꮡmu.Unlock(); ᒐ.Run(); } }

internal static error EraseAll⁔(/*this*/ ж<Diskv> Ꮡd) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    Ꮡd.Ꮡmu.Lock();
    /* defer d.mu.Unlock() */ ᒐd1 = true;
    d.cache = new map<@string, slice<byte>>();
    d.cacheSize = 0;
    if (d.TempDir != ""u8) {
        os.RemoveAll(d.TempDir);
    }
    return os.RemoveAll(d.BasePath);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡd.Ꮡmu.Unlock(); ᒐ.Run(); } }

internal static bool Has⁔(/*this*/ ж<Diskv> Ꮡd, @string key) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    Ꮡd.Ꮡmu.Lock();
    /* defer d.mu.Unlock() */ ᒐd1 = true;

    var (_, ok) = d.cache[key, ꟷ]; if (ok) {
        return true;
    }

    @string filename = d.completeFilename(key);
    var (s, err) = os.Stat(filename);
    if (err != nil) {
        return false;
    }
    if (s.IsDir()) {
        return false;
    }

    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡd.Ꮡmu.Unlock(); ᒐ.Run(); } }

internal static /*<-*/channel<@string> Keys⁔(/*this*/ ref Diskv d, /*<-*/channel<EmptyStruct> cancel) {
    return d.KeysPrefix("", cancel);
}

internal static partial /*<-*/channel<@string> KeysPrefix⁔(/*this*/ ref Diskv d, @string prefix, /*<-*/channel<EmptyStruct> cancel) {
    @string prepath = default;
    if (prefix == ""u8) {
        prepath = d.BasePath;
    } else {
        prepath = d.pathFor(prefix);
    }
    var c = new channel<@string>(0);
    var cʗ1 = c;
    var cancelʗ1 = cancel;
    goǃ([GoFunc("(*Diskv).KeysPrefix.func1")] () => {
        var evalᴛ1 = walker(cʗ1.AsSendOnly(), prefix, cancelʗ1);
        filepath.Walk(prepath, evalᴛ1);
        close(cʗ1);
    });
    return c.AsRecvOnly();
}

internal static filepath.WalkFunc walker(channel/*<-*/<@string> c, @string prefix, /*<-*/channel<EmptyStruct> cancel) {
    var cʗ1 = c;
    var cancelʗ1 = cancel;
    return [GoFunc("walker.func1")] error (@string path, fs.FileInfo info, error err) => {
        if (err != nil) {
            return err;
        }

        if (info.IsDir() || !strings.HasPrefix(info.Name(), prefix)) {
            return default;
        }

        var cᴛ1 = cʗ1.ᐸꟷ(info.Name(), ꓸꓸꓸ);
        var cancelᴛ1 = cancelʗ1;
        switch (select(cᴛ1, ᐸꟷ(cancelᴛ1, ꓸꓸꓸ))) {
        case 0: {
            break;
        }
        case 1 when cancelᴛ1.ꟷᐳ(out _): {
            return errCanceled;
        }}

        return default;
    };
}

internal static partial @string pathFor⁔(/*this*/ ref Diskv d, @string key) {
    var evalᴛ1 = d.Transform(key);
    var evalᴛ2 = filepath.Join(evalᴛ1.ꓸꓸꓸ);
    return filepath.Join(d.BasePath, evalᴛ2);
}

internal static error ensurePathWithLock⁔(/*this*/ ref Diskv d, @string key) {
    return os.MkdirAll(d.pathFor(key), d.PathPerm);
}

internal static @string completeFilename⁔(/*this*/ ref Diskv d, @string key) {
    return filepath.Join(d.pathFor(key), key);
}

internal static error cacheWithLock⁔(/*this*/ ж<Diskv> Ꮡd, @string key, slice<byte> val) {
    ref var d = ref Ꮡd.DerefOrNull();

    var valueSize = (uint64)len(val);
    var err = Ꮡd.ensureCacheSpaceWithLock(valueSize); if (err != nil) {
        return fmt.Errorf("%s; not caching"u8, err);
    }

    if ((d.cacheSize + valueSize) > d.CacheSizeMax) {
        throw panic(fmt.Sprintf("failed to make room for value (%d/%d)"u8, valueSize, d.CacheSizeMax));
    }

    d.cache[key] = val;
    d.cacheSize += valueSize;
    return default;
}

internal static error cacheWithoutLock⁔(/*this*/ ж<Diskv> Ꮡd, @string key, slice<byte> val) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    Ꮡd.Ꮡmu.Lock();
    /* defer d.mu.Unlock() */ ᒐd1 = true;
    return Ꮡd.cacheWithLock(key, val);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡd.Ꮡmu.Unlock(); ᒐ.Run(); } }

internal static void bustCacheWithLock⁔(/*this*/ ref Diskv d, @string key) {
    var (val, ok) = d.cache[key, ꟷ]; if (ok) {
        d.uncacheWithLock(key, (uint64)len(val));
    }
}

internal static void uncacheWithLock⁔(/*this*/ ref Diskv d, @string key, uint64 sz) {
    d.cacheSize -= sz;
    delete(d.cache, key);
}

internal static error pruneDirsWithLock⁔(/*this*/ ref Diskv d, @string key) {
    var pathlist = d.Transform(key);
    foreach (var i in range(len(pathlist))) {
        var evalᴛ1 = len(pathlist);
        var evalᴛ2 = pathlist.slice(0, evalᴛ1 - i);
        var evalᴛ3 = filepath.Join(evalᴛ2.ꓸꓸꓸ);
        @string dir = filepath.Join(d.BasePath, evalᴛ3);

        var (fi, errΔ1) = os.Stat(dir);
        switch (ᐧ) {
        case {} when errΔ1 != nil: {
            return errΔ1;
        }
        case {} when !fi.IsDir(): {
            throw panic(fmt.Sprintf("corrupt dirstate at %s"u8, dir));
            break;
        }}

        var (nlinks, err) = filepath.Glob(filepath.Join(dir, "*"));
        if (err != nil) {
            return err;
        } else if (len(nlinks) > 0) {
            return default;
        }
        err = os.Remove(dir); if (err != nil) {
            return err;
        }
    }

    return default;
}

internal static error ensureCacheSpaceWithLock⁔(/*this*/ ж<Diskv> Ꮡd, uint64 valueSize) {
    ref var d = ref Ꮡd.DerefOrNull();

    if (valueSize > d.CacheSizeMax) {
        return fmt.Errorf("value size (%d bytes) too large for cache (%d bytes)"u8, valueSize, d.CacheSizeMax);
    }

    [GoFunc("(*Diskv).ensureCacheSpaceWithLock.func1")] bool safe() => (Ꮡd.Value.cacheSize + valueSize) <= Ꮡd.Value.CacheSizeMax;

    foreach (var (key, val) in d.cache) {
        if (safe()) {
            break;
        }

        d.uncacheWithLock(key, (uint64)len(val));
    }

    if (!safe()) {
        throw panic(fmt.Sprintf("%d bytes still won't fit in the cache! (max %d bytes)"u8, valueSize, d.CacheSizeMax));
    }

    return default;
}

partial struct nopWriteCloser {
    /*embed*/ public io_package.Writer Writer;
}

internal static partial (nint, error) Write⁔(/*this*/ ref nopWriteCloser wc, slice<byte> p) { return wc.Writer.Write(p); }
internal static error Close⁔(/*this*/ ref nopWriteCloser wc) { return default; }

} // end diskv_package
