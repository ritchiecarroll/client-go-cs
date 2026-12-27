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

using context = context_package;
using crypto = crypto_package;
using ecdsa = global::go.crypto.ecdsa_package;
using elliptic = global::go.crypto.elliptic_package;
using cryptorand = global::go.crypto.rand_package;
using rsa = global::go.crypto.rsa_package;
using tls = global::go.crypto.tls_package;
using x509 = global::go.crypto.x509_package;
using errors = errors_package;
using fmt = fmt_package;
using reflect = reflect_package;
using sync = sync_package;
using time = time_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using certificates = global::go.k8s.io.api.certificates.v1_package;
using apierrors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using wait = global::go.k8s.io.apimachinery.pkg.util.wait_package;
using clientset = global::go.k8s.io.client_go.kubernetes_package;
using cert = global::go.k8s.io.client_go.util.cert_package;
using csr = global::go.k8s.io.client_go.util.certificate.csr_package;
using keyutil = global::go.k8s.io.client_go.util.keyutil_package;
using github.com.go_logr;
using global::go.crypto;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go.util;
using global::go.k8s.io.client_go.util.certificate;
using global::go.k8s.io.klog.v2;
using io = io_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using logr = github.com.go_logr.logr_package;
using math;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using v1 = global::go.k8s.io.api.certificates.v1_package;

partial class certificate_package {

internal static time.Duration certificateWaitTimeout = (time.Duration)(900000000000L);
internal static slice<certificates.KeyUsage> kubeletServingUsagesWithEncipherment = [
    certificates.UsageDigitalSignature,
    certificates.UsageKeyEncipherment,
    certificates.UsageServerAuth
];
internal static slice<certificates.KeyUsage> kubeletServingUsagesNoEncipherment = [
    certificates.UsageDigitalSignature,
    certificates.UsageServerAuth
];
[GoLazy] partial class lazyᴛDefaultKubeletServingGetUsages { public static readonly ж<Func<any, slice<certificates.KeyUsage>>> ᏑDefaultKubeletServingGetUsages = new StaticBox<Func<any, slice<certificates.KeyUsage>>>([GoFunc("init.func1")] (any privateKey) => {
    switch (privateKey.type()) {
    case ж<rsa.PrivateKey>: {
        return kubeletServingUsagesWithEncipherment;
    }
    default: {
        return kubeletServingUsagesNoEncipherment;
    }}

}); }
public static ref Func<any, slice<certificates.KeyUsage>> DefaultKubeletServingGetUsages => ref ((StaticBox<Func<any, slice<certificates.KeyUsage>>>)ᏑDefaultKubeletServingGetUsages).ValueSlot;
internal static slice<certificates.KeyUsage> kubeletClientUsagesWithEncipherment = [
    certificates.UsageDigitalSignature,
    certificates.UsageKeyEncipherment,
    certificates.UsageClientAuth
];
internal static slice<certificates.KeyUsage> kubeletClientUsagesNoEncipherment = [
    certificates.UsageDigitalSignature,
    certificates.UsageClientAuth
];
[GoLazy] partial class lazyᴛDefaultKubeletClientGetUsages { public static readonly ж<Func<any, slice<certificates.KeyUsage>>> ᏑDefaultKubeletClientGetUsages = new StaticBox<Func<any, slice<certificates.KeyUsage>>>([GoFunc("init.func2")] (any privateKey) => {
    switch (privateKey.type()) {
    case ж<rsa.PrivateKey>: {
        return kubeletClientUsagesWithEncipherment;
    }
    default: {
        return kubeletClientUsagesNoEncipherment;
    }}

}); }
public static ref Func<any, slice<certificates.KeyUsage>> DefaultKubeletClientGetUsages => ref ((StaticBox<Func<any, slice<certificates.KeyUsage>>>)ᏑDefaultKubeletClientGetUsages).ValueSlot;

partial interface Manager {
    void Start();
    void Stop();
    ж<tls.Certificate> Current();
    bool ServerHealthy();
}

partial struct Config {
    public ClientsetFunc ClientsetFn;
    public ж<x509.CertificateRequest> Template;
    public Func<ж<x509.CertificateRequest>> GetTemplate;
    public @string SignerName;
    public ж<time.Duration> RequestedCertificateLifetime;
    public slice<certificates.KeyUsage> Usages;
    public Func<any, slice<certificates.KeyUsage>> GetUsages;
    public Store CertificateStore;
    public slice<byte> BootstrapCertificatePEM;
    public slice<byte> BootstrapKeyPEM; /*`datapolicy:"security-key"`*/
    public Histogram CertificateRotation;
    public Counter CertificateRenewFailure;
    public Func<(crypto.Signer, error)> GenerateKey;
    public @string Name;
    public ж<context.Context> Ctx;
}

partial interface Store {
    (ж<tls.Certificate>, error) Current();
    (ж<tls.Certificate>, error) Update(slice<byte> cert, slice<byte> key);
}

partial interface Gauge {
    void Set(float64 _);
}

partial interface Histogram {
    void Observe(float64 _);
}

partial interface Counter {
    void Inc();
}

partial struct NoCertKeyError /*@string*/;

public delegate (clientset.Interface, error) ClientsetFunc(ж<tls.Certificate> current);

internal static @string Error⁔(/*this*/ ref NoCertKeyError e) { return (@string)(e); }

partial struct manager {
    internal Func<ж<x509.CertificateRequest>> getTemplate;
    internal sync.Mutex lastRequestLock;
    internal context.CancelFunc lastRequestCancel;
    internal ж<x509.CertificateRequest> lastRequest;
    internal bool dynamicTemplate;
    internal @string signerName;
    internal ж<time.Duration> requestedCertificateLifetime;
    internal Func<any, slice<certificates.KeyUsage>> getUsages;
    internal Func<(crypto.Signer, error)> generateKey;
    internal bool forceRotation;
    internal Store certStore;
    internal Histogram certificateRotation;
    internal Counter certificateRenewFailure;
    internal sync.RWMutex certAccessLock;
    internal ж<tls.Certificate> cert;
    internal bool serverHealth;
    internal context.Context ctx;
    internal Action<error> cancel;
    internal sync.Mutex clientAccessLock;
    internal ClientsetFunc clientsetFn;
    internal Func<time.Time> now;
}

public static partial (Manager, error) NewManager(ж<Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    var getTemplate = config.GetTemplate;
    if (getTemplate == nil) {
        getTemplate = [GoFunc("NewManager.func1")] () => Ꮡconfig.Value.Template;
    }

    if (config.GetUsages != nil && config.Usages != nil) {
        return (default, errors.New("cannot specify both GetUsages and Usages"));
    }
    if (config.GetUsages == nil && config.Usages == nil) {
        return (default, errors.New("either GetUsages or Usages should be specified"));
    }
    Func<any, slice<certificates.KeyUsage>> getUsages = default;
    if (config.GetUsages != nil) {
        getUsages = config.GetUsages;
    } else {
        getUsages = [GoFunc("NewManager.func2")] (any _) => Ꮡconfig.Value.Usages;
    }
    ref var m = ref heap<manager>(new manager(
        clientsetFn: config.ClientsetFn,
        getTemplate: getTemplate,
        dynamicTemplate: config.GetTemplate != nil,
        signerName: config.SignerName,
        requestedCertificateLifetime: config.RequestedCertificateLifetime,
        getUsages: getUsages,
        generateKey: config.GenerateKey,
        certStore: config.CertificateStore,
        certificateRotation: config.CertificateRotation,
        certificateRenewFailure: config.CertificateRenewFailure,
        now: time.Now
    ), out var Ꮡm);

    @string name = config.Name;
    if (len(name) == 0) {
        name = m.signerName;
    }
    if (len(name) == 0) {
        var usages = getUsages(default);
        switch (ᐧ) {
        case {} when hasKeyUsage(usages, certificates.UsageClientAuth): {
            name = (@string)certificates.UsageClientAuth;
            break;
        }
        default: {
            name = "certificate";
            break;
        }}

    }

    var logger = klog.Background();
    if (config.Ctx != nil) {
        logger = klog.FromContext(config.Ctx.ValueSlot);
    }
    logger = klog.LoggerWithName(logger, name);

    var (cert, forceRotation, err) = getCurrentCertificateOrBootstrap(
        logger,
        config.CertificateStore,
        config.BootstrapCertificatePEM,
        config.BootstrapKeyPEM);
    if (err != nil) {
        return (default, err);
    }
    (m.cert, m.forceRotation) = (cert, forceRotation);

    (m.ctx, var mᴛ1) = context.WithCancelCause(context.Background());
    m.cancel = (mᴛ1 is {} fnᴛ1 ? new Action<error>(fnᴛ1) : null);
    if (config.Ctx != nil && (config.Ctx.ValueSlot).Done() != nil) {
        var ctx = config.Ctx.ValueSlot;
        var ctxʗ1 = ctx;
        goǃ([GoFunc("NewManager.func3")] () => {
            ᐸꟷ(ctxʗ1.Done());
            Ꮡm.Value.Stop();
        });
    }
    m.ctx = klog.NewContext(m.ctx, logger);

    return (new managerжManager(Ꮡm), default);
}

internal static ж<tls.Certificate> Current⁔(/*this*/ ж<manager> Ꮡm) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var m = ref Ꮡm.DerefOrNull();

    Ꮡm.ᏑcertAccessLock.RLock();
    /* defer m.certAccessLock.RUnlock() */ ᒐd1 = true;
    if (m.cert != nil && m.cert.Leaf != nil && m.now().After(m.cert.Leaf.NotAfter)) {
        klog.FromContext(m.ctx).V(2).Info("Current certificate is expired");
        return default;
    }
    return m.cert;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡm.ᏑcertAccessLock.RUnlock(); ᒐ.Run(); } }

internal static bool ServerHealthy⁔(/*this*/ ж<manager> Ꮡm) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var m = ref Ꮡm.DerefOrNull();

    Ꮡm.ᏑcertAccessLock.RLock();
    /* defer m.certAccessLock.RUnlock() */ ᒐd1 = true;
    return m.serverHealth;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡm.ᏑcertAccessLock.RUnlock(); ᒐ.Run(); } }

internal static partial void Stop⁔(/*this*/ ref manager m) {
    m.cancel(errors.New("asked to stop"));
}

internal static partial void Start⁔(/*this*/ ж<manager> Ꮡm) {
    goǃ(Ꮡm.run);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object sleepˢ = (@string)"sleep"u8;

internal static partial void run⁔(/*this*/ ж<manager> Ꮡm) { GoFrame ᒐ = default; try {
    ref var m = ref Ꮡm.DerefOrNull();

    ref var logger = ref heap<logr.Logger>(klog.FromContext(m.ctx), out var Ꮡlogger);
    if (m.clientsetFn == nil) {
        logger.V(2).Info("Certificate rotation is not enabled, no connection to the apiserver");
        return;
    }
    logger.V(2).Info("Certificate rotation is enabled");

    ref var wg = ref heap(new sync.WaitGroup(), out var Ꮡwg);
    defer(Ꮡwg.Wait, ref ᒐ);

    var templateChanged = new channel<EmptyStruct>(0);
    var loggerʗ1 = logger;
    var templateChangedʗ1 = templateChanged;
    var rotate = [GoFunc("(*manager).run.func1")] (context.Context ctx) => { GoFrame ᒐ = default; try {
        var deadline = Ꮡm.nextRotationDeadline(loggerʗ1);
        {
            var sleepInterval = deadline.Sub(Ꮡm.Value.now()); if (sleepInterval > 0) {
                loggerʗ1.V(2).Info("Waiting for next certificate rotation", sleepˢ, sleepInterval);

                var timer = time.NewTimer(sleepInterval);
                var timerʗ1 = timer;
                defer(() => timerʗ1.Stop(), ref ᒐ);

                var selᴛ1 = timer.C;
                var templateChangedᴛ1 = templateChangedʗ1;
                switch (select(ᐸꟷ(selᴛ1, ꓸꓸꓸ), ᐸꟷ(templateChangedᴛ1, ꓸꓸꓸ))) {
                case 0 when selᴛ1.ꟷᐳ(out _): {
                    break;
                }
                case 1 when templateChangedᴛ1.ꟷᐳ(out _): {
                    var (_, lastRequestTemplate) = Ꮡm.getLastRequest();
                    if (reflect.DeepEqual(lastRequestTemplate.OrTypedNil(), Ꮡm.Value.getTemplate().OrTypedNil())) {
                        return;
                    }
                    loggerʗ1.V(2).Info("Certificate template changed, rotating");
                    break;
                }}
            }
        }

        if (Ꮡm.Value.getTemplate() == nil) {
            return;
        }

        var backoff = new wait.Backoff(
            Duration: 2 * time.Second,
            Factor: 2D,
            Jitter: 0.1D,
            Steps: 5
        );
        {
            var err = wait.ExponentialBackoffWithContext(ctx, backoff, new wait.ConditionWithContextFunc(Ꮡm.rotateCerts)); if (err != nil) {
                utilruntime.HandleErrorWithContext(ctx, err, "Reached backoff limit, still unable to rotate certs");
                wait.PollInfiniteWithContext(ctx, (time.Duration)(32000000000L), new wait.ConditionWithContextFunc(Ꮡm.rotateCerts));
            }
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } };

    Ꮡwg.Add(1);
    var rotateʗ1 = rotate;
    goǃ([GoFunc("(*manager).run.func2")] () => { GoFrame ᒐ = default; try {
        defer(Ꮡwg.Done, ref ᒐ);
        wait.UntilWithContext(Ꮡm.Value.ctx, rotateʗ1, time.Second);
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });

    if (m.dynamicTemplate) {
        var loggerʗ2 = logger;
        var templateChangedʗ2 = templateChanged;
        var template = [GoFunc("(*manager).run.func3")] (context.Context ctx) => {
            var (lastRequestCancel, lastRequestTemplate) = Ꮡm.getLastRequest();

            if (!Ꮡm.certSatisfiesTemplate(loggerʗ2) && !reflect.DeepEqual(lastRequestTemplate.OrTypedNil(), Ꮡm.Value.getTemplate().OrTypedNil())) {
                if (lastRequestCancel != nil) {
                    lastRequestCancel();
                }
                var templateChangedᴛ2 = templateChangedʗ2.ᐸꟷ(new EmptyStruct(), ꓸꓸꓸ);
                var selᴛ4 = ctx.Done();
                switch (select(templateChangedᴛ2, ᐸꟷ(selᴛ4, ꓸꓸꓸ))) {
                case 0: {
                    break;
                }
                case 1 when selᴛ4.ꟷᐳ(out _): {
                    break;
                }}
            }
        };
        Ꮡwg.Add(1);
        var templateʗ1 = template;
        goǃ([GoFunc("(*manager).run.func4")] () => { GoFrame ᒐ = default; try {
            defer(Ꮡwg.Done, ref ᒐ);
            wait.UntilWithContext(Ꮡm.Value.ctx, templateʗ1, time.Second);
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial (ж<tls.Certificate> cert, bool shouldRotate, error errResult) getCurrentCertificateOrBootstrap(logr.Logger logger, Store store, slice<byte> bootstrapCertificatePEM, slice<byte> bootstrapKeyPEM) {
    var (currentCert, err) = store.Current();
    if (err == nil) {
        if (currentCert.Leaf != nil && time.Now().Before(currentCert.Leaf.NotAfter)) {
            return (currentCert, false, default);
        }
    } else {
        var (_, ok) = err._<ж<NoCertKeyError>>(ᐧ); if (!ok) {
            return (default, false, err);
        }
    }

    if (bootstrapCertificatePEM == nil || bootstrapKeyPEM == nil) {
        return (default, true, default);
    }

    ref var bootstrapCert = ref heap<tls.Certificate>(out var ᏑbootstrapCert);
    (bootstrapCert, err) = tls.X509KeyPair(bootstrapCertificatePEM, bootstrapKeyPEM);
    if (err != nil) {
        return (default, false, err);
    }
    if (len(bootstrapCert.ΔCertificate) < 1) {
        return (default, false, fmt.Errorf("no cert/key data found"u8));
    }

    (var certs, err) = x509.ParseCertificates(bootstrapCert.ΔCertificate[0]);
    if (err != nil) {
        return (default, false, fmt.Errorf("unable to parse certificate data: %w"u8, err));
    }
    if (len(certs) < 1) {
        return (default, false, fmt.Errorf("no cert data found"u8));
    }
    bootstrapCert.Leaf = certs[0];

    var (_, errΔ1) = store.Update(bootstrapCertificatePEM, bootstrapKeyPEM); if (errΔ1 != nil) {
        utilruntime.HandleErrorWithLogger(logger, errΔ1, "Unable to set the cert/key pair to the bootstrap certificate");
    }

    return (ᏑbootstrapCert, true, default);
}

internal static (clientset.Interface, error) getClientset⁔(/*this*/ ж<manager> Ꮡm) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var m = ref Ꮡm.DerefOrNull();

    var current = Ꮡm.Current();
    m.clientAccessLock.Lock();
    /* defer m.clientAccessLock.Unlock() */ ᒐd1 = true;
    return m.clientsetFn(current);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡm.DerefOrNull().clientAccessLock.Unlock(); ᒐ.Run(); } }

internal static (bool, error) RotateCerts⁔(/*this*/ ж<manager> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    return Ꮡm.rotateCerts(m.ctx);
}

internal static (bool, error) rotateCerts⁔(/*this*/ ж<manager> Ꮡm, context.Context ctx) { GoFrame ᒐ = default; try {
    ref var m = ref Ꮡm.DerefOrNull();

    var logger = klog.FromContext(ctx);
    logger.V(2).Info("Rotating certificates");

    var (template, csrPEM, keyPEM, privateKey, err) = m.generateCSR();
    if (err != nil) {
        utilruntime.HandleErrorWithContext(ctx, err, "Unable to generate a certificate signing request");
        if (m.certificateRenewFailure != nil) {
            m.certificateRenewFailure.Inc();
        }
        return (false, default);
    }

    (var clientSet, err) = Ꮡm.getClientset();
    if (err != nil) {
        utilruntime.HandleErrorWithContext(ctx, err, "Unable to load a client to request certificates");
        if (m.certificateRenewFailure != nil) {
            m.certificateRenewFailure.Inc();
        }
        return (false, default);
    }

    var getUsages = m.getUsages;
    if (m.getUsages == nil) {
        getUsages = DefaultKubeletClientGetUsages;
    }
    var usages = getUsages(privateKey);
    (var reqName, var reqUID, err) = csr.RequestCertificateWithContext(ctx, clientSet, csrPEM, "", m.signerName, m.requestedCertificateLifetime, usages, privateKey);
    if (err != nil) {
        utilruntime.HandleErrorWithContext(ctx, err, "Failed while requesting a signed certificate from the control plane");
        if (m.certificateRenewFailure != nil) {
            m.certificateRenewFailure.Inc();
        }
        return (false, Ꮡm.updateServerError(err));
    }

    (ctx, var cancel) = context.WithTimeout(ctx, certificateWaitTimeout);
    var cancelʗ1 = cancel;
    defer(() => cancelʗ1(), ref ᒐ);

    Ꮡm.setLastRequest(cancel, template);

    (var crtPEM, err) = csr.WaitForCertificate(ctx, clientSet, reqName, reqUID);
    if (err != nil) {
        utilruntime.HandleErrorWithContext(ctx, err, "Certificate request was not signed");
        if (m.certificateRenewFailure != nil) {
            m.certificateRenewFailure.Inc();
        }
        return (false, default);
    }

    (var cert, err) = m.certStore.Update(crtPEM, keyPEM);
    if (err != nil) {
        utilruntime.HandleErrorWithContext(ctx, err, "Unable to store the new cert/key pair");
        if (m.certificateRenewFailure != nil) {
            m.certificateRenewFailure.Inc();
        }
        return (false, default);
    }

    var old = Ꮡm.updateCached(cert); if (old != nil && m.certificateRotation != nil) {
        var evalᴛ1 = m.now();
        var evalᴛ2 = evalᴛ1.Sub(old.Leaf.NotBefore);
        var evalᴛ3 = evalᴛ2.Seconds();
        m.certificateRotation.Observe(evalᴛ3);
    }

    return (true, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object currentNameˢ = (@string)"currentName"u8;
internal static readonly object requestedNameˢ = (@string)"requestedName"u8;
internal static readonly object dnsNamesˢ = (@string)"dnsNames"u8;
internal static readonly object iPsˢ = (@string)"IPs"u8;
internal static readonly object orgsˢ = (@string)"orgs"u8;

internal static bool certSatisfiesTemplateLocked⁔(/*this*/ ref manager m, logr.Logger logger) {
    if (m.cert == nil) {
        return false;
    }

    var template = m.getTemplate(); if (template != nil) {
        if (template.Subject.CommonName != m.cert.Leaf.Subject.CommonName) {
            logger.V(2).Info("Current certificate CN does not match requested CN", currentNameˢ, m.cert.Leaf.Subject.CommonName, requestedNameˢ, template.Subject.CommonName);
            return false;
        }

        var currentDNSNames = sets.NewString(m.cert.Leaf.DNSNames.ꓸꓸꓸ);
        var desiredDNSNames = sets.NewString(template.DNSNames.ꓸꓸꓸ);
        var missingDNSNames = desiredDNSNames.Difference(currentDNSNames);
        if (len(missingDNSNames) > 0) {
            logger.V(2).Info("Current certificate is missing requested DNS names", dnsNamesˢ, missingDNSNames.List());
            return false;
        }

        var currentIPs = sets.NewString();
        foreach (var (_, ip) in range(m.cert.Leaf.IPAddresses)) {
            currentIPs.Insert(ip.String());
        }
        var desiredIPs = sets.NewString();
        foreach (var (_, ip) in range(template.IPAddresses)) {
            desiredIPs.Insert(ip.String());
        }
        var missingIPs = desiredIPs.Difference(currentIPs);
        if (len(missingIPs) > 0) {
            logger.V(2).Info("Current certificate is missing requested IP addresses", iPsˢ, missingIPs.List());
            return false;
        }

        var currentOrgs = sets.NewString(m.cert.Leaf.Subject.Organization.ꓸꓸꓸ);
        var desiredOrgs = sets.NewString(template.Subject.Organization.ꓸꓸꓸ);
        var missingOrgs = desiredOrgs.Difference(currentOrgs);
        if (len(missingOrgs) > 0) {
            logger.V(2).Info("Current certificate is missing requested orgs", orgsˢ, missingOrgs.List());
            return false;
        }
    }

    return true;
}

internal static bool certSatisfiesTemplate⁔(/*this*/ ж<manager> Ꮡm, logr.Logger logger) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var m = ref Ꮡm.DerefOrNull();

    Ꮡm.ᏑcertAccessLock.RLock();
    /* defer m.certAccessLock.RUnlock() */ ᒐd1 = true;
    return m.certSatisfiesTemplateLocked(logger);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡm.ᏑcertAccessLock.RUnlock(); ᒐ.Run(); } }

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object expirationˢ = (@string)"expiration"u8;
internal static readonly object deadlineˢ = (@string)"deadline"u8;

internal static time.Time nextRotationDeadline⁔(/*this*/ ж<manager> Ꮡm, logr.Logger logger) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var m = ref Ꮡm.DerefOrNull();

    if (m.forceRotation) {
        m.forceRotation = false;
        return m.now();
    }

    Ꮡm.ᏑcertAccessLock.RLock();
    /* defer m.certAccessLock.RUnlock() */ ᒐd1 = true;

    if (!m.certSatisfiesTemplateLocked(logger)) {
        return m.now();
    }

    var notAfter = m.cert.Leaf.NotAfter;
    var totalDuration = (float64)notAfter.Sub(m.cert.Leaf.NotBefore);
    var evalᴛ1 = jitteryDuration(totalDuration);
    var deadline = m.cert.Leaf.NotBefore.Add(evalᴛ1);

    logger.V(2).Info("Certificate rotation deadline determined", expirationˢ, notAfter, deadlineˢ, deadline);
    return deadline;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡm.ᏑcertAccessLock.RUnlock(); ᒐ.Run(); } }

[GoLazy] partial class lazyᴛjitteryDuration { internal static Func<float64, time.Duration> jitteryDuration = [GoFunc("init.func3")] (float64 totalDuration) => wait.Jitter((time.Duration)(int64)totalDuration, 0.2D) - ((time.Duration)(int64)(totalDuration * 0.3D)); }

internal static ж<tls.Certificate> updateCached⁔(/*this*/ ж<manager> Ꮡm, ж<tls.Certificate> Ꮡcert) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var m = ref Ꮡm.DerefOrNull();
    ref var cert = ref Ꮡcert.DerefOrNull();

    Ꮡm.ᏑcertAccessLock.Lock();
    /* defer m.certAccessLock.Unlock() */ ᒐd1 = true;
    m.serverHealth = true;
    var old = m.cert;
    m.cert = Ꮡcert;
    return old;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡm.ᏑcertAccessLock.Unlock(); ᒐ.Run(); } }

internal static error updateServerError⁔(/*this*/ ж<manager> Ꮡm, error err) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var m = ref Ꮡm.DerefOrNull();

    Ꮡm.ᏑcertAccessLock.Lock();
    /* defer m.certAccessLock.Unlock() */ ᒐd1 = true;
    switch (ᐧ) {
    case {} when apierrors.IsUnauthorized(err): {
        m.serverHealth = true;
        break;
    }
    case {} when apierrors.IsUnexpectedServerError(err): {
        m.serverHealth = false;
        break;
    }
    default: {
        m.serverHealth = apierrors.IsNotFound(err) || apierrors.IsForbidden(err);
        break;
    }}

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡm.ᏑcertAccessLock.Unlock(); ᒐ.Run(); } }

internal static Func<(crypto.Signer, error)> generateKeyFunc = generateKeyFuncImpl;

internal static (crypto.Signer, error) generateKeyFuncImpl() {
    var (ᴛ1, ᴛ2) = ecdsa.GenerateKey(elliptic.P256(), cryptorand.Reader);
    return (new ecdsa_PrivateKeyжSigner(ᴛ1), ᴛ2);
}

internal static partial (ж<x509.CertificateRequest> template, slice<byte> csrPEM, slice<byte> keyPEM, any key, error err) generateCSR⁔(/*this*/ ref manager m) {
    ж<x509.CertificateRequest> template = default;
    slice<byte> csrPEM = default;
    slice<byte> keyPEM = default;
    error err = default;

    var generateKey = m.generateKey;
    if (generateKey == nil) {
        generateKey = generateKeyFunc;
    }
    (var privateKey, err) = generateKey();
    if (err != nil) {
        return (default, default, default, default, fmt.Errorf("unable to generate a new private key: %w"u8, err));
    }
    err = validateKeyStrength(privateKey); if (err != nil) {
        return (default, default, default, default, fmt.Errorf("the new key is insecure: %w"u8, err));
    }
    (keyPEM, err) = keyutil.MarshalPrivateKeyToPEM(privateKey);
    if (err != nil) {
        return (default, default, default, default, fmt.Errorf("unable to marshal the new key to PEM: %w"u8, err));
    }
    template = m.getTemplate();
    if (template == nil) {
        return (default, default, default, default, errors.New("unable to create a csr, no template available"));
    }
    (csrPEM, err) = cert.MakeCSRFromTemplate(privateKey, template);
    if (err != nil) {
        return (default, default, default, default, fmt.Errorf("unable to create a csr from the private key: %w"u8, err));
    }
    return (template, csrPEM, keyPEM, privateKey, default);
}

internal static (context.CancelFunc, ж<x509.CertificateRequest>) getLastRequest⁔(/*this*/ ж<manager> Ꮡm) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var m = ref Ꮡm.DerefOrNull();

    m.lastRequestLock.Lock();
    /* defer m.lastRequestLock.Unlock() */ ᒐd1 = true;
    return (m.lastRequestCancel, m.lastRequest);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡm.DerefOrNull().lastRequestLock.Unlock(); ᒐ.Run(); } }

internal static void setLastRequest⁔(/*this*/ ж<manager> Ꮡm, context.CancelFunc cancel, ж<x509.CertificateRequest> r) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var m = ref Ꮡm.DerefOrNull();

    m.lastRequestLock.Lock();
    /* defer m.lastRequestLock.Unlock() */ ᒐd1 = true;
    m.lastRequestCancel = cancel;
    m.lastRequest = r;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡm.DerefOrNull().lastRequestLock.Unlock(); ᒐ.Run(); } }

internal static bool hasKeyUsage(slice<certificates.KeyUsage> usages, certificates.KeyUsage usage) {
    foreach (var (_, u) in range(usages)) {
        if (u == usage) {
            return true;
        }
    }
    return false;
}

internal static error validateKeyStrength(crypto.Signer key) {
    const nint minRSAKeyBits = 2048;
    const nint minECDSAKeyBits = 256;
    switch (key.type()) {
    case ж<rsa.PrivateKey> k: {
        {
            nint bits = k.N.BitLen(); if (bits < minRSAKeyBits) {
                return fmt.Errorf("RSA key size %d bits is below the minimum of %d"u8,
                    bits, (nint)(minRSAKeyBits));
            }
        }
        break;
    }
    case ж<ecdsa.PrivateKey> k: {
        {
            nint bits = k.Curve.Params().BitSize; if (bits < minECDSAKeyBits) {
                return fmt.Errorf("ECDSA key curve %s (%d bits) is below the minimum of %d"u8,
                    k.Curve.Params().Name, bits, (nint)(minECDSAKeyBits));
            }
        }
        break;
    }}
    return default;
}

} // end certificate_package
