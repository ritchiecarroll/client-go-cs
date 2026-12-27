/*
Copyright 2014 The Kubernetes Authors.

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

using bytes = bytes_package;
using crypto = crypto_package;
using cryptorand = go.crypto.rand_package;
using rsa = go.crypto.rsa_package;
using x509 = go.crypto.x509_package;
using pkix = go.crypto.x509.pkix_package;
using pem = encoding.pem_package;
using fmt = fmt_package;
using math = math_package;
using big = go.math.big_package;
using net = net_package;
using os = os_package;
using filepath = path.filepath_package;
using strings = strings_package;
using time = time_package;
using keyutil = go.k8s.io.client_go.util.keyutil_package;
using netutils = go.k8s.io.utils.net_package;
using encoding;
using fs = go.io.fs_package;
using go.crypto;
using go.crypto.x509;
using go.k8s.io.client_go.util;
using go.math;
using io = io_package;
using path;

partial class cert_package {

internal static time.Duration duration365d => /* time.Hour * 24 * 365 */ 31536000000000000;

partial struct Config {
    public @string CommonName;
    public slice<@string> Organization;
    public AltNames AltNames;
    public slice<x509.ExtKeyUsage> Usages;
    public time.Time NotBefore;
}

partial struct AltNames {
    public slice<@string> DNSNames;
    public slice<net.IP> IPs;
}

public static partial (ж<x509.Certificate>, error) NewSelfSignedCACert(Config cfg, crypto.Signer key) {
    var now = time.Now();
    var evalᴛ1 = @new<big.Int>().SetInt64(9223372036854775806L);
    var (serial, err) = cryptorand.Int(cryptorand.Reader, evalᴛ1);
    if (err != nil) {
        return (default, err);
    }
    serial = @new<big.Int>().Add(serial, big.NewInt(1));
    var notBefore = now.UTC();
    if (!cfg.NotBefore.IsZero()) {
        notBefore = cfg.NotBefore.UTC();
    }
    ref var tmpl = ref heap<x509.Certificate>(new x509.Certificate(
        SerialNumber: serial,
        Subject: new pkix.Name(
            CommonName: cfg.CommonName,
            Organization: cfg.Organization
        ),
        NotBefore: notBefore,
        NotAfter: now.Add((time.Duration)(315360000000000000L)).UTC(),
        KeyUsage: (x509.KeyUsage)((x509.KeyUsage)(x509.KeyUsageKeyEncipherment | x509.KeyUsageDigitalSignature) | x509.KeyUsageCertSign),
        BasicConstraintsValid: true,
        IsCA: true
    ), out var Ꮡtmpl);
    if (len(cfg.CommonName) > 0) {
        tmpl.DNSNames = [cfg.CommonName];
    }

    var evalᴛ2 = key.Public();
    (var certDERBytes, err) = x509.CreateCertificate(cryptorand.Reader, Ꮡtmpl, Ꮡtmpl, evalᴛ2, key);
    if (err != nil) {
        return (default, err);
    }
    return x509.ParseCertificate(certDERBytes);
}

partial struct SelfSignedCertKeyOptions {
    public @string Host;
    public slice<net.IP> AlternateIPs;
    public slice<@string> AlternateDNS;
    public time.Duration MaxAge;
    public @string FixtureDirectory;
}

public static partial (slice<byte>, slice<byte>, error) GenerateSelfSignedCertKey(@string host, slice<net.IP> alternateIPs, slice<@string> alternateDNS) {
    return GenerateSelfSignedCertKeyWithOptions(new SelfSignedCertKeyOptions(
        Host: host,
        AlternateIPs: alternateIPs,
        AlternateDNS: alternateDNS
    ));
}

public static partial (slice<byte>, slice<byte>, error) GenerateSelfSignedCertKeyWithFixtures(@string host, slice<net.IP> alternateIPs, slice<@string> alternateDNS, @string fixtureDirectory) {
    return GenerateSelfSignedCertKeyWithOptions(new SelfSignedCertKeyOptions(
        Host: host,
        AlternateIPs: alternateIPs,
        AlternateDNS: alternateDNS,
        FixtureDirectory: fixtureDirectory
    ));
}

public static partial (slice<byte>, slice<byte>, error) GenerateSelfSignedCertKeyWithOptions(SelfSignedCertKeyOptions opts) {
    @string host = opts.Host;
    var alternateIPs = opts.AlternateIPs;
    var alternateDNS = opts.AlternateDNS;
    @string fixtureDirectory = opts.FixtureDirectory;
    var maxAge = opts.MaxAge;
    if (maxAge == 0) {
        maxAge = (time.Duration)(31536000000000000L);
    }

    var validFrom = time.Now().Add(-time.Hour);

    @string baseName = fmt.Sprintf("%s_%s_%s"u8, host, strings.Join(ipsToStrings(alternateIPs), "-"), strings.Join(alternateDNS, "-"));
    @string certFixturePath = filepath.Join(fixtureDirectory, baseName + ".crt");
    @string keyFixturePath = filepath.Join(fixtureDirectory, baseName + ".key");
    if (len(fixtureDirectory) > 0) {
        var (cert, errΔ1) = os.ReadFile(certFixturePath);
        if (errΔ1 == nil) {
            var (key, errΔ2) = os.ReadFile(keyFixturePath);
            if (errΔ2 == nil) {
                return (cert, key, default);
            }
            return (default, default, fmt.Errorf("cert %s can be read, but key %s cannot: %v"u8, certFixturePath, keyFixturePath, errΔ2));
        }
        maxAge = (time.Duration)(3153600000000000000L);
    }

    var (caKey, err) = rsa.GenerateKey(cryptorand.Reader, 2048);
    if (err != nil) {
        return (default, default, err);
    }
    var evalᴛ1 = @new<big.Int>().SetInt64(9223372036854775806L);
    (var serial, err) = cryptorand.Int(cryptorand.Reader, evalᴛ1);
    if (err != nil) {
        return (default, default, err);
    }
    serial = @new<big.Int>().Add(serial, big.NewInt(1));
    ref var caTemplate = ref heap<x509.Certificate>(new x509.Certificate(
        SerialNumber: serial,
        Subject: new pkix.Name(
            CommonName: fmt.Sprintf("%s-ca@%d"u8, host, time.Now().Unix())
        ),
        NotBefore: validFrom,
        NotAfter: validFrom.Add(maxAge),

        KeyUsage: (x509.KeyUsage)((x509.KeyUsage)(x509.KeyUsageKeyEncipherment | x509.KeyUsageDigitalSignature) | x509.KeyUsageCertSign),
        BasicConstraintsValid: true,
        IsCA: true
    ), out var ᏑcaTemplate);

    (var caDERBytes, err) = x509.CreateCertificate(cryptorand.Reader, ᏑcaTemplate, ᏑcaTemplate, caKey.ᏑPublicKey, caKey.OrTypedNil());
    if (err != nil) {
        return (default, default, err);
    }

    (var caCertificate, err) = x509.ParseCertificate(caDERBytes);
    if (err != nil) {
        return (default, default, err);
    }

    (var priv, err) = rsa.GenerateKey(cryptorand.Reader, 2048);
    if (err != nil) {
        return (default, default, err);
    }
    var evalᴛ2 = @new<big.Int>().SetInt64(9223372036854775806L);
    (serial, err) = cryptorand.Int(cryptorand.Reader, evalᴛ2);
    if (err != nil) {
        return (default, default, err);
    }
    serial = @new<big.Int>().Add(serial, big.NewInt(1));
    ref var template = ref heap<x509.Certificate>(new x509.Certificate(
        SerialNumber: serial,
        Subject: new pkix.Name(
            CommonName: fmt.Sprintf("%s@%d"u8, host, time.Now().Unix())
        ),
        NotBefore: validFrom,
        NotAfter: validFrom.Add(maxAge),

        KeyUsage: (x509.KeyUsage)(x509.KeyUsageKeyEncipherment | x509.KeyUsageDigitalSignature),
        ExtKeyUsage: [x509.ExtKeyUsageServerAuth],
        BasicConstraintsValid: true
    ), out var Ꮡtemplate);

    var ip = netutils.ParseIPSloppy(host); if (ip != nil) {
        template.IPAddresses = append(template.IPAddresses, ip);
    } else {
        template.DNSNames = append(template.DNSNames, host);
    }

    template.IPAddresses = appendꓸꓸꓸ(template.IPAddresses, alternateIPs);
    template.DNSNames = appendꓸꓸꓸ(template.DNSNames, alternateDNS);

    (var derBytes, err) = x509.CreateCertificate(cryptorand.Reader, Ꮡtemplate, caCertificate, priv.ᏑPublicKey, caKey.OrTypedNil());
    if (err != nil) {
        return (default, default, err);
    }

    ref var certBuffer = ref heap<bytes.Buffer>(new bytes.Buffer(), out var ᏑcertBuffer);
    var errΔ3 = pem.Encode(new bytes_BufferжWriter(ᏑcertBuffer), Ꮡ(new pem.Block(Type: CertificateBlockType, Bytes: derBytes))); if (errΔ3 != nil) {
        return (default, default, errΔ3);
    }
    var errΔ4 = pem.Encode(new bytes_BufferжWriter(ᏑcertBuffer), Ꮡ(new pem.Block(Type: CertificateBlockType, Bytes: caDERBytes))); if (errΔ4 != nil) {
        return (default, default, errΔ4);
    }

    ref var keyBuffer = ref heap<bytes.Buffer>(new bytes.Buffer(), out var ᏑkeyBuffer);
    var errΔ5 = pem.Encode(new bytes_BufferжWriter(ᏑkeyBuffer), Ꮡ(new pem.Block(Type: keyutil.RSAPrivateKeyBlockType, Bytes: x509.MarshalPKCS1PrivateKey(priv)))); if (errΔ5 != nil) {
        return (default, default, errΔ5);
    }

    if (len(fixtureDirectory) > 0) {
        var errΔ6 = os.WriteFile(certFixturePath, certBuffer.Bytes(), 420); if (errΔ6 != nil) {
            return (default, default, fmt.Errorf("failed to write cert fixture to %s: %v"u8, certFixturePath, errΔ6));
        }
        var errΔ7 = os.WriteFile(keyFixturePath, keyBuffer.Bytes(), 384); if (errΔ7 != nil) {
            return (default, default, fmt.Errorf("failed to write key fixture to %s: %v"u8, certFixturePath, errΔ7));
        }
    }

    return (certBuffer.Bytes(), keyBuffer.Bytes(), default);
}

internal static slice<@string> ipsToStrings(slice<net.IP> ips) {
    var ss = new slice<@string>(0, len(ips));
    foreach (var (_, ip) in range(ips)) {
        ss = append(ss, ip.String());
    }
    return ss;
}

} // end cert_package
