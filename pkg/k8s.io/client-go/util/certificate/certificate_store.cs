/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.util;

using tls = global::go.crypto.tls_package;
using x509 = global::go.crypto.x509_package;
using pem = encoding.pem_package;
using fmt = fmt_package;
using os = os_package;
using filepath = path.filepath_package;
using time = time_package;
using certutil = global::go.k8s.io.client_go.util.cert_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using encoding;
using fs = global::go.io.fs_package;
using github.com.go_logr;
using global::go.crypto;
using global::go.io;
using global::go.k8s.io.klog.v2;
using io = io_package;
using logr = github.com.go_logr.logr_package;
using path;

partial class certificate_package {

internal static readonly @string keyExtension = ".key"u8;
internal static readonly @string certExtension = ".crt"u8;
internal static readonly @string pemExtension = ".pem"u8;
internal static readonly @string currentPair = "current"u8;
internal static readonly @string updatedPair = "updated"u8;

partial struct fileStore {
    internal logr.Logger logger;
    internal @string pairNamePrefix;
    internal @string certDirectory;
    internal @string keyDirectory;
    internal @string certFile;
    internal @string keyFile;
}

partial interface FileStore :
    Store
{
    @string CurrentPath();
}

public static (FileStore, error) NewFileStore(@string pairNamePrefix, @string certDirectory, @string keyDirectory, @string certFile, @string keyFile) {
    return NewFileStoreWithLogger(klog.Background(), pairNamePrefix, certDirectory, keyDirectory, certFile, keyFile);
}

public static (FileStore, error) NewFileStoreWithLogger(logr.Logger logger, @string pairNamePrefix, @string certDirectory, @string keyDirectory, @string certFile, @string keyFile) {
    ref var s = ref heap<fileStore>(new fileStore(
        logger: logger,
        pairNamePrefix: pairNamePrefix,
        certDirectory: certDirectory,
        keyDirectory: keyDirectory,
        certFile: certFile,
        keyFile: keyFile
    ), out var Ꮡs);
    var err = s.recover(); if (err != nil) {
        return (default, err);
    }
    return (new fileStoreжFileStore(Ꮡs), default);
}

internal static @string CurrentPath⁔(/*this*/ ref fileStore s) {
    var evalᴛ1 = s.filename(currentPair);
    return filepath.Join(s.certDirectory, evalᴛ1);
}

internal static partial error recover⁔(/*this*/ ref fileStore s) {
    var evalᴛ1 = s.filename(currentPair);
    @string currentPath = filepath.Join(s.certDirectory, evalᴛ1);
    {
        var (exists, err) = fileExists(currentPath); if (err != nil) {
            return err;
        } else if (exists) {
            return default;
        }
    }

    var evalᴛ2 = s.filename(updatedPair);
    @string updatedPath = filepath.Join(s.certDirectory, evalᴛ2);
    {
        var (fi, err) = os.Lstat(updatedPath); if (err != nil) {
            if (os.IsNotExist(err)) {
                return default;
            }
            return err;
        } else if ((fs.FileMode)(fi.Mode() & os.ModeSymlink) != os.ModeSymlink) {
            return fmt.Errorf("expected %q to be a symlink but it is a file"u8, updatedPath);
        }
    }

    {
        var err = os.Rename(updatedPath, currentPath); if (err != nil) {
            return fmt.Errorf("unable to rename %q to %q: %v"u8, updatedPath, currentPath, err);
        }
    }
    return default;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object filePathˢ = (@string)"filePath"u8;
internal static readonly object certFileˢ = (@string)"certFile"u8;
internal static readonly object keyFileˢ = (@string)"keyFile"u8;

internal static (ж<tls.Certificate>, error) Current⁔(/*this*/ ref fileStore s) {
    var evalᴛ1 = s.filename(currentPair);
    @string pairFile = filepath.Join(s.certDirectory, evalᴛ1);
    var (pairFileExists, errΔ1) = fileExists(pairFile); if (errΔ1 != nil) {
        return (default, errΔ1);
    } else if (pairFileExists) {
        s.logger.Info("Loading cert/key pair from a file", filePathˢ, pairFile);
        return loadFile(pairFile);
    }

    var (certFileExists, err) = fileExists(s.certFile);
    if (err != nil) {
        return (default, err);
    }
    (var keyFileExists, err) = fileExists(s.keyFile);
    if (err != nil) {
        return (default, err);
    }
    if (certFileExists && keyFileExists) {
        s.logger.Info("Loading cert/key pair", certFileˢ, s.certFile, keyFileˢ, s.keyFile);
        return loadX509KeyPair(s.certFile, s.keyFile);
    }

    @string c = filepath.Join(s.certDirectory, s.pairNamePrefix + certExtension);
    @string k = filepath.Join(s.keyDirectory, s.pairNamePrefix + keyExtension);
    (certFileExists, err) = fileExists(c);
    if (err != nil) {
        return (default, err);
    }
    (keyFileExists, err) = fileExists(k);
    if (err != nil) {
        return (default, err);
    }
    if (certFileExists && keyFileExists) {
        s.logger.Info("Loading cert/key pair", certFileˢ, c, keyFileˢ, k);
        return loadX509KeyPair(c, k);
    }

    ref var noKeyErr = ref heap<NoCertKeyError>((NoCertKeyError)fmt.Sprintf("no cert/key files read at %q, (%q, %q) or (%q, %q)"u8,
        pairFile,
        s.certFile,
        s.keyFile,
        s.certDirectory,
        s.keyDirectory), out var ᏑnoKeyErr);
    return (default, new NoCertKeyErrorжerror(ᏑnoKeyErr));
}

internal static (ж<tls.Certificate>, error) loadFile(@string pairFile) {
    ref var cert = ref heap<tls.Certificate>(out var Ꮡcert);
    (cert, var err) = tls.LoadX509KeyPair(pairFile, pairFile);
    if (err != nil) {
        return (default, fmt.Errorf("could not convert data from %q into cert/key pair: %v"u8, pairFile, err));
    }
    (var certs, err) = x509.ParseCertificates(cert.ΔCertificate[0]);
    if (err != nil) {
        return (default, fmt.Errorf("unable to parse certificate data: %v"u8, err));
    }
    cert.Leaf = certs[0];
    return (Ꮡcert, default);
}

internal static (ж<tls.Certificate>, error) Update⁔(/*this*/ ж<fileStore> Ꮡs, slice<byte> certData, slice<byte> keyData) { GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();

    @string ts = time.Now().Format("2006-01-02-15-04-05");
    @string pemFilename = s.filename(ts);

    var errΔ1 = os.MkdirAll(s.certDirectory, 493); if (errΔ1 != nil) {
        return (default, fmt.Errorf("could not create directory %q to store certificates: %v"u8, s.certDirectory, errΔ1));
    }
    @string certPath = filepath.Join(s.certDirectory, pemFilename);

    var (f, err) = os.OpenFile(certPath, (nint)((nint)(nint)(os.O_CREATE | os.O_TRUNC) | os.O_RDWR), 384);
    if (err != nil) {
        return (default, fmt.Errorf("could not open %q: %v"u8, certPath, err));
    }
    var fʗ1 = f;
    defer(() => fʗ1.Close(), ref ᒐ);

    (var certs, err) = certutil.ParseCertsPEM(certData);
    if (err != nil) {
        return (default, fmt.Errorf("invalid certificate data: %v"u8, err));
    }
    foreach (var (_, c) in range(certs)) {
        pem.Encode(new os.FileжWriter(f), Ꮡ(new pem.Block(Type: "CERTIFICATE", Bytes: c.Raw)));
    }

    var (keyBlock, _) = pem.Decode(keyData);
    if (keyBlock == nil) {
        return (default, fmt.Errorf("invalid key data"u8));
    }
    pem.Encode(new os.FileжWriter(f), keyBlock);

    var errΔ2 = f.Sync(); if (errΔ2 != nil) {
        return (default, fmt.Errorf("failed to sync certificate data to disk: %w (file: %q)"u8, errΔ2, certPath));
    }

    (var cert, err) = loadFile(certPath);
    if (err != nil) {
        return (default, err);
    }

    var errΔ3 = s.updateSymlink(certPath); if (errΔ3 != nil) {
        return (default, errΔ3);
    }
    return (cert, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial error updateSymlink⁔(/*this*/ ref fileStore s, @string filename) {
    var evalᴛ1 = s.filename(currentPair);
    @string currentPath = filepath.Join(s.certDirectory, evalᴛ1);
    var currentPathExists = false;
    {
        var (fi, errΔ1) = os.Lstat(currentPath); if (errΔ1 != nil) {
            if (!os.IsNotExist(errΔ1)) {
                return errΔ1;
            }
        } else if ((fs.FileMode)(fi.Mode() & os.ModeSymlink) != os.ModeSymlink) {
            return fmt.Errorf("expected %q to be a symlink but it is a file"u8, currentPath);
        } else {
            currentPathExists = true;
        }
    }

    var evalᴛ2 = s.filename(updatedPair);
    @string updatedPath = filepath.Join(s.certDirectory, evalᴛ2);
    {
        var (fi, errΔ2) = os.Lstat(updatedPath); if (errΔ2 != nil) {
            if (!os.IsNotExist(errΔ2)) {
                return errΔ2;
            }
        } else if ((fs.FileMode)(fi.Mode() & os.ModeSymlink) != os.ModeSymlink) {
            return fmt.Errorf("expected %q to be a symlink but it is a file"u8, updatedPath);
        } else {
            var errΔ3 = os.Remove(updatedPath); if (errΔ3 != nil) {
                return fmt.Errorf("unable to remove %q: %v"u8, updatedPath, errΔ3);
            }
        }
    }

    var (filenameExists, errΔ4) = fileExists(filename); if (errΔ4 != nil) {
        return errΔ4;
    } else if (!filenameExists) {
        return fmt.Errorf("file %q does not exist so it can not be used as the currently selected cert/key"u8, filename);
    }

    (filename, var err) = filepath.Abs(filename);
    if (err != nil) {
        return err;
    }

    var errΔ5 = os.Symlink(filename, updatedPath); if (errΔ5 != nil) {
        return fmt.Errorf("unable to create a symlink from %q to %q: %v"u8, updatedPath, filename, errΔ5);
    }

    if (currentPathExists) {
        var errΔ6 = os.Remove(currentPath); if (errΔ6 != nil) {
            return fmt.Errorf("unable to remove %q: %v"u8, currentPath, errΔ6);
        }
    }
    var errΔ7 = os.Rename(updatedPath, currentPath); if (errΔ7 != nil) {
        return fmt.Errorf("unable to rename %q to %q: %v"u8, updatedPath, currentPath, errΔ7);
    }
    return default;
}

internal static @string filename⁔(/*this*/ ref fileStore s, @string qualifier) {
    return s.pairNamePrefix + "-"u8 + qualifier + pemExtension;
}

internal static (ж<tls.Certificate>, error) loadX509KeyPair(@string certFile, @string keyFile) {
    ref var cert = ref heap<tls.Certificate>(out var Ꮡcert);
    (cert, var err) = tls.LoadX509KeyPair(certFile, keyFile);
    if (err != nil) {
        return (default, err);
    }
    (var certs, err) = x509.ParseCertificates(cert.ΔCertificate[0]);
    if (err != nil) {
        return (default, fmt.Errorf("unable to parse certificate data: %v"u8, err));
    }
    cert.Leaf = certs[0];
    return (Ꮡcert, default);
}

internal static (bool, error) fileExists(@string filename) {
    var (_, err) = os.Stat(filename); if (os.IsNotExist(err)) {
        return (false, default);
    } else if (err != nil) {
        return (false, err);
    }
    return (true, default);
}

} // end certificate_package
