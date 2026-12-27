/*
Copyright 2016 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.util.certificate;

using context = context_package;
using crypto = crypto_package;
using x509 = global::go.crypto.x509_package;
using pem = encoding.pem_package;
using fmt = fmt_package;
using reflect = reflect_package;
using time = time_package;
using certificatesv1 = global::go.k8s.io.api.certificates.v1_package;
using certificatesv1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;
using apierrors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using wait = global::go.k8s.io.apimachinery.pkg.util.wait_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using clientset = global::go.k8s.io.client_go.kubernetes_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using watchtools = global::go.k8s.io.client_go.tools.watch_package;
using certutil = global::go.k8s.io.client_go.util.cert_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using ptr = global::go.k8s.io.utils.ptr_package;
using encoding;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using github.com.go_logr;
using global::go.crypto;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.kubernetes.typed.certificates;
using global::go.k8s.io.client_go.tools;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using logr = github.com.go_logr.logr_package;
using v1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1_package;
using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1_package;

partial class csr_package {

public static (@string reqName, types.UID reqUID, error err) RequestCertificate(clientset.Interface client, slice<byte> csrData, @string name, @string signerName, ж<time.Duration> requestedDuration, slice<certificatesv1.KeyUsage> usages, any privateKey) {
    return RequestCertificateWithContext(context.Background(), client, csrData, name, signerName, requestedDuration, usages, privateKey);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object csrˢ = (@string)"csr"u8;

public static (@string reqName, types.UID reqUID, error err) RequestCertificateWithContext(context.Context ctx, clientset.Interface client, slice<byte> csrData, @string name, @string signerName, ж<time.Duration> ᏑrequestedDuration, slice<certificatesv1.KeyUsage> usages, any privateKey) {
    @string reqName = default;
    types.UID reqUID = default;
    error err = default;
    ref var requestedDuration = ref ᏑrequestedDuration.DerefOrNull();

    var csr = Ꮡ(new certificatesv1.CertificateSigningRequest(
        TypeMeta: new metav1.TypeMeta(Kind: "CertificateSigningRequest"),
        ObjectMeta: new metav1.ObjectMeta(
            Name: name
        ),
        Spec: new certificatesv1.CertificateSigningRequestSpec(
            Request: csrData,
            Usages: usages,
            SignerName: signerName
        )
    ));
    if (len(csr.Name) == 0) {
        csr.GenerateName = "csr-";
    }
    if (ᏑrequestedDuration != nil) {
        csr.Spec.ExpirationSeconds = DurationToExpirationSeconds(requestedDuration);
    }

    var logger = klog.FromContext(ctx);

    (reqName, reqUID, err) = create(ctx, client, csr);
    switch (ᐧ) {
    case {} when err == nil: {
        logger.V(2).Info("Certificate signing request created", csrˢ, reqName);
        return (reqName, reqUID, err);
    }
    case {} when apierrors.IsAlreadyExists(err) && len(name) > 0: {
        logger.Info("csr for this node already exists, reusing");
        var (req, errΔ3) = get(ctx, client, name);
        if (errΔ3 != nil) {
            return ("", (@string)"", formatError("cannot retrieve certificate signing request: %v", errΔ3));
        }
        var errΔ4 = ensureCompatible(ref (req).DerefOrNull(), ref (csr).DerefOrNull(), privateKey); if (errΔ4 != nil) {
            return ("", (@string)"", fmt.Errorf("retrieved csr is not compatible: %v"u8, errΔ4));
        }
        logger.Info("csr for this node is still valid");
        return (req.Name, req.UID, default);
    }
    default: {
        return ("", (@string)"", formatError("cannot create certificate signing request: %v", err));
    }}

}

public static ж<int32> DurationToExpirationSeconds(time.Duration duration) {
    return ptr.To((int32)(duration / time.Second));
}

public static time.Duration ExpirationSecondsToDuration(int32 expirationSeconds) {
    return ((time.Duration)(int64)expirationSeconds) * time.Second;
}

internal static (ж<certificatesv1.CertificateSigningRequest>, error) get(context.Context ctx, clientset.Interface client, @string name) {
    var (v1req, v1err) = client.CertificatesV1().CertificateSigningRequests().Get(ctx, name, new metav1.GetOptions());
    if (v1err == nil || !apierrors.IsNotFound(v1err)) {
        return (v1req, v1err);
    }

    var (v1beta1req, v1beta1err) = client.CertificatesV1beta1().CertificateSigningRequests().Get(ctx, name, new metav1.GetOptions());
    if (v1beta1err != nil) {
        return (default, v1beta1err);
    }

    v1req = Ꮡ(new certificatesv1.CertificateSigningRequest(
        ObjectMeta: v1beta1req.ObjectMeta,
        Spec: new certificatesv1.CertificateSigningRequestSpec(
            Request: v1beta1req.Spec.Request
        )
    ));
    if (v1beta1req.Spec.SignerName != nil) {
        v1req.Spec.SignerName = v1beta1req.Spec.SignerName.Value;
    }
    foreach (var (_, usage) in range(v1beta1req.Spec.Usages)) {
        v1req.Spec.Usages = append(v1req.Spec.Usages, (certificatesv1.KeyUsage)(@string)usage);
    }
    return (v1req, default);
}

internal static (@string reqName, types.UID reqUID, error err) create(context.Context ctx, clientset.Interface client, ж<certificatesv1.CertificateSigningRequest> Ꮡcsr) {
    ref var csr = ref Ꮡcsr.DerefOrNull();

    if (len(csr.Spec.Usages) > 0 && len(csr.Spec.SignerName) > 0 && csr.Spec.SignerName != "kubernetes.io/legacy-unknown"u8) {
        var (v1req, v1err) = client.CertificatesV1().CertificateSigningRequests().Create(ctx, Ꮡcsr, new metav1.CreateOptions());
        switch (ᐧ) {
        case {} when v1err != nil && apierrors.IsNotFound(v1err): {
            break;
        }
        case {} when v1err != nil: {
            return ("", (@string)"", v1err);
        }
        default: {
            return (v1req.Name, v1req.UID, v1err);
        }}

    }

    var v1beta1csr = Ꮡ(new certificatesv1beta1.CertificateSigningRequest(
        ObjectMeta: csr.ObjectMeta,
        Spec: new certificatesv1beta1.CertificateSigningRequestSpec(
            SignerName: Ꮡcsr.ᏑSpec.ᏑSignerName,
            Request: csr.Spec.Request
        )
    ));
    foreach (var (_, usage) in range(csr.Spec.Usages)) {
        v1beta1csr.Spec.Usages = append(v1beta1csr.Spec.Usages, (certificatesv1beta1.KeyUsage)(@string)usage);
    }

    var (v1beta1req, v1beta1err) = client.CertificatesV1beta1().CertificateSigningRequests().Create(ctx, v1beta1csr, new metav1.CreateOptions());
    if (v1beta1err != nil) {
        return ("", (@string)"", v1beta1err);
    }
    return (v1beta1req.Name, v1beta1req.UID, default);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object errˢ = (@string)"err"u8;

public static (slice<byte> certData, error err) WaitForCertificate(context.Context ctx, clientset.Interface client, @string reqName, types.UID reqUID) {
    error err = default;

    @string fieldSelector = fields.OneTermEqualSelector("metadata.name", reqName).String();
    ref var logger = ref heap<logr.Logger>(klog.FromContext(ctx), out var Ꮡlogger);

    cache.ListerWatcher lw = default;
    runtime.Object obj = default;
    for (;;) {
        {
            var (_, errΔ1) = client.CertificatesV1().CertificateSigningRequests().List(ctx, new metav1.ListOptions(FieldSelector: fieldSelector)); if (errΔ1 == nil) {
                obj = new certificatesv1.CertificateSigningRequestжObject(Ꮡ(new certificatesv1.CertificateSigningRequest()));
                lw = cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
                    ListFunc: [GoFunc("WaitForCertificate.func1")] (metav1.ListOptions options) => {
                        options.FieldSelector = fieldSelector;
                        var (ᴛ3, ᴛ4) = client.CertificatesV1().CertificateSigningRequests().List(ctx, options);
                        return (new certificatesv1.CertificateSigningRequestListжObject(ᴛ3), ᴛ4);
                    },
                    WatchFunc: [GoFunc("WaitForCertificate.func2")] (metav1.ListOptions options) => {
                        options.FieldSelector = fieldSelector;
                        return client.CertificatesV1().CertificateSigningRequests().Watch(ctx, options);
                    }
                )), client);
                break;
            } else {
                logger.V(2).Info("Error fetching v1 certificate signing request", errˢ, errΔ1);
            }
        }

        var errΔ2 = ctx.Err(); if (errΔ2 != nil) {
            return (default, wait.ErrorInterrupted(default));
        }

        {
            var (_, errΔ3) = client.CertificatesV1beta1().CertificateSigningRequests().List(ctx, new metav1.ListOptions(FieldSelector: fieldSelector)); if (errΔ3 == nil) {
                obj = new certificatesv1beta1.CertificateSigningRequestжObject(Ꮡ(new certificatesv1beta1.CertificateSigningRequest()));
                lw = cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
                    ListFunc: [GoFunc("WaitForCertificate.func3")] (metav1.ListOptions options) => {
                        options.FieldSelector = fieldSelector;
                        var (ᴛ5, ᴛ6) = client.CertificatesV1beta1().CertificateSigningRequests().List(ctx, options);
                        return (new certificatesv1beta1.CertificateSigningRequestListжObject(ᴛ5), ᴛ6);
                    },
                    WatchFunc: [GoFunc("WaitForCertificate.func4")] (metav1.ListOptions options) => {
                        options.FieldSelector = fieldSelector;
                        return client.CertificatesV1beta1().CertificateSigningRequests().Watch(ctx, options);
                    }
                )), client);
                break;
            } else {
                logger.V(2).Info("Error fetching v1beta1 certificate signing request", errˢ, errΔ3);
            }
        }

        var errΔ4 = ctx.Err(); if (errΔ4 != nil) {
            return (default, wait.ErrorInterrupted(default));
        }

        time.Sleep(time.Second);
    }

    ref var issuedCertificate = ref heap<slice<byte>>(out var ᏑissuedCertificate);
        var loggerʗ1 = logger;
    (_, err) = watchtools.UntilWithSync(
        ctx,
        lw,
        obj,
        default,
        [GoFunc("WaitForCertificate.func5")] (watch.Event @event) => {
            var exprᴛ1 = @event.Type;
            switch (ᐧ) {
            case {} when exprᴛ1 == watch.Modified || exprᴛ1 == watch.Added: {
                break;
            }
            case {} when exprᴛ1 == watch.Deleted: {
                return (false, fmt.Errorf("csr %q was deleted"u8, reqName));
            }
            default: {
                return (false, default);
            }}

            switch (@event.Object.type()) {
            case ж<certificatesv1.CertificateSigningRequest> csr: {
                if (csr.UID != reqUID) {
                    return (false, fmt.Errorf("csr %q changed UIDs"u8, csr.Name));
                }
                var approved = false;
                foreach (var (_, c) in range(csr.Status.Conditions)) {
                    if (c.Type == certificatesv1.CertificateDenied) {
                        return (false, fmt.Errorf("certificate signing request is denied, reason: %v, message: %v"u8, c.Reason, c.Message));
                    }
                    if (c.Type == certificatesv1.CertificateFailed) {
                        return (false, fmt.Errorf("certificate signing request failed, reason: %v, message: %v"u8, c.Reason, c.Message));
                    }
                    if (c.Type == certificatesv1.CertificateApproved) {
                        approved = true;
                    }
                }
                if (approved) {
                    if (len(csr.Status.Certificate) > 0) {
                        loggerʗ1.V(2).Info("Certificate signing request is issued", csrˢ, klog.KObj(new v1_CertificateSigningRequestжKMetadata(csr)));
                        ᏑissuedCertificate.ValueSlot = csr.Status.Certificate;
                        return (true, default);
                    }
                    loggerʗ1.V(2).Info("Certificate signing request is approved, waiting to be issued", csrˢ, klog.KObj(new v1_CertificateSigningRequestжKMetadata(csr)));
                }
                break;
            }
            case ж<certificatesv1beta1.CertificateSigningRequest> csr: {
                if (csr.UID != reqUID) {
                    return (false, fmt.Errorf("csr %q changed UIDs"u8, csr.Name));
                }
                var approved = false;
                foreach (var (_, c) in range(csr.Status.Conditions)) {
                    if (c.Type == certificatesv1beta1.CertificateDenied) {
                        return (false, fmt.Errorf("certificate signing request is denied, reason: %v, message: %v"u8, c.Reason, c.Message));
                    }
                    if (c.Type == certificatesv1beta1.CertificateFailed) {
                        return (false, fmt.Errorf("certificate signing request failed, reason: %v, message: %v"u8, c.Reason, c.Message));
                    }
                    if (c.Type == certificatesv1beta1.CertificateApproved) {
                        approved = true;
                    }
                }
                if (approved) {
                    if (len(csr.Status.Certificate) > 0) {
                        loggerʗ1.V(2).Info("Certificate signing request is issued", csrˢ, klog.KObj(new v1beta1_CertificateSigningRequestжKMetadata(csr)));
                        ᏑissuedCertificate.ValueSlot = csr.Status.Certificate;
                        return (true, default);
                    }
                    loggerʗ1.V(2).Info("Certificate signing request is approved, waiting to be issued", csrˢ, klog.KObj(new v1beta1_CertificateSigningRequestжKMetadata(csr)));
                }
                break;
            }
            default: {
                var csr = @event.Object;
                return (false, fmt.Errorf("unexpected type received: %T"u8, @event.Object));
            }}

            return (false, default);
        });
    if (wait.Interrupted(err)) {
        return (default, wait.ErrorInterrupted(default));
    }
    if (err != nil) {
        return (default, formatError("cannot watch on the certificate signing request: %v", err));
    }

    return (issuedCertificate, default);
}

internal static error ensureCompatible(ref certificatesv1.CertificateSigningRequest @new, ref certificatesv1.CertificateSigningRequest orig, any privateKey) {
    var (newCSR, err) = parseCSR(@new.Spec.Request);
    if (err != nil) {
        return fmt.Errorf("unable to parse new csr: %v"u8, err);
    }
    (var origCSR, err) = parseCSR(orig.Spec.Request);
    if (err != nil) {
        return fmt.Errorf("unable to parse original csr: %v"u8, err);
    }
    if (!reflect.DeepEqual(newCSR.Subject, origCSR.Subject)) {
        return fmt.Errorf("csr subjects differ: new: %#v, orig: %#v"u8, newCSR.Subject, origCSR.Subject);
    }
    if (len(@new.Spec.SignerName) > 0 && len(orig.Spec.SignerName) > 0 && @new.Spec.SignerName != orig.Spec.SignerName) {
        return fmt.Errorf("csr signerNames differ: new %q, orig: %q"u8, @new.Spec.SignerName, orig.Spec.SignerName);
    }
    var (signer, ok) = privateKey._<crypto.Signer>(ᐧ);
    if (!ok) {
        return fmt.Errorf("privateKey is not a signer"u8);
    }
    newCSR.PublicKey = signer.Public();
    var errΔ1 = newCSR.CheckSignature(); if (errΔ1 != nil) {
        return fmt.Errorf("error validating signature new CSR against old key: %v"u8, errΔ1);
    }
    if (len(@new.Status.Certificate) > 0) {
        var (certs, errΔ2) = certutil.ParseCertsPEM(@new.Status.Certificate);
        if (errΔ2 != nil) {
            return fmt.Errorf("error parsing signed certificate for CSR: %v"u8, errΔ2);
        }
        var now = time.Now();
        foreach (var (_, cert) in range(certs)) {
            if (now.After(cert.NotAfter)) {
                return fmt.Errorf("one of the certificates for the CSR has expired: %s"u8, cert.NotAfter);
            }
        }
    }
    return default;
}

internal static partial error formatError(@string format, error err) {
    var (s, ok) = err._<apierrors.APIStatus>(ᐧ); if (ok) {
        var se = Ꮡ(new apierrors.StatusError(ErrStatus: s.Status()));
        se.ErrStatus.Message = fmt.Sprintf(format, se.ErrStatus.Message);
        return new apierrors.StatusErrorжerror(se);
    }
    return fmt.Errorf(format, err);
}

internal static (ж<x509.CertificateRequest>, error) parseCSR(slice<byte> pemData) {
    var (block, _) = pem.Decode(pemData);
    if (block == nil || block.Type != "CERTIFICATE REQUEST"u8) {
        return (default, fmt.Errorf("PEM block type must be CERTIFICATE REQUEST"u8));
    }
    return x509.ParseCertificateRequest(block.Bytes);
}

} // end csr_package
